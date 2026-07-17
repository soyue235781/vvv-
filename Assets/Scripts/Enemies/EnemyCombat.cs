using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private Hitbox attackHitbox;

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 1.1f;
    [SerializeField] private float startupTime = 0.18f;
    [SerializeField] private float activeTime = 0.16f;
    [SerializeField] private float recoveryTime = 0.24f;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private Vector2 knockbackDirection = new Vector2(1f, 0.1f);

    private bool isAttacking;
    private float nextAttackTime;

    public event Action OnAttackStarted;
    public event Action OnAttackActive;
    public event Action OnAttackFinished;

    private void Awake()
    {
        stats ??= GetComponent<EnemyStats>();

        if (attackHitbox == null)
        {
            attackHitbox = GetComponentInChildren<Hitbox>(true);
        }
    }

    public void TryAttack(Transform target)
    {
        if (isAttacking || Time.time < nextAttackTime || stats == null || stats.IsDead)
        {
            return;
        }

        StartCoroutine(AttackRoutine(target));
    }

    private IEnumerator AttackRoutine(Transform target)
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;
        OnAttackStarted?.Invoke();

        yield return new WaitForSeconds(startupTime);

        Vector2 direction = target != null
            ? (target.position - transform.position).normalized
            : Vector2.right * Mathf.Sign(transform.localScale.x);

        Vector2 finalKnockback = knockbackDirection;
        finalKnockback.x = Mathf.Abs(finalKnockback.x) * Mathf.Sign(direction.x == 0f ? transform.localScale.x : direction.x);

        DamageInfo damageInfo = new DamageInfo(
            gameObject,
            stats.AttackPower,
            knockbackForce,
            finalKnockback,
            new List<CombatTag>());

        OnAttackActive?.Invoke();
        attackHitbox?.Activate(damageInfo);
        yield return new WaitForSeconds(activeTime);
        attackHitbox?.Deactivate();

        yield return new WaitForSeconds(recoveryTime);
        isAttacking = false;
        OnAttackFinished?.Invoke();
    }
}
