using System.Collections;
using UnityEngine;

public class CombatTestEnemyFeedback : MonoBehaviour
{
    [SerializeField] private EnemyCombat combat;
    [SerializeField] private EnemyStats stats;
    [SerializeField] private StatusEffectController statusEffects;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private Sprite effectSprite;
    [SerializeField] private AudioSource audioSource;

    private Vector3 basePosition;
    private Vector3 baseScale;
    private Quaternion baseRotation;
    private Color baseColor;
    private Coroutine motionRoutine;

    private void Awake()
    {
        combat ??= GetComponent<EnemyCombat>();
        stats ??= GetComponent<EnemyStats>();
        statusEffects ??= GetComponent<StatusEffectController>();
        audioSource ??= GetComponent<AudioSource>();

        if (visualRoot != null)
        {
            basePosition = visualRoot.localPosition;
            baseScale = visualRoot.localScale;
            baseRotation = visualRoot.localRotation;
        }

        if (bodyRenderer != null)
        {
            baseColor = bodyRenderer.color;
        }
    }

    private void OnEnable()
    {
        if (combat != null)
        {
            combat.OnAttackStarted += HandleAttackStarted;
            combat.OnAttackActive += HandleAttackActive;
            combat.OnAttackFinished += HandleAttackFinished;
        }

        if (stats != null)
        {
            stats.OnDamaged += HandleDamaged;
            stats.OnDied += HandleDied;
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
            combat.OnAttackActive -= HandleAttackActive;
            combat.OnAttackFinished -= HandleAttackFinished;
        }

        if (stats != null)
        {
            stats.OnDamaged -= HandleDamaged;
            stats.OnDied -= HandleDied;
        }

        if (statusEffects != null)
        {
            statusEffects.OnStatusStackChanged -= HandleStatusChanged;
        }

        RestoreVisual();
    }

    private void HandleAttackStarted()
    {
        StartMotion(TelegraphRoutine());
    }

    private void HandleAttackActive()
    {
        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.EnemyAttack, 0.75f);
        float direction = Mathf.Sign(transform.localScale.x);
        CombatFeedbackUtility.SpawnSlash(
            effectSprite,
            transform.position + new Vector3(direction * 0.72f, 0.08f, 0f),
            new Color(1f, 0.35f, 0.18f, 0.8f),
            direction,
            15f);
        StartMotion(AttackMotionRoutine());
    }

    private void HandleAttackFinished()
    {
        StopMotion();
        RestoreVisual();
    }

    private void HandleDamaged(DamageInfo damageInfo)
    {
        if (bodyRenderer != null)
        {
            StartCoroutine(FlashRoutine(Color.white, 0.08f));
        }
    }

    private void HandleDied()
    {
        CombatFeedbackUtility.SpawnBurst(effectSprite, transform.position, new Color(1f, 0.18f, 0.12f), 16, 4.5f, 0.32f);
    }

    private void HandleStatusChanged(StatusEffectType type, int stacks)
    {
        if (type != StatusEffectType.Shock || stacks <= 0)
        {
            return;
        }

        CombatFeedbackUtility.Play(audioSource, CombatFeedbackSound.Shock, 0.7f);
        CombatFeedbackUtility.SpawnBurst(effectSprite, transform.position, new Color(1f, 0.9f, 0.08f), 10, 3.4f, 0.24f);
    }

    private IEnumerator TelegraphRoutine()
    {
        float duration = 0.18f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            if (visualRoot != null)
            {
                visualRoot.localPosition = Vector3.Lerp(basePosition, basePosition + Vector3.left * 0.12f, progress);
                visualRoot.localScale = Vector3.Lerp(baseScale, Vector3.Scale(baseScale, new Vector3(0.9f, 1.12f, 1f)), progress);
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.color = Color.Lerp(baseColor, new Color(1f, 0.62f, 0.12f), progress);
            }

            yield return null;
        }

        motionRoutine = null;
    }

    private IEnumerator AttackMotionRoutine()
    {
        float duration = 0.16f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float pulse = Mathf.Sin(progress * Mathf.PI);

            if (visualRoot != null)
            {
                visualRoot.localPosition = basePosition + Vector3.right * pulse * 0.24f;
                visualRoot.localScale = Vector3.Scale(baseScale, new Vector3(1f + pulse * 0.14f, 1f - pulse * 0.08f, 1f));
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.color = Color.Lerp(baseColor, Color.white, pulse * 0.7f);
            }

            yield return null;
        }

        motionRoutine = null;
        RestoreVisual();
    }

    private IEnumerator FlashRoutine(Color flashColor, float duration)
    {
        Color original = bodyRenderer.color;
        bodyRenderer.color = flashColor;
        yield return new WaitForSeconds(duration);

        if (bodyRenderer != null)
        {
            bodyRenderer.color = original;
        }
    }

    private void StartMotion(IEnumerator routine)
    {
        StopMotion();
        motionRoutine = StartCoroutine(routine);
    }

    private void StopMotion()
    {
        if (motionRoutine != null)
        {
            StopCoroutine(motionRoutine);
            motionRoutine = null;
        }
    }

    private void RestoreVisual()
    {
        if (visualRoot != null)
        {
            visualRoot.localPosition = basePosition;
            visualRoot.localScale = baseScale;
            visualRoot.localRotation = baseRotation;
        }

        if (bodyRenderer != null)
        {
            bodyRenderer.color = baseColor;
        }
    }
}
