using System.Collections.Generic;
using UnityEngine;

public class AugmentEffectProcessor : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    private void Awake()
    {
        playerStats ??= GetComponent<PlayerStats>();
    }

    public void ApplyPermanentEffects(AugmentDefinition augment)
    {
        if (augment == null || playerStats == null)
        {
            return;
        }

        foreach (AugmentEffectData effect in augment.Effects)
        {
            if (effect.EffectType == AugmentEffectType.ModifyStat)
            {
                playerStats.ApplyStatModifier(effect.StatType, effect.Value);
            }
        }
    }

    public void ModifyOutgoingDamage(IReadOnlyList<AugmentRuntimeData> augments, ref DamageInfo damageInfo)
    {
        if (augments == null)
        {
            return;
        }

        foreach (AugmentRuntimeData runtimeData in augments)
        {
            AugmentDefinition augment = runtimeData.Definition;
            if (augment == null)
            {
                continue;
            }

            foreach (AugmentEffectData effect in augment.Effects)
            {
                if (effect.EffectType == AugmentEffectType.OnDashAttack_BonusDamage && damageInfo.HasTag(CombatTag.Dash))
                {
                    damageInfo.damage += effect.Value * runtimeData.StackCount;
                }
            }
        }
    }

    public void ProcessBasicAttackHit(IReadOnlyList<AugmentRuntimeData> augments, DamageInfo damageInfo, IDamageable target)
    {
        if (augments == null || target == null || target.IsDead)
        {
            return;
        }

        foreach (AugmentRuntimeData runtimeData in augments)
        {
            AugmentDefinition augment = runtimeData.Definition;
            if (augment == null)
            {
                continue;
            }

            foreach (AugmentEffectData effect in augment.Effects)
            {
                switch (effect.EffectType)
                {
                    case AugmentEffectType.OnBasicAttackHit_ApplyShock:
                        ApplyShock(target, effect.StatusStacks * runtimeData.StackCount, damageInfo.attacker);
                        break;
                    case AugmentEffectType.TriggerBonusDamage:
                        ApplyBonusDamage(target, effect.Value * runtimeData.StackCount, damageInfo.attacker);
                        break;
                }
            }
        }
    }

    public void ProcessParrySuccess(IReadOnlyList<AugmentRuntimeData> augments, DamageInfo incomingDamage)
    {
        if (augments == null || incomingDamage.attacker == null)
        {
            return;
        }

        StatusEffectController attackerStatus = incomingDamage.attacker.GetComponentInParent<StatusEffectController>();
        if (attackerStatus == null)
        {
            return;
        }

        foreach (AugmentRuntimeData runtimeData in augments)
        {
            AugmentDefinition augment = runtimeData.Definition;
            if (augment == null)
            {
                continue;
            }

            foreach (AugmentEffectData effect in augment.Effects)
            {
                if (effect.EffectType == AugmentEffectType.OnParrySuccess_ApplyShock)
                {
                    attackerStatus.ApplyStatusEffect(StatusEffectType.Shock, effect.StatusStacks * runtimeData.StackCount, gameObject);
                }
            }
        }
    }

    private void ApplyShock(IDamageable target, int stacks, GameObject source)
    {
        StatusEffectController statusController = target.Transform.GetComponentInParent<StatusEffectController>();
        if (statusController != null)
        {
            statusController.ApplyStatusEffect(StatusEffectType.Shock, stacks, source);
        }
    }

    private void ApplyBonusDamage(IDamageable target, float damage, GameObject source)
    {
        if (damage <= 0f || target.IsDead)
        {
            return;
        }

        DamageInfo bonusDamage = new DamageInfo(
            source,
            damage,
            0f,
            Vector2.zero,
            new List<CombatTag> { CombatTag.BasicAttack });

        target.TakeDamage(bonusDamage);
    }
}
