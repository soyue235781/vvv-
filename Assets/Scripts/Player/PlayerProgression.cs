using System;
using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExperience;
    [SerializeField] private int baseExperienceToLevel = 20;
    [SerializeField] private float experienceGrowth = 1f;

    public event Action<int, int, int> OnExperienceChanged;
    public event Action<int> OnLevelUp;

    public int CurrentLevel => currentLevel;
    public int CurrentExperience => currentExperience;
    public int ExperienceToNextLevel => Mathf.Max(
        1,
        Mathf.CeilToInt(baseExperienceToLevel * Mathf.Pow(experienceGrowth, currentLevel - 1)));

    private void Awake()
    {
        currentLevel = Mathf.Max(1, currentLevel);
        currentExperience = Mathf.Max(0, currentExperience);
        baseExperienceToLevel = Mathf.Max(1, baseExperienceToLevel);
        experienceGrowth = Mathf.Max(1f, experienceGrowth);
    }

    private void Start()
    {
        NotifyExperienceChanged();
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentExperience += amount;

        while (currentExperience >= ExperienceToNextLevel)
        {
            int required = ExperienceToNextLevel;
            currentExperience -= required;
            currentLevel++;
            OnLevelUp?.Invoke(currentLevel);
        }

        NotifyExperienceChanged();
    }

    private void NotifyExperienceChanged()
    {
        OnExperienceChanged?.Invoke(currentExperience, ExperienceToNextLevel, currentLevel);
    }
}
