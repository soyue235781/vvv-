using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class BuildTagTracker : MonoBehaviour
{
    private readonly Dictionary<CombatTag, int> scores = new Dictionary<CombatTag, int>();

    public void Recalculate(IReadOnlyList<AugmentRuntimeData> augments)
    {
        scores.Clear();

        if (augments == null)
        {
            return;
        }

        foreach (AugmentRuntimeData runtimeData in augments)
        {
            AugmentDefinition augment = runtimeData.Definition;
            if (augment == null)
            {
                continue;
            }

            foreach (CombatTag tag in augment.PrimaryTags)
            {
                AddScore(tag, 2 * runtimeData.StackCount);
            }

            foreach (CombatTag tag in augment.SecondaryTags)
            {
                AddScore(tag, runtimeData.StackCount);
            }
        }
    }

    public int GetScore(CombatTag tag)
    {
        return scores.TryGetValue(tag, out int score) ? score : 0;
    }

    public bool TryGetTopTag(out CombatTag topTag)
    {
        topTag = default;
        int bestScore = 0;

        foreach (KeyValuePair<CombatTag, int> pair in scores)
        {
            if (pair.Value > bestScore)
            {
                bestScore = pair.Value;
                topTag = pair.Key;
            }
        }

        return bestScore > 0;
    }

    public void LogCurrentTags()
    {
        if (scores.Count == 0)
        {
            UnityEngine.Debug.Log("Build tags: none");
            return;
        }

        foreach (KeyValuePair<CombatTag, int> pair in scores)
        {
            UnityEngine.Debug.Log($"Build tag {pair.Key}: {pair.Value}");
        }
    }

    private void AddScore(CombatTag tag, int amount)
    {
        scores.TryGetValue(tag, out int current);
        scores[tag] = current + amount;
    }
}
