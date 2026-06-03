using UnityEngine;

public class QuestLogUI : MonoBehaviour
{
    [SerializeField] private Transform questListContainer;
    [SerializeField] private QuestEntryUI questEntryPrefab;

    private void OnEnable()
    {
        GameEvents.QuestLogChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        GameEvents.QuestLogChanged -= RefreshUI;
    }

    public void RefreshUI()
    {
        if (questListContainer == null || questEntryPrefab == null)
        {
            return;
        }

        for (int i = questListContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(questListContainer.GetChild(i).gameObject);
        }

        QuestManager manager = QuestManager.Instance;
        if (manager == null)
        {
            return;
        }

        for (int i = 0; i < manager.ActiveQuests.Count; i++)
        {
            QuestEntryUI entry = Instantiate(questEntryPrefab, questListContainer);
            entry.SetQuest(manager.ActiveQuests[i], manager);
        }
    }
}
