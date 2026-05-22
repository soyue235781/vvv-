using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AttackDefinition
{
    [Header("Damage")]
    [SerializeField] private string attackId = "attack";
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private float knockbackForce = 4f;
    [SerializeField] private Vector2 knockbackDirection = new Vector2(1f, 0.15f);
    [SerializeField] private StatusEffectType statusEffectType = StatusEffectType.None;
    [SerializeField] private int statusStacks;
    [SerializeField] private List<CombatTag> tags = new List<CombatTag>();

    [Header("Timing")]
    [SerializeField] private float startupTime = 0.08f;
    [SerializeField] private float activeTime = 0.12f;
    [SerializeField] private float recoveryTime = 0.18f;

    public string AttackId => attackId;
    public float DamageMultiplier => damageMultiplier;
    public float KnockbackForce => knockbackForce;
    public Vector2 KnockbackDirection => knockbackDirection;
    public StatusEffectType StatusEffectType => statusEffectType;
    public int StatusStacks => statusStacks;
    public IReadOnlyList<CombatTag> Tags => tags;
    public float StartupTime => startupTime;
    public float ActiveTime => activeTime;
    public float RecoveryTime => recoveryTime;
}
