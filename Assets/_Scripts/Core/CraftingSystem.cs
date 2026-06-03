using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    [SerializeField] private Inventory playerInventory;
    public List<RecipeData> availableRecipes = new List<RecipeData>();

    public Inventory PlayerInventory => playerInventory;

    public void Initialize(Inventory inventory)
    {
        if (inventory != null)
        {
            playerInventory = inventory;
        }
    }

    public bool CanCraft(RecipeData recipe)
    {
        Dictionary<ItemData, int> requirements = BuildRequirements(recipe);

        if (playerInventory == null || requirements == null)
        {
            return false;
        }

        foreach (KeyValuePair<ItemData, int> requirement in requirements)
        {
            if (!playerInventory.HasItem(requirement.Key, requirement.Value))
            {
                return false;
            }
        }

        return true;
    }

    public bool Craft(RecipeData recipe)
    {
        Dictionary<ItemData, int> requirements = BuildRequirements(recipe);

        if (playerInventory == null || requirements == null)
        {
            return false;
        }

        foreach (KeyValuePair<ItemData, int> requirement in requirements)
        {
            if (!playerInventory.HasItem(requirement.Key, requirement.Value))
            {
                return false;
            }
        }

        foreach (KeyValuePair<ItemData, int> requirement in requirements)
        {
            playerInventory.RemoveItem(requirement.Key, requirement.Value);
        }

        return playerInventory.AddItem(recipe.result, recipe.resultAmount);
    }

    private static Dictionary<ItemData, int> BuildRequirements(RecipeData recipe)
    {
        if (recipe == null || !recipe.IsValid)
        {
            return null;
        }

        Dictionary<ItemData, int> requirements = new Dictionary<ItemData, int>();

        for (int i = 0; i < recipe.ingredients.Length; i++)
        {
            Ingredient ingredient = recipe.ingredients[i];
            if (ingredient == null || !ingredient.IsValid)
            {
                return null;
            }

            if (requirements.ContainsKey(ingredient.item))
            {
                requirements[ingredient.item] += ingredient.amount;
            }
            else
            {
                requirements.Add(ingredient.item, ingredient.amount);
            }
        }

        return requirements;
    }
}
