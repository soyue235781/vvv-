using System.Collections;
using UnityEngine;

public class CombatTestPlayerFeedback : MonoBehaviour
{
    [Header("Combat References")]
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private PlayerDefense defense;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerStats stats;
    [SerializeField] private StatusEffectController statusEffects;

    [Header("Visual References")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private SpriteRenderer weaponRenderer;
    [SerializeField] private GameObject parryShield;
    [SerializeField] private Sprite effectSprite;
    [SerializeField] private AudioSource audioSource;

    [Header("Attack Sprite Animation")]
    [SerializeField] private Texture2D attackSheet;
    [SerializeField, Min(1)] private int attackSheetColumns = 3;
    [SerializeField, Min(1)] private int attackSheetRows = 2;
    [SerializeField, Min(1f)] private float attackPixelsPerUnit = 256f;
    [SerializeField, Min(0.01f)] private float attackFrameDuration = 0.055f;

    private Vector3 baseVisualScale;
    private Vector3 baseVisualPosition;
    private Quaternion baseVisualRotation;
    private Quaternion baseWeaponRotation;
    private Color baseBodyColor;
    private Color baseWeaponColor;
    private Sprite idleSprite;
    private Sprite[] attackSprites;
    private Animator characterAnimator;
    private Coroutine poseRoutine;

    private void Awake()
    {
        combat ??= GetComponent<PlayerCombat>();
        defense ??= GetComponent<PlayerDefense>();
        movement ??= GetComponent<PlayerMovement>();
        stats ??= GetComponent<PlayerStats>();
        statusEffects ??= GetComponent<StatusEffectController>();
        audioSource ??= GetComponent<AudioSource>();
        characterAnimator = bodyRenderer != null
            ? bodyRenderer.GetComponent<Animator>()
            : GetComponentInChildren<Animator>();

        if (visualRoot != null)
        {
            baseVisualScale = visualRoot.localScale;
            baseVisualPosition = visualRoot.localPosition;
            baseVisualRotation = visualRoot.localRotation;
        }

        if (weaponPivot != null)
        {
            baseWeaponRotation = weaponPivot.localRotation;
        }

        if (bodyRenderer != null)
        {
            baseBodyColor = bodyRenderer.color;
            idleSprite = bodyRenderer.sprite;
        }

        if (!HasCharacterAnimator())
        {
            CreateAttackSprites();
        }

        if (weaponRenderer != null)
        {
            baseWeaponColor = weaponRenderer.color;
            weaponRenderer.enabled = false;
        }

        if (parryShield != null)
        {
            parryShield.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (combat != null)
        {
            combat.OnAttackStarted += HandleAttackStarted;
            combat.OnBasicAttackHit += HandleBasicAttackHit;
        }

        if (defense != null)
        {
            defense.OnParryStarted += HandleParryStarted;
            defense.OnParrySuccess += HandleParrySuccess;
            defense.OnParryEnded += HandleParryEnded;
        }

        if (movement != null)
        {
            movement.OnDashStarted += HandleDashStarted;
        }

        if (stats != null)
        {
            stats.OnDamaged += HandleDamaged;
        }

        if (statusEffects != null)
        {
            statusEffects.OnStatusStackChanged += HandleStatusChanged;
        }
    }

    private void OnDisable()
    {
        if (combat != null)
        {
            combat.OnAttackStarted -= HandleAttackStarted;
            combat.OnBasicAttackHit -= HandleBasicAttackHit;
        }

        if (defense != null)
        {
            defense.OnParryStarted -= HandleParryStarted;
            defense.OnParrySuccess -= HandleParrySuccess;
            defense.OnParryEnded -= HandleParryEnded;
        }

        if (movement != null)
        {
            movement.OnDashStarted -= HandleDashStarted;
        }

        if (stats != null)
        {
            stats.OnDamaged -= HandleDamaged;
        }

        if (statusEffects != null)
        {
            statusEffects.OnStatusStackChanged -= HandleStatusChanged;
        }

        RestorePose();
    }

    private void OnDestroy()
    {
        if (attackSprites == null)
        {
            return;
        }

        for (int i = 0; i < attackSprites.Length; i++)
        {
            if (attackSprites[i] != null)
            {
                Destroy(attackSprites[i]);
            }
        }
    }

    private void HandleAttackStarted(int comboIndex)
    {
        StopPoseRoutine();
        if (weaponRenderer != null && !HasCharacterAnimator() && !HasAttackSprites())
        {
            weaponRenderer.enabled = true;
        }

        poseRoutine = StartCoroutine(AttackPoseRoutine(comboIndex));
        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Attack, 0.8f);
    }

    private void HandleBasicAttackHit(DamageInfo damageInfo, IDamageable target)
    {
        if (target == null)
        {
            return;
        }

        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Hit, 0.9f);
        CombatFeedbackUtility.SpawnBurst(
            effectSprite,
            target.Transform.position + Vector3.up * 0.15f,
            new Color(1f, 0.82f, 0.28f),
            8,
            3.2f,
            0.2f);

        Transform targetVisual = target.Transform.Find("Visual");
        SpriteRenderer targetRenderer = targetVisual != null
            ? targetVisual.GetComponent<SpriteRenderer>()
            : target.Transform.GetComponentInChildren<SpriteRenderer>();

        if (targetRenderer != null)
        {
            StartCoroutine(FlashRenderer(targetRenderer, Color.white, 0.07f));
        }
    }

    private void HandleParryStarted()
    {
        StopPoseRoutine();

        if (bodyRenderer != null && !HasCharacterAnimator())
        {
            bodyRenderer.sprite = idleSprite;
        }

        if (visualRoot != null)
        {
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, -8f * GetFacingDirection());
            visualRoot.localScale = Vector3.Scale(baseVisualScale, new Vector3(0.92f, 1.08f, 1f));
        }

        if (weaponPivot != null)
        {
            weaponPivot.localRotation = Quaternion.Euler(0f, 0f, 78f);
        }

        if (bodyRenderer != null)
        {
            bodyRenderer.color = new Color(0.35f, 0.95f, 1f);
        }

        if (weaponRenderer != null)
        {
            weaponRenderer.enabled = true;
            weaponRenderer.color = Color.white;
        }

        if (parryShield != null)
        {
            parryShield.SetActive(true);
        }

        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.ParryStart, 0.75f);
        CombatFeedbackUtility.SpawnBurst(effectSprite, transform.position, new Color(0.25f, 0.9f, 1f), 5, 1.5f, 0.18f);
    }

    private void HandleParrySuccess(DamageInfo incomingDamage)
    {
        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.ParrySuccess, 1f);
        CombatFeedbackUtility.SpawnBurst(effectSprite, transform.position, Color.white, 14, 4.2f, 0.26f);

        if (parryShield != null)
        {
            SpriteRenderer shieldRenderer = parryShield.GetComponent<SpriteRenderer>();
            if (shieldRenderer != null)
            {
                StartCoroutine(FlashRenderer(shieldRenderer, Color.white, 0.1f));
            }
        }
    }

    private void HandleParryEnded()
    {
        if (parryShield != null)
        {
            parryShield.SetActive(false);
        }

        RestorePose();
    }

    private void HandleDashStarted()
    {
        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Dash, 0.7f);
        CombatFeedbackUtility.SpawnBurst(
            effectSprite,
            transform.position - Vector3.right * GetFacingDirection() * 0.45f,
            new Color(0.45f, 0.8f, 1f, 0.85f),
            6,
            2.2f,
            0.18f);
    }

    private void HandleDamaged(DamageInfo damageInfo)
    {
        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Damage, 0.8f);
        if (bodyRenderer != null)
        {
            StartCoroutine(FlashRenderer(bodyRenderer, new Color(1f, 0.18f, 0.18f), 0.12f));
        }
    }

    private void HandleStatusChanged(StatusEffectType type, int stacks)
    {
        if (type != StatusEffectType.Shock || stacks <= 0)
        {
            return;
        }

        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Shock, 0.7f);
        CombatFeedbackUtility.SpawnBurst(effectSprite, transform.position, new Color(1f, 0.92f, 0.12f), 9, 3f, 0.24f);
    }

    private IEnumerator AttackPoseRoutine(int comboIndex)
    {
        if (HasCharacterAnimator())
        {
            yield return PlayAnimatorAttackEffects(comboIndex);
        }
        else if (HasAttackSprites())
        {
            yield return PlayAttackSprites(comboIndex);
        }
        else
        {
            yield return PlayProceduralAttackPose(comboIndex);
        }

        poseRoutine = null;
        RestorePose();
    }

    private IEnumerator PlayAnimatorAttackEffects(int comboIndex)
    {
        yield return new WaitForSeconds(0.1f);
        SpawnAttackSlash(Mathf.Clamp(comboIndex, 0, 2));
        yield return new WaitForSeconds(0.18f);
    }

    private IEnumerator PlayAttackSprites(int comboIndex)
    {
        bool spawnedSlash = false;

        for (int i = 0; i < attackSprites.Length; i++)
        {
            if (bodyRenderer != null)
            {
                bodyRenderer.sprite = attackSprites[i];
            }

            if (!spawnedSlash && i >= 2)
            {
                spawnedSlash = true;
                SpawnAttackSlash(Mathf.Clamp(comboIndex, 0, 2));
            }

            yield return new WaitForSeconds(attackFrameDuration);
        }
    }

    private IEnumerator PlayProceduralAttackPose(int comboIndex)
    {
        float[] startAngles = { -65f, 75f, -105f };
        float[] endAngles = { 72f, -68f, 118f };
        int index = Mathf.Clamp(comboIndex, 0, 2);
        float duration = index == 2 ? 0.34f : 0.28f;
        float elapsed = 0f;
        bool spawnedSlash = false;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float swingProgress = progress < 0.72f
                ? Mathf.SmoothStep(0f, 1f, progress / 0.72f)
                : Mathf.SmoothStep(1f, 0f, (progress - 0.72f) / 0.28f);

            float weaponAngle = progress < 0.72f
                ? Mathf.Lerp(startAngles[index], endAngles[index], swingProgress)
                : Mathf.Lerp(endAngles[index], 0f, (progress - 0.72f) / 0.28f);

            if (weaponPivot != null)
            {
                weaponPivot.localRotation = Quaternion.Euler(0f, 0f, weaponAngle);
            }

            if (visualRoot != null)
            {
                float bodyTilt = Mathf.Sin(progress * Mathf.PI) * (index == 1 ? -9f : 9f) * GetFacingDirection();
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, bodyTilt);
                float squash = Mathf.Sin(progress * Mathf.PI);
                visualRoot.localScale = Vector3.Scale(baseVisualScale, new Vector3(1f + squash * 0.08f, 1f - squash * 0.05f, 1f));
            }

            if (!spawnedSlash && progress >= 0.28f)
            {
                spawnedSlash = true;
                SpawnAttackSlash(index);
            }

            yield return null;
        }
    }

    private void SpawnAttackSlash(int comboIndex)
    {
        float direction = GetFacingDirection();
        float slashAngle = comboIndex == 1 ? -28f : comboIndex == 2 ? 42f : 24f;
        CombatFeedbackUtility.SpawnSlash(
            effectSprite,
            transform.position + new Vector3(direction * 0.85f, 0.15f, 0f),
            new Color(0.85f, 0.95f, 1f, 0.82f),
            direction,
            slashAngle);
    }

    private void CreateAttackSprites()
    {
        if (attackSheet == null || attackSheetColumns <= 0 || attackSheetRows <= 0)
        {
            return;
        }

        int frameWidth = attackSheet.width / attackSheetColumns;
        int frameHeight = attackSheet.height / attackSheetRows;
        if (frameWidth <= 0 || frameHeight <= 0)
        {
            return;
        }

        int frameCount = attackSheetColumns * attackSheetRows;
        attackSprites = new Sprite[frameCount];

        for (int i = 0; i < frameCount; i++)
        {
            int column = i % attackSheetColumns;
            int rowFromTop = i / attackSheetColumns;
            float x = column * frameWidth;
            float y = attackSheet.height - ((rowFromTop + 1) * frameHeight);
            Rect frameRect = new Rect(x, y, frameWidth, frameHeight);
            Sprite frame = Sprite.Create(
                attackSheet,
                frameRect,
                new Vector2(0.5f, 0.5f),
                attackPixelsPerUnit);
            frame.name = $"PlayerAttack_{i + 1}";
            attackSprites[i] = frame;
        }
    }

    private bool HasAttackSprites()
    {
        return attackSprites != null && attackSprites.Length > 0;
    }

    private bool HasCharacterAnimator()
    {
        return characterAnimator != null &&
               characterAnimator.enabled &&
               characterAnimator.runtimeAnimatorController != null;
    }

    private IEnumerator FlashRenderer(SpriteRenderer renderer, Color flashColor, float duration)
    {
        if (renderer == null)
        {
            yield break;
        }

        Color original = renderer.color;
        renderer.color = flashColor;
        yield return new WaitForSeconds(duration);

        if (renderer != null)
        {
            renderer.color = original;
        }
    }

    private int GetFacingDirection()
    {
        return movement != null ? movement.FacingDirection : 1;
    }

    private void StopPoseRoutine()
    {
        if (poseRoutine != null)
        {
            StopCoroutine(poseRoutine);
            poseRoutine = null;
        }
    }

    private void RestorePose()
    {
        if (visualRoot != null)
        {
            visualRoot.localPosition = baseVisualPosition;
            visualRoot.localScale = baseVisualScale;
            visualRoot.localRotation = baseVisualRotation;
        }

        if (weaponPivot != null)
        {
            weaponPivot.localRotation = baseWeaponRotation;
        }

        if (bodyRenderer != null)
        {
            if (!HasCharacterAnimator())
            {
                bodyRenderer.sprite = idleSprite;
            }

            bodyRenderer.color = baseBodyColor;
        }

        if (weaponRenderer != null)
        {
            weaponRenderer.color = baseWeaponColor;
            weaponRenderer.enabled = false;
        }
    }
}
