using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Rogue Sword/Augments/Augment Definition", fileName = "AugmentDefinition")]
public class AugmentDefinition : ScriptableObject
{
    [SerializeField] private string augmentId;
    [SerializeField] private string displayName;
    [TextArea]
    [SerializeField] private string description;
    [SerializeField] private AugmentCategory category;
    [SerializeField] private AugmentRarity rarity;
    [SerializeField] private List<CombatTag> primaryTags = new List<CombatTag>();
    [SerializeField] private List<CombatTag> secondaryTags = new List<CombatTag>();
    [SerializeField] private bool isConstraintAugment;
    [SerializeField] private List<AugmentEffectData> effects = new List<AugmentEffectData>();

    public string AugmentId => augmentId;
    public string DisplayName => displayName;
    public string Description => description;
    public AugmentCategory Category => category;
    public AugmentRarity Rarity => rarity;
    public IReadOnlyList<CombatTag> PrimaryTags => primaryTags;
    public IReadOnlyList<CombatTag> SecondaryTags => secondaryTags;
    public bool IsConstraintAugment => isConstraintAugment;
    public IReadOnlyList<AugmentEffectData> Effects => effects;
}
