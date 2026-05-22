using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private PlayerStats stats;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DeadHash = Animator.StringToHash("Dead");

    private void Awake()
    {
        animator ??= GetComponentInChildren<Animator>();
        movement ??= GetComponent<PlayerMovement>();
        combat ??= GetComponent<PlayerCombat>();
        stats ??= GetComponent<PlayerStats>();

        if (combat != null)
        {
            combat.OnAttackStarted += HandleAttackStarted;
        }

        if (stats != null)
        {
            stats.OnDied += HandleDied;
        }
    }

    private void OnDestroy()
    {
        if (combat != null)
        {
            combat.OnAttackStarted -= HandleAttackStarted;
        }

        if (stats != null)
        {
            stats.OnDied -= HandleDied;
        }
    }

    private void Update()
    {
        if (animator == null || movement == null)
        {
            return;
        }

        animator.SetFloat(SpeedHash, Mathf.Abs(GetComponent<Rigidbody2D>().linearVelocity.x));
        animator.SetBool(GroundedHash, movement.IsGrounded);
    }

    private void HandleAttackStarted(int comboIndex)
    {
        if (animator != null)
        {
            animator.SetTrigger(AttackHash);
        }
    }

    private void HandleDied()
    {
        if (animator != null)
        {
            animator.SetBool(DeadHash, true);
        }
    }
}
