using System.Collections.Generic;
using UnityEngine;

public class AugmentOfferGenerator : MonoBehaviour
{
    [SerializeField] private List<AugmentDefinition> availableAugments = new List<AugmentDefinition>();
    [SerializeField] private BuildTagTracker buildTagTracker;

    private readonly List<AugmentDefinition> runtimeFallbackAugments = new List<AugmentDefinition>();

    private void Awake()
    {
        buildTagTracker ??= GetComponent<BuildTagTracker>();
    }

    public List<AugmentDefinition> GenerateOffers(int count = 3)
    {
        List<AugmentDefinition> offers = new List<AugmentDefinition>();
        if (count <= 0)
        {
            return offers;
        }

        List<AugmentDefinition> validAugments = GetUniqueValidAugments();
        if (validAugments.Count == 0)
        {
            return offers;
        }

        if (buildTagTracker != null && buildTagTracker.TryGetTopTag(out CombatTag topTag))
        {
            AddRandomMatchingTag(offers, topTag);
        }

        AddRandomByCategory(offers, AugmentCategory.Bridge);
        AddRandomByCategory(offers, AugmentCategory.Utility);

        List<AugmentDefinition> remaining = new List<AugmentDefinition>();
        foreach (AugmentDefinition augment in validAugments)
        {
            if (!offers.Contains(augment))
            {
                remaining.Add(augment);
            }
        }

        while (offers.Count < count && remaining.Count > 0)
        {
            int index = Random.Range(0, remaining.Count);
            offers.Add(remaining[index]);
            remaining.RemoveAt(index);
        }

        return offers;
    }

    private List<AugmentDefinition> GetUniqueValidAugments()
    {
        List<AugmentDefinition> validAugments = new List<AugmentDefinition>();
        foreach (AugmentDefinition augment in availableAugments)
        {
            if (augment != null && !validAugments.Contains(augment))
            {
                validAugments.Add(augment);
            }
        }

        if (validAugments.Count == 0)
        {
            EnsureRuntimeFallbackAugments();
            validAugments.AddRange(runtimeFallbackAugments);
        }

        return validAugments;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < runtimeFallbackAugments.Count; i++)
        {
            if (runtimeFallbackAugments[i] != null)
            {
                Destroy(runtimeFallbackAugments[i]);
            }
        }
    }

    public void LogDummyOffers()
    {
        List<AugmentDefinition> offers = GenerateOffers(3);
        for (int i = 0; i < offers.Count; i++)
        {
            UnityEngine.Debug.Log($"Offer {i + 1}: {offers[i].DisplayName}");
        }
    }

    private void AddRandomMatchingTag(List<AugmentDefinition> offers, CombatTag tag)
    {
        List<AugmentDefinition> candidates = new List<AugmentDefinition>();
        foreach (AugmentDefinition augment in GetUniqueValidAugments())
        {
            if (augment != null && ContainsTag(augment, tag))
            {
                candidates.Add(augment);
            }
        }

        AddRandomCandidate(offers, candidates);
    }

    private void AddRandomByCategory(List<AugmentDefinition> offers, AugmentCategory category)
    {
        List<AugmentDefinition> candidates = new List<AugmentDefinition>();
        foreach (AugmentDefinition augment in GetUniqueValidAugments())
        {
            if (augment != null && augment.Category == category)
            {
                candidates.Add(augment);
            }
        }

        AddRandomCandidate(offers, candidates);
    }

    private void AddRandomCandidate(List<AugmentDefinition> offers, List<AugmentDefinition> candidates)
    {
        if (candidates.Count == 0)
        {
            return;
        }

        AddUnique(offers, candidates[Random.Range(0, candidates.Count)]);
    }

    private void AddUnique(List<AugmentDefinition> offers, AugmentDefinition augment)
    {
        if (augment != null && !offers.Contains(augment))
        {
            offers.Add(augment);
        }
    }

    private bool ContainsTag(AugmentDefinition augment, CombatTag tag)
    {
        foreach (CombatTag primaryTag in augment.PrimaryTags)
        {
            if (primaryTag == tag)
            {
                return true;
            }
        }

        foreach (CombatTag secondaryTag in augment.SecondaryTags)
        {
            if (secondaryTag == tag)
            {
                return true;
            }
        }

        return false;
    }

    private void EnsureRuntimeFallbackAugments()
    {
        if (runtimeFallbackAugments.Count > 0)
        {
            return;
        }

        AugmentDefinition attackPower = CreateRuntimeAugment(
            "runtime_attack_power",
            "기본 공격 강화",
            "공격력이 4 증가합니다.",
            AugmentCategory.Synergy,
            CombatTag.BasicAttack);
        attackPower.AddRuntimeEffect(new AugmentEffectData(
            AugmentEffectType.ModifyStat,
            StatType.AttackPower,
            4f,
            1,
            CombatTag.BasicAttack));

        AugmentDefinition shockBlade = CreateRuntimeAugment(
            "runtime_shock_blade",
            "전격 칼날",
            "기본 공격 적중 시 감전 1중첩을 부여합니다.",
            AugmentCategory.Bridge,
            CombatTag.BasicAttack,
            CombatTag.Shock);
        shockBlade.AddRuntimeEffect(new AugmentEffectData(
            AugmentEffectType.OnBasicAttackHit_ApplyShock,
            StatType.AttackPower,
            0f,
            1,
            CombatTag.BasicAttack));

        AugmentDefinition survival = CreateRuntimeAugment(
            "runtime_survival_defense",
            "생존 본능",
            "방어력이 2 증가합니다.",
            AugmentCategory.Utility,
            CombatTag.Survival);
        survival.AddRuntimeEffect(new AugmentEffectData(
            AugmentEffectType.ModifyStat,
            StatType.Defense,
            2f,
            1,
            CombatTag.Survival));
    }

    private AugmentDefinition CreateRuntimeAugment(
        string id,
        string displayName,
        string description,
        AugmentCategory category,
        params CombatTag[] tags)
    {
        AugmentDefinition augment = ScriptableObject.CreateInstance<AugmentDefinition>();
        augment.name = id;
        augment.InitializeRuntime(id, displayName, description, category, tags);
        runtimeFallbackAugments.Add(augment);
        return augment;
    }
}
