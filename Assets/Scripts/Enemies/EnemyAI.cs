using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private EnemyStats stats;
    [SerializeField] private EnemyCombat combat;
    [SerializeField] private StatusEffectController statusEffects;

    [Header("AI")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float attackRange = 1.4f;
    [SerializeField] private float stopDistance = 1.05f;

    private Rigidbody2D body;
    private KnockbackHandler knockbackHandler;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        knockbackHandler = GetComponent<KnockbackHandler>();
        stats ??= GetComponent<EnemyStats>();
        combat ??= GetComponent<EnemyCombat>();
        statusEffects ??= GetComponent<StatusEffectController>();
    }

    private void Start()
    {
        if (target == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void FixedUpdate()
    {
        if (target == null || stats == null || stats.IsDead || combat == null)
        {
            Stop();
            return;
        }

        if (statusEffects != null && statusEffects.IsStunned || knockbackHandler != null && knockbackHandler.IsKnockbackActive)
        {
            Stop();
            return;
        }

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > detectionRange)
        {
            Stop();
            return;
        }

        FaceTarget();

        if (distance <= attackRange)
        {
            Stop();
            combat.TryAttack(target);
            return;
        }

        if (distance > stopDistance)
        {
            float direction = Mathf.Sign(target.position.x - transform.position.x);
            body.linearVelocity = new Vector2(direction * stats.MoveSpeed, body.linearVelocity.y);
        }
        else
        {
            Stop();
        }
    }

    private void FaceTarget()
    {
        float deltaX = target.position.x - transform.position.x;
        if (Mathf.Abs(deltaX) < 0.01f)
        {
            return;
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(deltaX);
        transform.localScale = scale;
    }

    private void Stop()
    {
        if (body != null)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }
    }
}
