using UnityEngine;

[System.Serializable]
public class AugmentRuntimeData
{
    [SerializeField] private AugmentDefinition definition;
    [SerializeField] private int stackCount = 1;
    [SerializeField] private float acquiredTime;

    public AugmentDefinition Definition => definition;
    public int StackCount => stackCount;
    public float AcquiredTime => acquiredTime;

    public AugmentRuntimeData(AugmentDefinition definition)
    {
        this.definition = definition;
        acquiredTime = Time.time;
    }

    public void AddStack()
    {
        stackCount++;
    }
}
