using System;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyStats : MonoBehaviour, IDamageable
{
    public static event Action<EnemyStats> OnAnyEnemyDied;

    [Header("Health")]
    [SerializeField] private float maxHealth = 35f;
    [SerializeField] private float currentHealth = 35f;

    [Header("Combat")]
    [SerializeField] private float attackPower = 8f;
    [SerializeField] private float defense;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.2f;

    [Header("Progression")]
    [SerializeField] private int experienceReward = 20;

    [Header("Death")]
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 0.15f;

    private KnockbackHandler knockbackHandler;

    public event Action<DamageInfo> OnDamaged;
    public event Action OnDied;

    public bool IsDead { get; private set; }
    public Transform Transform => transform;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float AttackPower => attackPower;
    public float Defense => defense;
    public float MoveSpeed => moveSpeed;
    public int ExperienceReward => Mathf.Max(0, experienceReward);

    private void Awake()
    {
        currentHealth = Mathf.Clamp(currentHealth <= 0f ? maxHealth : currentHealth, 0f, maxHealth);
        knockbackHandler = GetComponent<KnockbackHandler>();
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (IsDead)
        {
            return;
        }

        float finalDamage = DamageSystem.CalculateFinalDamage(damageInfo.damage, defense, damageInfo.isCritical);
        currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

        knockbackHandler?.ApplyKnockback(damageInfo.knockbackDirection, damageInfo.knockbackForce);
        DamageSystem.ApplyStatusEffect(gameObject, damageInfo);

        OnDamaged?.Invoke(damageInfo);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        OnDied?.Invoke();
        OnAnyEnemyDied?.Invoke(this);
        UnityEngine.Debug.Log($"{name} died.");

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}
