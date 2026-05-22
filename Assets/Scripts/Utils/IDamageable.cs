using UnityEngine;

public interface IDamageable
{
    bool IsDead { get; }
    Transform Transform { get; }
    void TakeDamage(DamageInfo damageInfo);
}
