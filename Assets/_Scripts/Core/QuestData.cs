using System;
using UnityEngine;

public enum QuestCompletionMode
{
    AutoComplete,
    ReturnToNpc
}

[CreateAssetMenu(fileName = "NewQuest", menuName = "TGD/Quests/Quest Data")]
public class QuestData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Stable id for saves and dialogue links. If empty, asset name is used.")]
    public string questId;
    public string questName = "New Quest";
    [TextArea(2, 6)] public string description;

    [Header("Goals")]
    public QuestGoal[] goals = new QuestGoal[0];

    [Header("Completion")]
    public QuestCompletionMode completionMode = QuestCompletionMode.AutoComplete;
    [Tooltip("For return-to-NPC collection/crafting quests: remove collected goal items from player inventory when quest is completed.")]
    public bool consumeCollectItemsOnComplete;

    [Header("Rewards")]
    public ItemData[] rewardItems = new ItemData[0];
    public int[] rewardAmounts = new int[0];
    [Min(0)] public int rewardExperience;
    [Min(0)] public int rewardTalentPoints;

    public string QuestId => string.IsNullOrWhiteSpace(questId) ? name : questId;
    public string DisplayName => string.IsNullOrWhiteSpace(questName) ? name : questName;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(questName))
        {
            questName = name;
        }

        if (goals != null)
        {
            for (int i = 0; i < goals.Length; i++)
            {
                if (goals[i] != null)
                {
                    goals[i].requiredAmount = Mathf.Max(1, goals[i].requiredAmount);
                }
            }
        }

        if (rewardItems == null)
        {
            rewardItems = new ItemData[0];
        }

        if (rewardAmounts == null || rewardAmounts.Length != rewardItems.Length)
        {
            Array.Resize(ref rewardAmounts, rewardItems.Length);
        }

        for (int i = 0; i < rewardAmounts.Length; i++)
        {
            rewardAmounts[i] = Mathf.Max(1, rewardAmounts[i]);
        }
    }
}
