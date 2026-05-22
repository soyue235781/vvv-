using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectController : MonoBehaviour
{
    [Header("Shock")]
    [SerializeField] private int shockTriggerStacks = 3;
    [SerializeField] private float shockBonusDamage = 5f;
    [SerializeField] private float shockStunDuration = 0.15f;
    [SerializeField] private bool logShockEvents = true;

    private readonly Dictionary<StatusEffectType, StatusEffectInstance> effects = new Dictionary<StatusEffectType, StatusEffectInstance>();
    private IDamageable damageable;
    private Coroutine stunRoutine;

    public event Action<StatusEffectType, int> OnStatusStackChanged;
    public bool IsStunned { get; private set; }

    private void Awake()
    {
        damageable = GetComponentInParent<IDamageable>();
    }

    public int GetStacks(StatusEffectType type)
    {
        return effects.TryGetValue(type, out StatusEffectInstance instance) ? instance.Stacks : 0;
    }

    public void ApplyStatusEffect(StatusEffectType type, int stacks, GameObject source)
    {
        if (type == StatusEffectType.None || stacks <= 0)
        {
            return;
        }

        if (!effects.TryGetValue(type, out StatusEffectInstance instance))
        {
            instance = new StatusEffectInstance(type);
            effects.Add(type, instance);
        }

        instance.AddStacks(stacks);
        OnStatusStackChanged?.Invoke(type, instance.Stacks);

        if (type == StatusEffectType.Shock)
        {
            ResolveShock(instance, source);
        }
    }

    private void ResolveShock(StatusEffectInstance shock, GameObject source)
    {
        if (logShockEvents)
        {
            UnityEngine.Debug.Log($"{name} Shock stacks: {shock.Stacks}");
        }

        if (shock.Stacks < shockTriggerStacks)
        {
            return;
        }

        shock.Clear();
        OnStatusStackChanged?.Invoke(StatusEffectType.Shock, 0);

        if (damageable != null && !damageable.IsDead && shockBonusDamage > 0f)
        {
            DamageInfo bonusDamage = new DamageInfo(
                source,
                shockBonusDamage,
                0f,
                Vector2.zero,
                new List<CombatTag> { CombatTag.Shock, CombatTag.Control });

            damageable.TakeDamage(bonusDamage);
        }

        if (shockStunDuration > 0f)
        {
            if (stunRoutine != null)
            {
                StopCoroutine(stunRoutine);
            }

            stunRoutine = StartCoroutine(StunRoutine(shockStunDuration));
        }
    }

    private IEnumerator StunRoutine(float duration)
    {
        IsStunned = true;
        yield return new WaitForSeconds(duration);
        IsStunned = false;
        stunRoutine = null;
    }
}
