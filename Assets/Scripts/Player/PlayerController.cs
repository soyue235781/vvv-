using UnityEngine;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    public PlayerInputHandler Input { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public PlayerCombat Combat { get; private set; }
    public PlayerDefense Defense { get; private set; }
    public PlayerStats Stats { get; private set; }
    public PlayerProgression Progression { get; private set; }
    public StatusEffectController StatusEffects { get; private set; }
    public AugmentManager Augments { get; private set; }
    public BuildTagTracker BuildTags { get; private set; }

    private void Awake()
    {
        Input = GetComponent<PlayerInputHandler>();
        Movement = GetComponent<PlayerMovement>();
        Combat = GetComponent<PlayerCombat>();
        Defense = GetComponent<PlayerDefense>();
        Stats = GetComponent<PlayerStats>();
        Progression = GetComponent<PlayerProgression>();
        StatusEffects = GetComponent<StatusEffectController>();
        Augments = GetComponent<AugmentManager>();
        BuildTags = GetComponent<BuildTagTracker>();
    }
}
