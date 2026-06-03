using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueNode", menuName = "TGD/Dialogue/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea(2, 6)]
    [SerializeField] private string npcLine;
    [SerializeField] private List<DialogueResponse> responses = new List<DialogueResponse>();

    public string NpcLine => npcLine;

    public IReadOnlyList<DialogueResponse> Responses
    {
        get
        {
            if (responses == null)
            {
                responses = new List<DialogueResponse>();
            }

            return responses;
        }
    }
}

[Serializable]
public class DialogueResponse
{
    [TextArea(1, 3)]
    [SerializeField] private string responseText = "Continue";
    [SerializeField] private DialogueNode nextNode;

    [Header("Response Item Condition")]
    [Tooltip("Controls whether this response button is available based on the player's inventory.")]
    [SerializeField] private ItemCondition itemCondition;
    [SerializeField] private ItemData requiredItem;
    [Min(1)]
    [SerializeField] private int requiredItemAmount = 1;

    [Header("Actions On Select")]
    [SerializeField] private QuestData questToStart;
    [SerializeField] private QuestData questToComplete;
    [SerializeField] private bool consumeRequiredItemOnSelect;
    [SerializeField] private bool closeDialogueOnSelect;

    public string ResponseText => responseText;
    public DialogueNode NextNode => nextNode;
    public QuestData QuestToStart => questToStart;
    public QuestData QuestToComplete => questToComplete;
    public bool CloseDialogueOnSelect => closeDialogueOnSelect;

    public bool IsAvailable(Inventory inventory)
    {
        if (itemCondition == ItemCondition.None || requiredItem == null)
        {
            return true;
        }

        bool hasItem = inventory != null && inventory.HasItem(requiredItem, requiredItemAmount);
        return itemCondition == ItemCondition.HasItem ? hasItem : !hasItem;
    }

    public void ApplyActions(Inventory inventory)
    {
        if (consumeRequiredItemOnSelect && requiredItem != null)
        {
            inventory?.RemoveItem(requiredItem, requiredItemAmount);
        }

        if (questToStart != null)
        {
            QuestManager.Instance?.StartQuest(questToStart);
        }

        if (questToComplete != null)
        {
            QuestManager.Instance?.CompleteQuest(questToComplete);
        }
    }
}

public enum ItemCondition
{
    None = 0,
    HasItem = 1,
    MissingItem = 2
}
