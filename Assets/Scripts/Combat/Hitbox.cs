using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hitbox : MonoBehaviour
{
    [SerializeField] private bool disableOnAwake = true;
    [SerializeField] private LayerMask targetLayers = ~0;

    private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();
    private Collider2D hitCollider;
    private DamageInfo activeDamageInfo;
    private bool isActive;

    public event Action<DamageInfo, IDamageable> OnHit;

    private void Awake()
    {
        hitCollider = GetComponent<Collider2D>();
        hitCollider.isTrigger = true;

        if (disableOnAwake)
        {
            Deactivate();
        }
    }

    public void Activate(DamageInfo damageInfo)
    {
        activeDamageInfo = damageInfo;
        hitTargets.Clear();
        isActive = true;

        if (hitCollider != null)
        {
            hitCollider.enabled = true;
        }
    }

    public void Deactivate()
    {
        isActive = false;
        hitTargets.Clear();

        if (hitCollider != null)
        {
            hitCollider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHit(other);
    }

    private void TryHit(Collider2D other)
    {
        if (!isActive || !IsInTargetLayer(other.gameObject.layer))
        {
            return;
        }

        if (!other.TryGetComponent(out Hurtbox hurtbox))
        {
            hurtbox = other.GetComponentInParent<Hurtbox>();
        }

        if (hurtbox == null || hurtbox.Owner == null || hitTargets.Contains(hurtbox.Owner))
        {
            return;
        }

        if (activeDamageInfo.attacker != null && hurtbox.Owner.Transform == activeDamageInfo.attacker.transform)
        {
            return;
        }

        hitTargets.Add(hurtbox.Owner);
        hurtbox.ReceiveHit(activeDamageInfo);
        OnHit?.Invoke(activeDamageInfo, hurtbox.Owner);
    }

    private bool IsInTargetLayer(int layer)
    {
        return (targetLayers.value & (1 << layer)) != 0;
    }
}
