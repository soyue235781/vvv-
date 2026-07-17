using System;
using System.Collections;
using UnityEngine;

public class PlayerDefense : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private PlayerStats stats;

    [Header("Parry")]
    [SerializeField] private float baseParryWindow = 0.18f;
    [SerializeField] private float parryRecovery = 0.28f;

    private bool isParryActive;
    private bool isRecovering;
    private Coroutine parryRoutine;

    public event Action OnParryStarted;
    public event Action<DamageInfo> OnParrySuccess;
    public event Action OnParryEnded;
    public bool IsParryActive => isParryActive;

    private void Awake()
    {
        input ??= GetComponent<PlayerInputHandler>();
        stats ??= GetComponent<PlayerStats>();
    }

    private void Update()
    {
        if (input == null || stats == null || stats.IsDead)
        {
            return;
        }

        if (input.ParryPressed)
        {
            TryStartParry();
        }
    }

    public void TryStartParry()
    {
        if (isRecovering)
        {
            return;
        }

        if (parryRoutine != null)
        {
            StopCoroutine(parryRoutine);
        }

        parryRoutine = StartCoroutine(ParryRoutine());
    }

    public bool TryParry(DamageInfo incomingDamage)
    {
        if (!isParryActive)
        {
            return false;
        }

        isParryActive = false;
        OnParrySuccess?.Invoke(incomingDamage);
        return true;
    }

    private IEnumerator ParryRoutine()
    {
        isRecovering = true;
        isParryActive = true;
        OnParryStarted?.Invoke();

        float window = baseParryWindow * (stats != null ? stats.ParryWindowMultiplier : 1f);
        yield return new WaitForSeconds(window);

        isParryActive = false;
        OnParryEnded?.Invoke();
        yield return new WaitForSeconds(parryRecovery);

        isRecovering = false;
        parryRoutine = null;
    }

    public void StartCounterPlaceholder()
    {
        // Counter stance will hook in here after the CombatTest MVP validates parry feel.
    }
}
