using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct DamageInfo
{
    public GameObject attacker;
    public float damage;
    public float knockbackForce;
    public Vector2 knockbackDirection;
    public bool isCritical;
    public List<CombatTag> tags;
    public StatusEffectType statusEffectType;
    public int statusStacks;

    public DamageInfo(
        GameObject attacker,
        float damage,
        float knockbackForce,
        Vector2 knockbackDirection,
        List<CombatTag> tags = null,
        StatusEffectType statusEffectType = StatusEffectType.None,
        int statusStacks = 0,
        bool isCritical = false)
    {
        this.attacker = attacker;
        this.damage = damage;
        this.knockbackForce = knockbackForce;
        this.knockbackDirection = knockbackDirection;
        this.isCritical = isCritical;
        this.tags = tags != null ? new List<CombatTag>(tags) : new List<CombatTag>();
        this.statusEffectType = statusEffectType;
        this.statusStacks = statusStacks;
    }

    public bool HasTag(CombatTag tag)
    {
        return tags != null && tags.Contains(tag);
    }

    public void AddTag(CombatTag tag)
    {
        tags ??= new List<CombatTag>();

        if (!tags.Contains(tag))
        {
            tags.Add(tag);
        }
    }
}
