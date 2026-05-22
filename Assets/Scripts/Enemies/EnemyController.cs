using UnityEngine;

[DisallowMultipleComponent]
public class EnemyController : MonoBehaviour
{
    public EnemyAI AI { get; private set; }
    public EnemyCombat Combat { get; private set; }
    public EnemyStats Stats { get; private set; }
    public StatusEffectController StatusEffects { get; private set; }

    private void Awake()
    {
        AI = GetComponent<EnemyAI>();
        Combat = GetComponent<EnemyCombat>();
        Stats = GetComponent<EnemyStats>();
        StatusEffects = GetComponent<StatusEffectController>();
    }
}
