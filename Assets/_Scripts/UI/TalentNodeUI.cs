using System;
using UnityEngine;
using UnityEngine.UI;

public class TalentNodeUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text costText;
    [SerializeField] private Color learnedColor = Color.green;
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color lockedColor = Color.gray;

    private TalentData talent;
    private Action<TalentData> onClick;

    public void Initialize(TalentData talentData, Action<TalentData> clickCallback)
    {
        talent = talentData;
        onClick = clickCallback;

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke(talent));
        }

        if (iconImage != null)
        {
            iconImage.sprite = talent != null ? talent.icon : null;
            iconImage.enabled = iconImage.sprite != null;
        }

        if (titleText != null)
        {
            titleText.text = talent != null ? talent.DisplayName : string.Empty;
        }

        if (descriptionText != null)
        {
            descriptionText.text = talent != null ? talent.description : string.Empty;
        }

        if (costText != null)
        {
            costText.text = talent != null ? talent.talentPointCost.ToString() : string.Empty;
        }
    }

    public void SetState(bool learned, bool canLearn)
    {
        if (button != null)
        {
            button.interactable = !learned && canLearn;
        }

        Graphic graphic = button != null ? button.targetGraphic : GetComponent<Graphic>();
        if (graphic != null)
        {
            graphic.color = learned ? learnedColor : canLearn ? availableColor : lockedColor;
        }
    }
}
