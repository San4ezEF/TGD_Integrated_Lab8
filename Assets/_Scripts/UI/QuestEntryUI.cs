using UnityEngine;
using UnityEngine.UI;

public class QuestEntryUI : MonoBehaviour
{
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Transform goalsContainer;
    [SerializeField] private Text goalLinePrefab;

    public void SetQuest(QuestData quest, QuestManager manager)
    {
        if (quest == null)
        {
            return;
        }

        if (titleText != null)
        {
            titleText.text = quest.DisplayName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = quest.description;
        }

        RefreshGoals(quest, manager);
    }

    private void RefreshGoals(QuestData quest, QuestManager manager)
    {
        if (goalsContainer == null || goalLinePrefab == null || manager == null || quest.goals == null)
        {
            return;
        }

        for (int i = goalsContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(goalsContainer.GetChild(i).gameObject);
        }

        for (int i = 0; i < quest.goals.Length; i++)
        {
            Text line = Instantiate(goalLinePrefab, goalsContainer);
            line.text = manager.GetGoalProgressText(quest, i);
        }
    }
}
