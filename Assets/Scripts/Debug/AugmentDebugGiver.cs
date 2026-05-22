using UnityEngine;

public class AugmentDebugGiver : MonoBehaviour
{
    [SerializeField] private AugmentManager augmentManager;
    [SerializeField] private AugmentDefinition augmentToGive;
    [SerializeField] private bool giveOnStart;

    private void Awake()
    {
        augmentManager ??= GetComponent<AugmentManager>();
        augmentManager ??= FindFirstObjectByType<AugmentManager>();
    }

    private void Start()
    {
        if (giveOnStart)
        {
            Give();
        }
    }

    [ContextMenu("Give Augment")]
    public void Give()
    {
        if (augmentManager == null || augmentToGive == null)
        {
            UnityEngine.Debug.LogWarning("AugmentDebugGiver requires an AugmentManager and AugmentDefinition.");
            return;
        }

        augmentManager.AddAugment(augmentToGive);
    }
}
