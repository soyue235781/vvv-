using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerStats : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Combat")]
    [SerializeField] private float attackPower = 12f;
    [SerializeField] private float defense = 1f;
    [SerializeField] private bool isInvulnerable;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 13f;
    [SerializeField] private float dashCooldown = 0.55f;

    [Header("Scaling")]
    [SerializeField] private float parryWindowMultiplier = 1f;
    [SerializeField] private float statusBuildUpMultiplier = 1f;

    private KnockbackHandler knockbackHandler;
    private PlayerDefense defenseComponent;

    public event Action<float, float> OnHealthChanged;
    public event Action<DamageInfo> OnDamaged;
    public event Action OnDied;

    public bool IsDead { get; private set; }
    public Transform Transform => transform;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float AttackPower => attackPower;
    public float Defense => defense;
    public float MoveSpeed => moveSpeed;
    public float JumpForce => jumpForce;
    public float DashCooldown => dashCooldown;
    public float ParryWindowMultiplier => parryWindowMultiplier;
    public float StatusBuildUpMultiplier => statusBuildUpMultiplier;
    public bool IsInvulnerable => isInvulnerable;

    private void Awake()
    {
        currentHealth = Mathf.Clamp(currentHealth <= 0f ? maxHealth : currentHealth, 0f, maxHealth);
        knockbackHandler = GetComponent<KnockbackHandler>();
        defenseComponent = GetComponent<PlayerDefense>();
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (IsDead || isInvulnerable)
        {
            return;
        }

        if (defenseComponent != null && defenseComponent.TryParry(damageInfo))
        {
            return;
        }

        float finalDamage = DamageSystem.CalculateFinalDamage(damageInfo.damage, defense, damageInfo.isCritical);
        currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

        knockbackHandler?.ApplyKnockback(damageInfo.knockbackDirection, damageInfo.knockbackForce);
        DamageSystem.ApplyStatusEffect(gameObject, damageInfo, statusBuildUpMultiplier);

        OnDamaged?.Invoke(damageInfo);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    public void ApplyStatModifier(StatType statType, float value)
    {
        switch (statType)
        {
            case StatType.MaxHealth:
                maxHealth += value;
                currentHealth += value;
                break;
            case StatType.AttackPower:
                attackPower += value;
                break;
            case StatType.Defense:
                defense += value;
                break;
            case StatType.MoveSpeed:
                moveSpeed += value;
                break;
            case StatType.JumpForce:
                jumpForce += value;
                break;
            case StatType.DashCooldown:
                dashCooldown = Mathf.Max(0.05f, dashCooldown + value);
                break;
            case StatType.ParryWindowMultiplier:
                parryWindowMultiplier = Mathf.Max(0.1f, parryWindowMultiplier + value);
                break;
            case StatType.StatusBuildUpMultiplier:
                statusBuildUpMultiplier = Mathf.Max(0.1f, statusBuildUpMultiplier + value);
                break;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        OnDied?.Invoke();
        UnityEngine.Debug.Log("Player died.");
    }
}
