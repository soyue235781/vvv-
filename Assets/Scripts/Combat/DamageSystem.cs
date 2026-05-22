using UnityEngine;

public static class DamageSystem
{
    public static float CalculateFinalDamage(float rawDamage, float defense, bool isCritical)
    {
        float criticalMultiplier = isCritical ? 1.5f : 1f;
        float mitigated = Mathf.Max(1f, rawDamage * criticalMultiplier - defense);
        return mitigated;
    }

    public static void ApplyStatusEffect(GameObject target, DamageInfo damageInfo, float buildUpMultiplier = 1f)
    {
        if (target == null || damageInfo.statusEffectType == StatusEffectType.None || damageInfo.statusStacks <= 0)
        {
            return;
        }

        StatusEffectController statusController = target.GetComponentInParent<StatusEffectController>();
        if (statusController == null)
        {
            return;
        }

        int finalStacks = Mathf.Max(1, Mathf.RoundToInt(damageInfo.statusStacks * buildUpMultiplier));
        statusController.ApplyStatusEffect(damageInfo.statusEffectType, finalStacks, damageInfo.attacker);
    }
}
