using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Quest Catalog")]
    [SerializeField] private List<QuestData> availableQuests = new List<QuestData>();

    [Header("Reward Targets")]
    [SerializeField] private Inventory rewardInventory;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private TalentManager talentManager;

    private readonly List<QuestData> activeQuests = new List<QuestData>();
    private readonly List<QuestData> readyToCompleteQuests = new List<QuestData>();
    private readonly List<QuestData> completedQuests = new List<QuestData>();
    private readonly Dictionary<QuestData, int[]> goalProgress = new Dictionary<QuestData, int[]>();

    public IReadOnlyList<QuestData> AvailableQuests => availableQuests;
    public IReadOnlyList<QuestData> ActiveQuests => activeQuests;
    public IReadOnlyList<QuestData> ReadyToCompleteQuests => readyToCompleteQuests;
    public IReadOnlyList<QuestData> CompletedQuests => completedQuests;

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
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Initialize(Inventory inventory, LevelSystem levels, TalentManager talents)
    {
        if (inventory != null)
        {
            rewardInventory = inventory;
        }

        if (levels != null)
        {
            levelSystem = levels;
        }

        if (talents != null)
        {
            talentManager = talents;
        }
    }

    public bool StartQuest(QuestData quest)
    {
        if (quest == null)
        {
            Debug.LogWarning("QuestManager.StartQuest called with null quest.", this);
            return false;
        }

        if (activeQuests.Contains(quest) || completedQuests.Contains(quest))
        {
            return false;
        }

        if (quest.goals == null || quest.goals.Length == 0)
        {
            Debug.LogWarning("Quest has no goals: " + quest.DisplayName, this);
            return false;
        }

        activeQuests.Add(quest);
        goalProgress[quest] = new int[quest.goals.Length];
        GameEvents.RaiseQuestStarted(quest);
        return true;
    }

    public bool IsQuestActive(QuestData quest)
    {
        return quest != null && activeQuests.Contains(quest);
    }

    public bool IsQuestCompleted(QuestData quest)
    {
        return quest != null && completedQuests.Contains(quest);
    }

    public bool IsQuestReadyToComplete(QuestData quest)
    {
        return quest != null && readyToCompleteQuests.Contains(quest);
    }

    public bool CanCompleteQuest(QuestData quest)
    {
        if (quest == null || !activeQuests.Contains(quest))
        {
            return false;
        }

        if (!AreGoalsComplete(quest))
        {
            return false;
        }

        return HasRequiredTurnInItems(quest);
    }

    public int GetGoalProgress(QuestData quest, int goalIndex)
    {
        if (quest == null || goalIndex < 0)
        {
            return 0;
        }

        if (!goalProgress.TryGetValue(quest, out int[] progress) || goalIndex >= progress.Length)
        {
            return 0;
        }

        return progress[goalIndex];
    }

    public string GetGoalProgressText(QuestData quest, int goalIndex)
    {
        if (quest == null || quest.goals == null || goalIndex < 0 || goalIndex >= quest.goals.Length)
        {
            return string.Empty;
        }

        QuestGoal goal = quest.goals[goalIndex];
        if (goal == null)
        {
            return string.Empty;
        }

        int current = GetGoalProgress(quest, goalIndex);
        int required = Mathf.Max(1, goal.requiredAmount);
        return goal.GetDisplayName() + ": " + current + "/" + required;
    }

    public void OnItemCollected(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesItem(item), amount);
    }

    public void OnEnemyKilled(string enemyType)
    {
        if (string.IsNullOrWhiteSpace(enemyType))
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesEnemy(enemyType), 1);
    }

    public void OnTalkToNPC(string npcId)
    {
        if (string.IsNullOrWhiteSpace(npcId))
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesNpc(npcId), 1);
    }

    [ContextMenu("Start All Available Quests")]
    private void StartAllAvailableQuests()
    {
        for (int i = 0; i < availableQuests.Count; i++)
        {
            StartQuest(availableQuests[i]);
        }
    }

    private void UpdateProgress(Func<QuestGoal, bool> condition, int increment)
    {
        for (int questIndex = activeQuests.Count - 1; questIndex >= 0; questIndex--)
        {
            QuestData quest = activeQuests[questIndex];
            if (quest == null || quest.goals == null)
            {
                continue;
            }

            if (!goalProgress.TryGetValue(quest, out int[] progress))
            {
                continue;
            }

            bool updated = false;

            for (int goalIndex = 0; goalIndex < quest.goals.Length; goalIndex++)
            {
                QuestGoal goal = quest.goals[goalIndex];
                if (goal == null || !condition(goal))
                {
                    continue;
                }

                int requiredAmount = Mathf.Max(1, goal.requiredAmount);
                int newValue = Mathf.Min(progress[goalIndex] + increment, requiredAmount);

                if (newValue == progress[goalIndex])
                {
                    continue;
                }

                progress[goalIndex] = newValue;
                updated = true;
                GameEvents.RaiseQuestGoalProgressChanged(quest, goalIndex, newValue);
            }

            if (updated)
            {
                TryResolveCompletedGoals(quest);
            }
        }
    }

    private void TryResolveCompletedGoals(QuestData quest)
    {
        if (!AreGoalsComplete(quest))
        {
            return;
        }

        if (quest.completionMode == QuestCompletionMode.AutoComplete)
        {
            CompleteQuest(quest);
            return;
        }

        if (!readyToCompleteQuests.Contains(quest))
        {
            readyToCompleteQuests.Add(quest);
            GameEvents.RaiseQuestLogChanged();
        }
    }

    public bool CompleteQuest(QuestData quest)
    {
        if (!CanCompleteQuest(quest))
        {
            return false;
        }

        ConsumeTurnInItems(quest);
        CompleteQuestInternal(quest);
        return true;
    }

    private bool AreGoalsComplete(QuestData quest)
    {
        if (quest == null || quest.goals == null || !goalProgress.TryGetValue(quest, out int[] progress))
        {
            return false;
        }

        for (int i = 0; i < quest.goals.Length; i++)
        {
            QuestGoal goal = quest.goals[i];
            if (goal == null || progress[i] < Mathf.Max(1, goal.requiredAmount))
            {
                return false;
            }
        }

        return true;
    }

    private void CompleteQuestInternal(QuestData quest)
    {
        activeQuests.Remove(quest);
        readyToCompleteQuests.Remove(quest);
        goalProgress.Remove(quest);

        if (!completedQuests.Contains(quest))
        {
            completedQuests.Add(quest);
        }

        GrantRewards(quest);
        GameEvents.RaiseQuestCompleted(quest);
    }

    private bool HasRequiredTurnInItems(QuestData quest)
    {
        if (quest == null || !quest.consumeCollectItemsOnComplete || rewardInventory == null || quest.goals == null)
        {
            return true;
        }

        for (int i = 0; i < quest.goals.Length; i++)
        {
            QuestGoal goal = quest.goals[i];
            if (goal == null || goal.type != QuestGoal.GoalType.CollectItem || goal.requiredItem == null)
            {
                continue;
            }

            if (!rewardInventory.HasItem(goal.requiredItem, goal.requiredAmount))
            {
                return false;
            }
        }

        return true;
    }

    private void ConsumeTurnInItems(QuestData quest)
    {
        if (quest == null || !quest.consumeCollectItemsOnComplete || rewardInventory == null || quest.goals == null)
        {
            return;
        }

        for (int i = 0; i < quest.goals.Length; i++)
        {
            QuestGoal goal = quest.goals[i];
            if (goal == null || goal.type != QuestGoal.GoalType.CollectItem || goal.requiredItem == null)
            {
                continue;
            }

            rewardInventory.RemoveItem(goal.requiredItem, goal.requiredAmount);
        }
    }

    private void GrantRewards(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        if (quest.rewardItems != null && rewardInventory != null)
        {
            int rewardCount = Mathf.Min(quest.rewardItems.Length, quest.rewardAmounts.Length);
            for (int i = 0; i < rewardCount; i++)
            {
                ItemData item = quest.rewardItems[i];
                int amount = Mathf.Max(1, quest.rewardAmounts[i]);
                rewardInventory.AddItem(item, amount, false);
            }
        }

        if (quest.rewardExperience > 0 && levelSystem != null)
        {
            levelSystem.AddExperience(quest.rewardExperience);
        }

        if (quest.rewardTalentPoints > 0 && talentManager != null)
        {
            talentManager.AddTalentPoints(quest.rewardTalentPoints);
        }
    }
}
