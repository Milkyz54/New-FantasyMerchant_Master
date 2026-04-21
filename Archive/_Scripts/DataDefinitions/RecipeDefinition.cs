using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipeDefinition", menuName = "Fantasy Merchant/Data/Recipe")]
public class RecipeDefinition : ScriptableObject
{
    [Serializable]
    public struct IngredientAmount
    {
        public string itemId;
        public int amount;
    }

    [SerializeField] private string recipeId;
    [SerializeField] private string recipeName;
    [SerializeField] private string outputItemId;
    [SerializeField] private int outputAmount = 1;
    [SerializeField] private IngredientAmount[] ingredients = Array.Empty<IngredientAmount>();
    [SerializeField] private int craftCost;
    [SerializeField] private string notes;
    [SerializeField] private string sourceFilePath;

    public string RecipeId => recipeId;
    public string RecipeName => recipeName;
    public string OutputItemId => outputItemId;
    public int OutputAmount => outputAmount;
    public IngredientAmount[] Ingredients => ingredients;
    public int CraftCost => craftCost;
    public string Notes => notes;
    public string SourceFilePath => sourceFilePath;

    public void ApplyImportedRecipe(
        string id,
        string name,
        string outputId,
        int outputAmountValue,
        IngredientAmount[] ingredientValues,
        int craftCostValue,
        string notesValue,
        string sourcePath)
    {
        recipeId = id;
        recipeName = name;
        outputItemId = outputId;
        outputAmount = Mathf.Max(1, outputAmountValue);
        ingredients = ingredientValues ?? Array.Empty<IngredientAmount>();
        craftCost = Mathf.Max(0, craftCostValue);
        notes = notesValue;
        sourceFilePath = sourcePath;
    }

    private void OnValidate()
    {
        outputAmount = Mathf.Max(1, outputAmount);
        craftCost = Mathf.Max(0, craftCost);
    }
}
