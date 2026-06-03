using System;
using UnityEngine;

public class LevelSystem : MonoBehaviour
{
    [Header("Level")]
    [Min(1)] public int level = 1;
    [Min(0)] public int currentExperience;
    [Min(1)] public int experienceToNextLevel = 100;
    [Min(1f)] public float experienceGrowthMultiplier = 1.25f;

    [Header("Talent Points")]
    [Min(0)] public int talentPointsPerLevel = 1;
    [SerializeField] private TalentManager talentManager;

    [Header("Debug")]
    public bool enableDebugExperienceKey;
    public KeyCode debugExperienceKey = KeyCode.L;
    [Min(1)] public int debugExperienceAmount = 50;

    public event Action<int, int, int> ExperienceChanged;
    public event Action<int> LevelChanged;

    public void Initialize(TalentManager talents)
    {
        if (talents != null)
        {
            talentManager = talents;
        }

        PublishExperienceState();
    }

    private void Update()
    {
        if (enableDebugExperienceKey && Input.GetKeyDown(debugExperienceKey))
        {
            AddExperience(debugExperienceAmount);
        }
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentExperience += amount;

        while (currentExperience >= experienceToNextLevel)
        {
            currentExperience -= experienceToNextLevel;
            LevelUp();
        }

        PublishExperienceState();
    }

    private void LevelUp()
    {
        level++;
        experienceToNextLevel = Mathf.Max(1, Mathf.RoundToInt(experienceToNextLevel * experienceGrowthMultiplier));

        if (talentManager != null && talentPointsPerLevel > 0)
        {
            talentManager.AddTalentPoints(talentPointsPerLevel);
        }

        LevelChanged?.Invoke(level);
        GameEvents.RaiseLevelChanged(level);
    }

    private void PublishExperienceState()
    {
        ExperienceChanged?.Invoke(level, currentExperience, experienceToNextLevel);
        GameEvents.RaiseExperienceChanged(level, currentExperience, experienceToNextLevel);
    }

    private void OnValidate()
    {
        level = Mathf.Max(1, level);
        currentExperience = Mathf.Max(0, currentExperience);
        experienceToNextLevel = Mathf.Max(1, experienceToNextLevel);
        experienceGrowthMultiplier = Mathf.Max(1f, experienceGrowthMultiplier);
        talentPointsPerLevel = Mathf.Max(0, talentPointsPerLevel);
        debugExperienceAmount = Mathf.Max(1, debugExperienceAmount);
    }
}
