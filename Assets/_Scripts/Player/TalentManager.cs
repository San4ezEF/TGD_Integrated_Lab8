using System;
using System.Collections.Generic;
using UnityEngine;

public class TalentManager : MonoBehaviour
{
    public static TalentManager Instance { get; private set; }

    [Header("Talent Database")]
    public List<TalentData> allTalents = new List<TalentData>();

    [Header("Runtime State")]
    [Min(0)] public int availablePoints = 3;

    [Header("References")]
    [SerializeField] private PlayerStats playerStats;

    private readonly HashSet<TalentData> learnedTalents = new HashSet<TalentData>();

    public event Action<TalentData> TalentLearned;
    public event Action<int> TalentPointsChanged;

    public IReadOnlyCollection<TalentData> LearnedTalents => learnedTalents;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Initialize(playerStats != null ? playerStats : GetComponent<PlayerStats>());
    }

    public void Initialize(PlayerStats stats)
    {
        if (stats != null)
        {
            playerStats = stats;
        }
    }

    public bool CanLearn(TalentData talent)
    {
        if (talent == null || learnedTalents.Contains(talent) || availablePoints < talent.talentPointCost)
        {
            return false;
        }

        if (talent.prerequisites == null)
        {
            return true;
        }

        for (int i = 0; i < talent.prerequisites.Length; i++)
        {
            TalentData prerequisite = talent.prerequisites[i];
            if (prerequisite != null && !learnedTalents.Contains(prerequisite))
            {
                return false;
            }
        }

        return true;
    }

    public bool LearnTalent(TalentData talent)
    {
        if (!CanLearn(talent))
        {
            return false;
        }

        learnedTalents.Add(talent);
        availablePoints -= talent.talentPointCost;
        ApplyTalent(talent);

        TalentLearned?.Invoke(talent);
        TalentPointsChanged?.Invoke(availablePoints);
        return true;
    }

    public bool IsLearned(TalentData talent)
    {
        return talent != null && learnedTalents.Contains(talent);
    }

    public void AddTalentPoints(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        availablePoints += amount;
        TalentPointsChanged?.Invoke(availablePoints);
    }

    private void ApplyTalent(TalentData talent)
    {
        if (playerStats == null)
        {
            Debug.LogWarning("TalentManager has no PlayerStats reference.", this);
            return;
        }

        if (talent.modifiers == null)
        {
            return;
        }

        for (int i = 0; i < talent.modifiers.Length; i++)
        {
            playerStats.AddModifier(talent.modifiers[i]);
        }
    }
}
