using System;
using UnityEngine;

[Serializable]
public class QuestGoal
{
    public enum GoalType
    {
        CollectItem,
        KillEnemy,
        TalkToNPC
    }

    public GoalType type = GoalType.CollectItem;
    [Min(1)] public int requiredAmount = 1;

    [Header("Collect Item")]
    public ItemData requiredItem;

    [Header("Kill Enemy")]
    [Tooltip("Must match Enemy.enemyType.")]
    public string enemyType;

    [Header("Talk To NPC")]
    [Tooltip("Must match NPCInteract.npcId.")]
    public string npcId;

    public bool MatchesItem(ItemData item)
    {
        return type == GoalType.CollectItem && requiredItem != null && requiredItem == item;
    }

    public bool MatchesEnemy(string killedEnemyType)
    {
        return type == GoalType.KillEnemy
            && !string.IsNullOrWhiteSpace(enemyType)
            && enemyType == killedEnemyType;
    }

    public bool MatchesNpc(string talkedNpcId)
    {
        return type == GoalType.TalkToNPC
            && !string.IsNullOrWhiteSpace(npcId)
            && npcId == talkedNpcId;
    }

    public string GetDisplayName()
    {
        switch (type)
        {
            case GoalType.CollectItem:
                return requiredItem != null ? requiredItem.DisplayName : "Unassigned item";
            case GoalType.KillEnemy:
                return string.IsNullOrWhiteSpace(enemyType) ? "Unassigned enemy" : enemyType;
            case GoalType.TalkToNPC:
                return string.IsNullOrWhiteSpace(npcId) ? "Unassigned NPC" : npcId;
            default:
                return "Unknown goal";
        }
    }
}
