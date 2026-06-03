using System;
using UnityEngine;

[Serializable]
public class Ingredient
{
    public ItemData item;
    [Min(1)] public int amount = 1;

    public bool IsValid => item != null && amount > 0;
}

[CreateAssetMenu(fileName = "NewRecipe", menuName = "TGD/Crafting/Recipe Data")]
public class RecipeData : ScriptableObject
{
    public string recipeName = "Recipe";
    public Ingredient[] ingredients = new Ingredient[0];
    public ItemData result;
    [Min(1)] public int resultAmount = 1;

    public string DisplayName => string.IsNullOrWhiteSpace(recipeName) ? name : recipeName;

    public bool IsValid
    {
        get
        {
            if (result == null || resultAmount <= 0 || ingredients == null || ingredients.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < ingredients.Length; i++)
            {
                if (ingredients[i] == null || !ingredients[i].IsValid)
                {
                    return false;
                }
            }

            return true;
        }
    }

    private void OnValidate()
    {
        resultAmount = Mathf.Max(1, resultAmount);

        if (ingredients == null)
        {
            return;
        }

        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i] != null)
            {
                ingredients[i].amount = Mathf.Max(1, ingredients[i].amount);
            }
        }
    }
}
