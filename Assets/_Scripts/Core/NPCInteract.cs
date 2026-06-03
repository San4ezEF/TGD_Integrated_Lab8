using UnityEngine;

[System.Serializable]
public class NPCQuestDialogueStage
{
    public QuestData quest;
    public DialogueNode introNode;
    public DialogueNode activeNode;
    public DialogueNode readyToCompleteNode;
}

[RequireComponent(typeof(Collider))]
public class NPCInteract : MonoBehaviour, IInteractable
{
    [Header("Identity")]
    public string npcId = "NPC";
    [SerializeField] private string interactionPrompt = "Talk";

    [Header("Dialogue")]
    [Tooltip("ScriptableObject dialogue node that starts this NPC conversation.")]
    public DialogueNode startDialogueNode;
    public NPCQuestDialogueStage[] questStages = new NPCQuestDialogueStage[0];
    public DialogueNode allQuestsCompletedNode;

    [Header("Quest")]
    public QuestData questToStart;
    public bool startQuestOnInteract = true;
    public bool reportTalkEventOnInteract = true;

    public string InteractionPrompt => interactionPrompt;
    public string NpcId => string.IsNullOrWhiteSpace(npcId) ? gameObject.name : npcId;

    private void Reset()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    public void Interact(GameObject interactor)
    {
        if (reportTalkEventOnInteract)
        {
            GameEvents.RaiseNpcTalkedTo(NpcId);
        }

        DialogueNode selectedNode = SelectDialogueNode();
        if (selectedNode != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(selectedNode);
        }

        if (startQuestOnInteract && questToStart != null)
        {
            QuestManager.Instance?.StartQuest(questToStart);
        }
    }

    private DialogueNode SelectDialogueNode()
    {
        QuestManager questManager = QuestManager.Instance;

        if (questManager != null && questStages != null && questStages.Length > 0)
        {
            for (int i = 0; i < questStages.Length; i++)
            {
                NPCQuestDialogueStage stage = questStages[i];
                if (stage == null || stage.quest == null)
                {
                    continue;
                }

                if (questManager.IsQuestCompleted(stage.quest))
                {
                    continue;
                }

                if (questManager.IsQuestActive(stage.quest))
                {
                    if (questManager.CanCompleteQuest(stage.quest) && stage.readyToCompleteNode != null)
                    {
                        return stage.readyToCompleteNode;
                    }

                    if (stage.activeNode != null)
                    {
                        return stage.activeNode;
                    }
                }

                return stage.introNode != null ? stage.introNode : startDialogueNode;
            }

            if (allQuestsCompletedNode != null)
            {
                return allQuestsCompletedNode;
            }
        }

        return startDialogueNode;
    }
}
