using UnityEngine;

[DisallowMultipleComponent]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private PlayerDefense defense;
    [SerializeField] private PlayerStats stats;

    [Header("Warrior State Names")]
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string runState = "Run";
    [SerializeField] private string attackState = "Attack";
    [SerializeField] private string dashState = "Dash NoDust";
    [SerializeField] private string parryState = "Croush";
    [SerializeField] private string hurtState = "Hurt NoEffect";
    [SerializeField] private string deathState = "Death NoEffect";
    [SerializeField] private string jumpState = "jump";
    [SerializeField] private string fallState = "Fall";

    [Header("Action Playback")]
    [SerializeField, Min(0.01f)] private float attackPlaybackSpeed = 3f;
    [SerializeField, Min(0f)] private float attackLockDuration = 0.4f;
    [SerializeField, Min(0.01f)] private float dashPlaybackSpeed = 3.2f;
    [SerializeField, Min(0f)] private float dashLockDuration = 0.22f;
    [SerializeField, Min(0.01f)] private float parryPlaybackSpeed = 1.4f;
    [SerializeField, Min(0f)] private float parryLockDuration = 0.46f;
    [SerializeField, Min(0.01f)] private float hurtPlaybackSpeed = 0.6f;
    [SerializeField, Min(0f)] private float hurtLockDuration = 0.12f;

    private const string BaseLayerPrefix = "Base Layer.";

    private int currentStateHash;
    private float stateLockedUntil;
    private bool isDead;

    private bool HasAnimator => animator != null && animator.runtimeAnimatorController != null;

    private void Awake()
    {
        animator ??= GetComponentInChildren<Animator>();
        body ??= GetComponent<Rigidbody2D>();
        movement ??= GetComponent<PlayerMovement>();
        combat ??= GetComponent<PlayerCombat>();
        defense ??= GetComponent<PlayerDefense>();
        stats ??= GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        if (combat != null)
        {
            combat.OnAttackStarted += HandleAttackStarted;
        }

        if (movement != null)
        {
            movement.OnDashStarted += HandleDashStarted;
        }

        if (defense != null)
        {
            defense.OnParryStarted += HandleParryStarted;
        }

        if (stats != null)
        {
            stats.OnDamaged += HandleDamaged;
            stats.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (combat != null)
        {
            combat.OnAttackStarted -= HandleAttackStarted;
        }

        if (movement != null)
        {
            movement.OnDashStarted -= HandleDashStarted;
        }

        if (defense != null)
        {
            defense.OnParryStarted -= HandleParryStarted;
        }

        if (stats != null)
        {
            stats.OnDamaged -= HandleDamaged;
            stats.OnDied -= HandleDied;
        }

        if (animator != null)
        {
            animator.speed = 1f;
        }
    }

    private void Update()
    {
        if (!HasAnimator || isDead || movement == null || body == null || Time.time < stateLockedUntil)
        {
            return;
        }

        animator.speed = 1f;

        if (!movement.IsGrounded)
        {
            PlayIfChanged(body.linearVelocity.y > 0.1f ? jumpState : fallState);
        }
        else if (Mathf.Abs(body.linearVelocity.x) > 0.1f)
        {
            PlayIfChanged(runState);
        }
        else
        {
            PlayIfChanged(idleState);
        }
    }

    private void HandleAttackStarted(int comboIndex)
    {
        PlayLocked(attackState, attackPlaybackSpeed, attackLockDuration);
    }

    private void HandleDashStarted()
    {
        PlayLocked(dashState, dashPlaybackSpeed, dashLockDuration);
    }

    private void HandleParryStarted()
    {
        PlayLocked(parryState, parryPlaybackSpeed, parryLockDuration);
    }

    private void HandleDamaged(DamageInfo damageInfo)
    {
        PlayLocked(hurtState, hurtPlaybackSpeed, hurtLockDuration);
    }

    private void HandleDied()
    {
        if (!HasAnimator)
        {
            return;
        }

        isDead = true;
        stateLockedUntil = float.PositiveInfinity;
        PlayState(deathState, 1f, true);
    }

    private void PlayLocked(string stateName, float playbackSpeed, float lockDuration)
    {
        if (isDead || !HasAnimator)
        {
            return;
        }

        stateLockedUntil = Time.time + lockDuration;
        PlayState(stateName, playbackSpeed, true);
    }

    private void PlayIfChanged(string stateName)
    {
        PlayState(stateName, 1f, false);
    }

    private void PlayState(string stateName, float playbackSpeed, bool restart)
    {
        if (!HasAnimator || string.IsNullOrWhiteSpace(stateName))
        {
            return;
        }

        int stateHash = Animator.StringToHash(BaseLayerPrefix + stateName);
        if (!animator.HasState(0, stateHash) || (!restart && currentStateHash == stateHash))
        {
            return;
        }

        animator.speed = playbackSpeed;
        animator.Play(stateHash, 0, 0f);
        currentStateHash = stateHash;
    }
}
