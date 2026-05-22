using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class AugmentManager : MonoBehaviour
{
    [SerializeField] private AugmentEffectProcessor effectProcessor;
    [SerializeField] private BuildTagTracker buildTagTracker;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerDefense playerDefense;
    [SerializeField] private List<AugmentRuntimeData> acquiredAugments = new List<AugmentRuntimeData>();

    public event Action<AugmentDefinition> OnAugmentAdded;
    public IReadOnlyList<AugmentRuntimeData> AcquiredAugments => acquiredAugments;

    private void Awake()
    {
        effectProcessor ??= GetComponent<AugmentEffectProcessor>();
        buildTagTracker ??= GetComponent<BuildTagTracker>();
        playerCombat ??= GetComponent<PlayerCombat>();
        playerDefense ??= GetComponent<PlayerDefense>();

        if (effectProcessor == null)
        {
            effectProcessor = gameObject.AddComponent<AugmentEffectProcessor>();
        }

        if (playerCombat != null)
        {
            playerCombat.OnBasicAttackHit += HandleBasicAttackHit;
        }

        if (playerDefense != null)
        {
            playerDefense.OnParrySuccess += HandleParrySuccess;
        }
    }

    private void OnDestroy()
    {
        if (playerCombat != null)
        {
            playerCombat.OnBasicAttackHit -= HandleBasicAttackHit;
        }

        if (playerDefense != null)
        {
            playerDefense.OnParrySuccess -= HandleParrySuccess;
        }
    }

    public void AddAugment(AugmentDefinition augment)
    {
        if (augment == null)
        {
            return;
        }

        AugmentRuntimeData existing = acquiredAugments.Find(data => data.Definition == augment);
        if (existing != null)
        {
            existing.AddStack();
        }
        else
        {
            acquiredAugments.Add(new AugmentRuntimeData(augment));
        }

        effectProcessor.ApplyPermanentEffects(augment);
        buildTagTracker?.Recalculate(acquiredAugments);
        OnAugmentAdded?.Invoke(augment);

        UnityEngine.Debug.Log($"Added augment: {augment.DisplayName}");
    }

    public void ModifyOutgoingDamage(ref DamageInfo damageInfo)
    {
        effectProcessor?.ModifyOutgoingDamage(acquiredAugments, ref damageInfo);
    }

    private void HandleBasicAttackHit(DamageInfo damageInfo, IDamageable target)
    {
        effectProcessor?.ProcessBasicAttackHit(acquiredAugments, damageInfo, target);
    }

    private void HandleParrySuccess(DamageInfo incomingDamage)
    {
        effectProcessor?.ProcessParrySuccess(acquiredAugments, incomingDamage);
    }
}
