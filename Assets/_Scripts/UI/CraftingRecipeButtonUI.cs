using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class CraftingRecipeButtonUI : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private Button craftButton;

    [Header("Result")]
    [SerializeField] private Image resultIconImage;
    [SerializeField] private Text resultNameText;
    [SerializeField] private Text resultAmountText;

    [Header("Requirements")]
    [SerializeField] private Text requirementsText;
    [SerializeField] private string requirementsHeader = "Requires:";
    [SerializeField] private string missingRecipeText = "Invalid recipe";

    private RecipeData recipe;
    private Action<RecipeData> onCraftRequested;

    public Button CraftButton
    {
        get
        {
            if (craftButton == null)
            {
                craftButton = GetComponent<Button>();
            }

            return craftButton;
        }
    }

    public void Initialize(RecipeData recipeData, Action<RecipeData> craftCallback)
    {
        recipe = recipeData;
        onCraftRequested = craftCallback;

        if (CraftButton != null)
        {
            CraftButton.onClick.RemoveAllListeners();
            CraftButton.onClick.AddListener(HandleClick);
        }

        RefreshStaticData();
    }

    public void SetCanCraft(bool canCraft)
    {
        if (CraftButton != null)
        {
            CraftButton.interactable = canCraft;
        }
    }

    private void RefreshStaticData()
    {
        if (recipe == null)
        {
            SetInvalidRecipeView();
            return;
        }

        ItemData result = recipe.result;

        if (resultNameText != null)
        {
            resultNameText.text = result != null ? result.DisplayName : recipe.DisplayName;
        }

        if (resultAmountText != null)
        {
            resultAmountText.text = recipe.resultAmount > 1 ? "x" + recipe.resultAmount : string.Empty;
        }

        if (resultIconImage != null)
        {
            resultIconImage.sprite = result != null ? result.icon : null;
            resultIconImage.enabled = resultIconImage.sprite != null;
        }

        if (requirementsText != null)
        {
            requirementsText.text = BuildRequirementsText(recipe);
        }
    }

    private void SetInvalidRecipeView()
    {
        if (resultNameText != null)
        {
            resultNameText.text = missingRecipeText;
        }

        if (resultAmountText != null)
        {
            resultAmountText.text = string.Empty;
        }

        if (resultIconImage != null)
        {
            resultIconImage.sprite = null;
            resultIconImage.enabled = false;
        }

        if (requirementsText != null)
        {
            requirementsText.text = string.Empty;
        }

        SetCanCraft(false);
    }

    private string BuildRequirementsText(RecipeData recipeData)
    {
        if (recipeData == null || recipeData.ingredients == null || recipeData.ingredients.Length == 0)
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder();

        //if (!string.IsNullOrWhiteSpace(requirementsHeader))
        //{
        //    builder.AppendLine(requirementsHeader);
        //}

        for (int i = 0; i < recipeData.ingredients.Length; i++)
        {
            Ingredient ingredient = recipeData.ingredients[i];
            if (ingredient == null || ingredient.item == null)
            {
                continue;
            }

            builder.Append(ingredient.item.DisplayName);
            builder.Append(" x");
            builder.Append(Mathf.Max(1, ingredient.amount));

            if (i < recipeData.ingredients.Length - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    private void HandleClick()
    {
        if (recipe != null)
        {
            onCraftRequested?.Invoke(recipe);
        }
    }
}
