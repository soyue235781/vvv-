using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private PlayerStats stats;
    [SerializeField] private Transform groundCheck;

    [Header("Movement")]
    [SerializeField] private float fallbackMoveSpeed = 7f;
    [SerializeField] private float fallbackJumpForce = 13f;
    [SerializeField] private float groundCheckRadius = 0.16f;
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.14f;

    private Rigidbody2D body;
    private KnockbackHandler knockbackHandler;
    private float nextDashTime;

    public event Action OnDashStarted;
    public event Action OnDashEnded;
    public bool IsGrounded { get; private set; }
    public bool IsDashing { get; private set; }
    public int FacingDirection { get; private set; } = 1;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        knockbackHandler = GetComponent<KnockbackHandler>();
        input ??= GetComponent<PlayerInputHandler>();
        stats ??= GetComponent<PlayerStats>();
    }

    private void Update()
    {
        RefreshGrounded();

        if (input == null || stats != null && stats.IsDead)
        {
            return;
        }

        if (input.JumpPressed)
        {
            TryJump();
        }

        if (input.DashPressed)
        {
            TryDash();
        }
    }

    private void FixedUpdate()
    {
        if (input == null || IsDashing || (stats != null && stats.IsDead) || (knockbackHandler != null && knockbackHandler.IsKnockbackActive))
        {
            return;
        }

        float horizontal = input.Horizontal;
        float moveSpeed = stats != null ? stats.MoveSpeed : fallbackMoveSpeed;
        body.linearVelocity = new Vector2(horizontal * moveSpeed, body.linearVelocity.y);

        if (Mathf.Abs(horizontal) > 0.01f)
        {
            Face(horizontal > 0f ? 1 : -1);
        }
    }

    public void Face(int direction)
    {
        if (direction == 0)
        {
            return;
        }

        FacingDirection = direction > 0 ? 1 : -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * FacingDirection;
        transform.localScale = scale;
    }

    private void TryJump()
    {
        if (!IsGrounded || IsDashing)
        {
            return;
        }

        float jumpForce = stats != null ? stats.JumpForce : fallbackJumpForce;
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
    }

    private void TryDash()
    {
        float cooldown = stats != null ? stats.DashCooldown : 0.6f;
        if (IsDashing || Time.time < nextDashTime)
        {
            return;
        }

        nextDashTime = Time.time + cooldown;
        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        IsDashing = true;
        OnDashStarted?.Invoke();

        body.linearVelocity = new Vector2(FacingDirection * dashSpeed, 0f);
        yield return new WaitForSeconds(dashDuration);

        IsDashing = false;
        OnDashEnded?.Invoke();
    }

    private void RefreshGrounded()
    {
        if (groundCheck == null)
        {
            IsGrounded = Mathf.Abs(body.linearVelocity.y) < 0.05f;
            return;
        }

        IsGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
