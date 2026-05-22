using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private MonoBehaviour damageableSource;
    [SerializeField] private bool canReceiveHits = true;

    private Collider2D hurtCollider;

    public IDamageable Owner { get; private set; }

    private void Awake()
    {
        hurtCollider = GetComponent<Collider2D>();
        hurtCollider.isTrigger = true;

        if (damageableSource != null)
        {
            Owner = damageableSource as IDamageable;
        }

        Owner ??= GetComponentInParent<IDamageable>();
    }

    public void SetReceiveHits(bool value)
    {
        canReceiveHits = value;
    }

    public void ReceiveHit(DamageInfo damageInfo)
    {
        if (!canReceiveHits || Owner == null || Owner.IsDead)
        {
            return;
        }

        Owner.TakeDamage(damageInfo);
    }
}
