using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentTreeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform talentContainer;
    [SerializeField] private TalentNodeUI talentNodePrefab;
    [SerializeField] private TalentManager talentManager;
    [SerializeField] private Text availablePointsText;

    [Header("Layout")]
    [SerializeField] private bool useManualNodePositions;

    private readonly Dictionary<TalentData, TalentNodeUI> nodeMap = new Dictionary<TalentData, TalentNodeUI>();
    private bool subscribedToManager;

    private void OnEnable()
    {
        ResolveTalentManager();
        SubscribeToManager();
        BuildTree();
        RefreshUI();
    }

    private void OnDisable()
    {
        UnsubscribeFromManager();
    }

    public void BuildTree()
    {
        ResolveTalentManager();

        if (talentManager == null || talentContainer == null || talentNodePrefab == null)
        {
            return;
        }

        ClearGeneratedNodes();

        for (int i = 0; i < talentManager.allTalents.Count; i++)
        {
            TalentData talent = talentManager.allTalents[i];
            if (talent == null)
            {
                continue;
            }

            TalentNodeUI node = Instantiate(talentNodePrefab, talentContainer);
            node.Initialize(talent, TryLearn);
            nodeMap[talent] = node;

            if (useManualNodePositions && node.TryGetComponent(out RectTransform rectTransform))
            {
                rectTransform.anchoredPosition = talent.uiPosition;
            }
        }
    }

    public void RefreshUI()
    {
        if (talentManager == null)
        {
            return;
        }

        foreach (KeyValuePair<TalentData, TalentNodeUI> pair in nodeMap)
        {
            bool learned = talentManager.IsLearned(pair.Key);
            bool canLearn = talentManager.CanLearn(pair.Key);
            pair.Value.SetState(learned, canLearn);
        }

        if (availablePointsText != null)
        {
            availablePointsText.text = "Talent Points: " + talentManager.availablePoints;
        }
    }

    private void TryLearn(TalentData talent)
    {
        if (talentManager != null && talentManager.LearnTalent(talent))
        {
            RefreshUI();
        }
    }

    private void ResolveTalentManager()
    {
        if (talentManager == null && GameManager.Instance != null)
        {
            talentManager = GameManager.Instance.TalentManager;
        }
    }

    private void SubscribeToManager()
    {
        if (talentManager == null || subscribedToManager)
        {
            return;
        }

        talentManager.TalentLearned += HandleTalentLearned;
        talentManager.TalentPointsChanged += HandleTalentPointsChanged;
        subscribedToManager = true;
    }

    private void UnsubscribeFromManager()
    {
        if (talentManager == null || !subscribedToManager)
        {
            return;
        }

        talentManager.TalentLearned -= HandleTalentLearned;
        talentManager.TalentPointsChanged -= HandleTalentPointsChanged;
        subscribedToManager = false;
    }

    private void HandleTalentLearned(TalentData talent)
    {
        RefreshUI();
    }

    private void HandleTalentPointsChanged(int points)
    {
        RefreshUI();
    }

    private void ClearGeneratedNodes()
    {
        nodeMap.Clear();

        for (int i = talentContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(talentContainer.GetChild(i).gameObject);
        }
    }
}
