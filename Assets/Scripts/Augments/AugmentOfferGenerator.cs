using System.Collections.Generic;
using UnityEngine;

public class AugmentOfferGenerator : MonoBehaviour
{
    [SerializeField] private List<AugmentDefinition> availableAugments = new List<AugmentDefinition>();
    [SerializeField] private BuildTagTracker buildTagTracker;

    private void Awake()
    {
        buildTagTracker ??= GetComponent<BuildTagTracker>();
    }

    public List<AugmentDefinition> GenerateOffers(int count = 3)
    {
        List<AugmentDefinition> offers = new List<AugmentDefinition>();
        if (availableAugments.Count == 0 || count <= 0)
        {
            return offers;
        }

        if (buildTagTracker != null && buildTagTracker.TryGetTopTag(out CombatTag topTag))
        {
            AddRandomMatchingTag(offers, topTag);
        }

        AddRandomByCategory(offers, AugmentCategory.Bridge);
        AddRandomByCategory(offers, AugmentCategory.Utility);

        while (offers.Count < count && offers.Count < availableAugments.Count)
        {
            AugmentDefinition random = availableAugments[Random.Range(0, availableAugments.Count)];
            AddUnique(offers, random);
        }

        return offers;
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
        foreach (AugmentDefinition augment in availableAugments)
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
        foreach (AugmentDefinition augment in availableAugments)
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
}
