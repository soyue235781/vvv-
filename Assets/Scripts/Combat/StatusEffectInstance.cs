using UnityEngine;

[System.Serializable]
public class StatusEffectInstance
{
    [SerializeField] private StatusEffectType type;
    [SerializeField] private int stacks;
    [SerializeField] private float lastAppliedTime;

    public StatusEffectType Type => type;
    public int Stacks => stacks;
    public float LastAppliedTime => lastAppliedTime;

    public StatusEffectInstance(StatusEffectType type)
    {
        this.type = type;
    }

    public void AddStacks(int amount)
    {
        stacks = Mathf.Max(0, stacks + amount);
        lastAppliedTime = Time.time;
    }

    public void Clear()
    {
        stacks = 0;
    }
}
