using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private PlayerStats stats;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private Hitbox attackHitbox;
    [SerializeField] private AugmentManager augmentManager;

    [Header("Combo")]
    [SerializeField] private List<AttackDefinition> comboAttacks = new List<AttackDefinition>();
    [SerializeField] private float comboResetTime = 0.75f;

    private int comboIndex;
    private int activeAttackIndex;
    private AttackDefinition activeAttackDefinition;
    private float lastAttackTime;
    private bool isAttacking;

    public event Action<int> OnAttackStarted;
    public event Action<DamageInfo, IDamageable> OnBasicAttackHit;
    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        input ??= GetComponent<PlayerInputHandler>();
        stats ??= GetComponent<PlayerStats>();
        movement ??= GetComponent<PlayerMovement>();
        augmentManager ??= GetComponent<AugmentManager>();

        if (attackHitbox == null)
        {
            attackHitbox = GetComponentInChildren<Hitbox>(true);
        }

        if (attackHitbox != null)
        {
            attackHitbox.OnHit += HandleHitboxHit;
        }

        EnsureDefaultCombo();
    }

    private void OnDestroy()
    {
        if (attackHitbox != null)
        {
            attackHitbox.OnHit -= HandleHitboxHit;
        }
    }

    private void Update()
    {
        if (input == null || stats == null || stats.IsDead)
        {
            return;
        }

        if (input.AttackPressed)
        {
            TryAttack();
        }
    }

    public void TryAttack()
    {
        if (isAttacking || comboAttacks.Count == 0)
        {
            return;
        }

        if (Time.time - lastAttackTime > comboResetTime)
        {
            comboIndex = 0;
        }

        int attackIndex = comboIndex;
        StartCoroutine(AttackRoutine(attackIndex));
        comboIndex = (comboIndex + 1) % comboAttacks.Count;
    }

    public void EnableAttackHitbox()
    {
        if (attackHitbox == null || comboAttacks.Count == 0)
        {
            return;
        }

        AttackDefinition attack = activeAttackDefinition ?? comboAttacks[Mathf.Clamp(activeAttackIndex, 0, comboAttacks.Count - 1)];
        DamageInfo damageInfo = BuildDamageInfo(attack, activeAttackIndex);
        augmentManager?.ModifyOutgoingDamage(ref damageInfo);
        attackHitbox.Activate(damageInfo);
    }

    public void DisableAttackHitbox()
    {
        if (attackHitbox != null)
        {
            attackHitbox.Deactivate();
        }
    }

    private IEnumerator AttackRoutine(int attackIndex)
    {
        isAttacking = true;
        lastAttackTime = Time.time;
        activeAttackIndex = attackIndex;
        activeAttackDefinition = comboAttacks[attackIndex];
        OnAttackStarted?.Invoke(attackIndex);

        AttackDefinition attack = activeAttackDefinition;
        yield return new WaitForSeconds(attack.StartupTime);

        DamageInfo damageInfo = BuildDamageInfo(attack, attackIndex);
        augmentManager?.ModifyOutgoingDamage(ref damageInfo);
        attackHitbox?.Activate(damageInfo);

        yield return new WaitForSeconds(attack.ActiveTime);
        attackHitbox?.Deactivate();

        yield return new WaitForSeconds(attack.RecoveryTime);
        activeAttackDefinition = null;
        isAttacking = false;
    }

    private DamageInfo BuildDamageInfo(AttackDefinition attack, int attackIndex)
    {
        Vector2 knockbackDirection = attack.KnockbackDirection;
        knockbackDirection.x = Mathf.Abs(knockbackDirection.x) * (movement != null ? movement.FacingDirection : 1);

        List<CombatTag> tags = new List<CombatTag> { CombatTag.BasicAttack };
        if (attackIndex > 0)
        {
            tags.Add(CombatTag.Combo);
        }

        if (movement != null && movement.IsDashing)
        {
            tags.Add(CombatTag.Dash);
        }

        foreach (CombatTag tag in attack.Tags)
        {
            if (!tags.Contains(tag))
            {
                tags.Add(tag);
            }
        }

        float attackPower = stats != null ? stats.AttackPower : 10f;
        return new DamageInfo(
            gameObject,
            attackPower * attack.DamageMultiplier,
            attack.KnockbackForce,
            knockbackDirection,
            tags,
            attack.StatusEffectType,
            attack.StatusStacks);
    }

    private void HandleHitboxHit(DamageInfo damageInfo, IDamageable target)
    {
        OnBasicAttackHit?.Invoke(damageInfo, target);
    }

    private void EnsureDefaultCombo()
    {
        if (comboAttacks.Count > 0)
        {
            return;
        }

        comboAttacks.Add(new AttackDefinition());
        comboAttacks.Add(new AttackDefinition());
        comboAttacks.Add(new AttackDefinition());
    }
}
