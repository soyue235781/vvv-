using UnityEngine;

[DisallowMultipleComponent]
public class EnemySpriteAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private EnemyStats stats;

    [Header("Forest Enemy Frames")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private Sprite[] hitFrames;
    [SerializeField] private Sprite[] deathFrames;

    [Header("Timing")]
    [SerializeField, Min(0.02f)] private float idleFrameDuration = 0.14f;
    [SerializeField, Min(0.02f)] private float walkFrameDuration = 0.1f;
    [SerializeField, Min(0.02f)] private float hitFrameDuration = 0.08f;
    [SerializeField, Min(0.02f)] private float deathFrameDuration = 0.08f;

    private AnimationState currentState;
    private int frameIndex;
    private float frameTimer;
    private float hitLockedUntil;
    private bool isDead;

    private enum AnimationState
    {
        None,
        Idle,
        Walk,
        Hit,
        Death
    }

    private void Awake()
    {
        body ??= GetComponent<Rigidbody2D>();
        stats ??= GetComponent<EnemyStats>();
        bodyRenderer ??= GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (stats != null)
        {
            stats.OnDamaged += HandleDamaged;
            stats.OnDied += HandleDied;
        }

        SetState(AnimationState.Idle, true);
    }

    private void OnDisable()
    {
        if (stats != null)
        {
            stats.OnDamaged -= HandleDamaged;
            stats.OnDied -= HandleDied;
        }
    }

    private void Update()
    {
        if (bodyRenderer == null)
        {
            return;
        }

        if (isDead)
        {
            AdvanceFrames(deathFrames, deathFrameDuration, false);
            return;
        }

        if (Time.time < hitLockedUntil)
        {
            AdvanceFrames(hitFrames, hitFrameDuration, false);
            return;
        }

        bool isMoving = body != null && Mathf.Abs(body.linearVelocity.x) > 0.1f;
        AnimationState locomotionState = isMoving ? AnimationState.Walk : AnimationState.Idle;
        SetState(locomotionState, false);
        AdvanceFrames(
            locomotionState == AnimationState.Walk ? walkFrames : idleFrames,
            locomotionState == AnimationState.Walk ? walkFrameDuration : idleFrameDuration,
            true);
    }

    private void HandleDamaged(DamageInfo damageInfo)
    {
        if (isDead || hitFrames == null || hitFrames.Length == 0)
        {
            return;
        }

        hitLockedUntil = Time.time + hitFrames.Length * hitFrameDuration;
        SetState(AnimationState.Hit, true);
    }

    private void HandleDied()
    {
        isDead = true;
        SetState(AnimationState.Death, true);
    }

    private void SetState(AnimationState state, bool restart)
    {
        if (!restart && currentState == state)
        {
            return;
        }

        currentState = state;
        frameIndex = 0;
        frameTimer = 0f;

        Sprite[] frames = GetFrames(state);
        if (bodyRenderer != null && frames != null && frames.Length > 0)
        {
            bodyRenderer.sprite = frames[0];
        }
    }

    private void AdvanceFrames(Sprite[] frames, float duration, bool loop)
    {
        if (frames == null || frames.Length == 0)
        {
            return;
        }

        frameTimer += Time.deltaTime;
        while (frameTimer >= duration)
        {
            frameTimer -= duration;
            frameIndex = loop
                ? (frameIndex + 1) % frames.Length
                : Mathf.Min(frameIndex + 1, frames.Length - 1);
        }

        bodyRenderer.sprite = frames[frameIndex];
    }

    private Sprite[] GetFrames(AnimationState state)
    {
        return state switch
        {
            AnimationState.Walk => walkFrames,
            AnimationState.Hit => hitFrames,
            AnimationState.Death => deathFrames,
            _ => idleFrames
        };
    }
}
