using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<string> NpcTalkedTo;
    public static event Action<QuestData> QuestStarted;
    public static event Action<QuestData> QuestCompleted;
    public static event Action<QuestData, int, int> QuestGoalProgressChanged;
    public static event Action QuestLogChanged;
    public static event Action<int, int, int> ExperienceChanged;
    public static event Action<int> LevelChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticEvents()
    {
        NpcTalkedTo = null;
        QuestStarted = null;
        QuestCompleted = null;
        QuestGoalProgressChanged = null;
        QuestLogChanged = null;
        ExperienceChanged = null;
        LevelChanged = null;
    }

    public static void RaiseNpcTalkedTo(string npcId)
    {
        if (!string.IsNullOrWhiteSpace(npcId))
        {
            NpcTalkedTo?.Invoke(npcId);
        }
    }

    public static void RaiseQuestStarted(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        QuestStarted?.Invoke(quest);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestCompleted(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        QuestCompleted?.Invoke(quest);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestGoalProgressChanged(QuestData quest, int goalIndex, int currentAmount)
    {
        if (quest == null || goalIndex < 0)
        {
            return;
        }

        QuestGoalProgressChanged?.Invoke(quest, goalIndex, currentAmount);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestLogChanged()
    {
        QuestLogChanged?.Invoke();
    }

    public static void RaiseExperienceChanged(int level, int currentExperience, int experienceToNextLevel)
    {
        ExperienceChanged?.Invoke(level, Mathf.Max(0, currentExperience), Mathf.Max(1, experienceToNextLevel));
    }

    public static void RaiseLevelChanged(int level)
    {
        LevelChanged?.Invoke(Mathf.Max(1, level));
    }
}
