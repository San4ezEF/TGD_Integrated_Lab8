using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    [SerializeField] private CraftingSystem craftingSystem;
    [SerializeField] private GameObject recipeButtonPrefab;
    [SerializeField] private Transform buttonContainer;

    private readonly List<RecipeButtonBinding> recipeButtons = new List<RecipeButtonBinding>();
    private Inventory subscribedInventory;

    private void OnEnable()
    {
        ResolveCraftingSystem();
        BuildRecipeButtons();
        SubscribeToInventory();
        RefreshButtons();
    }

    private void OnDisable()
    {
        UnsubscribeFromInventory();
    }

    public void BuildRecipeButtons()
    {
        recipeButtons.Clear();
        Transform parent = buttonContainer != null ? buttonContainer : transform;

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }

        if (craftingSystem == null || recipeButtonPrefab == null)
        {
            return;
        }

        for (int i = 0; i < craftingSystem.availableRecipes.Count; i++)
        {
            RecipeData recipe = craftingSystem.availableRecipes[i];
            if (recipe == null)
            {
                continue;
            }

            RecipeData capturedRecipe = recipe;
            GameObject buttonObject = Instantiate(recipeButtonPrefab, parent);
            CraftingRecipeButtonUI recipeButtonUI = buttonObject.GetComponent<CraftingRecipeButtonUI>();
            Text label = buttonObject.GetComponentInChildren<Text>(true);
            Button button = recipeButtonUI != null ? recipeButtonUI.CraftButton : buttonObject.GetComponent<Button>();

            if (recipeButtonUI != null)
            {
                recipeButtonUI.Initialize(capturedRecipe, Craft);
            }
            else if (label != null)
            {
                label.text = capturedRecipe.DisplayName;
            }

            if (button == null)
            {
                Debug.LogWarning("Recipe button prefab must have a Button component.", buttonObject);
                continue;
            }

            if (recipeButtonUI == null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => Craft(capturedRecipe));
            }

            recipeButtons.Add(new RecipeButtonBinding(capturedRecipe, button, recipeButtonUI));
        }
    }

    public void RefreshButtons()
    {
        for (int i = 0; i < recipeButtons.Count; i++)
        {
            RecipeButtonBinding binding = recipeButtons[i];
            bool canCraft = craftingSystem != null && craftingSystem.CanCraft(binding.Recipe);

            if (binding.View != null)
            {
                binding.View.SetCanCraft(canCraft);
            }
            else if (binding.Button != null)
            {
                binding.Button.interactable = canCraft;
            }
        }
    }

    private void Craft(RecipeData recipe)
    {
        if (craftingSystem != null && craftingSystem.Craft(recipe))
        {
            RefreshButtons();
        }
    }

    private void ResolveCraftingSystem()
    {
        if (craftingSystem == null && GameManager.Instance != null)
        {
            craftingSystem = GameManager.Instance.CraftingSystem;
        }
    }

    private void SubscribeToInventory()
    {
        Inventory inventory = craftingSystem != null ? craftingSystem.PlayerInventory : null;

        if (subscribedInventory == inventory)
        {
            return;
        }

        UnsubscribeFromInventory();

        if (inventory == null)
        {
            return;
        }

        subscribedInventory = inventory;
        subscribedInventory.OnInventoryChanged += RefreshButtons;
    }

    private void UnsubscribeFromInventory()
    {
        if (subscribedInventory != null)
        {
            subscribedInventory.OnInventoryChanged -= RefreshButtons;
            subscribedInventory = null;
        }
    }

    private readonly struct RecipeButtonBinding
    {
        public RecipeButtonBinding(RecipeData recipe, Button button, CraftingRecipeButtonUI view)
        {
            Recipe = recipe;
            Button = button;
            View = view;
        }

        public RecipeData Recipe { get; }
        public Button Button { get; }
        public CraftingRecipeButtonUI View { get; }
    }
}
