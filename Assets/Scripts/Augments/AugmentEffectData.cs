using UnityEngine;

[System.Serializable]
public class AugmentEffectData
{
    [SerializeField] private AugmentEffectType effectType;
    [SerializeField] private StatType statType;
    [SerializeField] private float value;
    [SerializeField] private int statusStacks = 1;
    [SerializeField] private CombatTag requiredTag;

    public AugmentEffectType EffectType => effectType;
    public StatType StatType => statType;
    public float Value => value;
    public int StatusStacks => Mathf.Max(1, statusStacks);
    public CombatTag RequiredTag => requiredTag;
}
