using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CraftingRecipeData
{
    public string recipeID;
    public string outputItemID;
    public string outputNameTH;
    public int outputQty;
    public string tier;
    public string stationBuildingID;
    public int craftMinutes;
    public int buildingDurabilityCost;
    public int goldCost;
    public string input1ID;
    public int input1Qty;
    public string input2ID;
    public int input2Qty;
    public string input3ID;
    public int input3Qty;
    public string notes;
}

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance { get; private set; }

    public event System.Action<CraftingRecipeData, int> OnCraftCompleted;
    public event System.Action<CraftingRecipeData, int> OnCraftFailed;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool CanCraft(string recipeID, int times = 1)
    {
        var inventory = Inventory.Instance;
        if (times <= 0 || inventory == null) return false;

        var recipe = CSVLoader.Instance?.GetCraftingRecipe(recipeID);
        var station = FindStation(recipe);
        if (recipe == null || station == null || !station.IsOperational) return false;

        if (station.CurrentDurability < recipe.buildingDurabilityCost * times)
            return false;

        if (!inventory.HasGold(GetEffectiveGoldCost(recipe, times)))
            return false;

        foreach (var ingredient in GetIngredients(recipe, times))
        {
            if (!inventory.HasItemAcrossStorage(ingredient.itemID, ingredient.quantity))
                return false;
        }

        return CanStoreCraftOutput(inventory, recipe.outputItemID, recipe.outputQty * times);
    }

    public bool Craft(string recipeID, int times = 1)
    {
        var inventory = Inventory.Instance;
        if (times <= 0) return false;
        if (inventory == null) return false;

        var recipe = CSVLoader.Instance?.GetCraftingRecipe(recipeID);
        var station = FindStation(recipe);
        if (recipe == null || station == null || !station.IsOperational)
        {
            OnCraftFailed?.Invoke(recipe, times);
            return false;
        }

        if (!CanCraft(recipeID, times))
            return false;

        foreach (var ingredient in GetIngredients(recipe, times))
        {
            if (!inventory.ConsumeItemFromAnyStorage(ingredient.itemID, ingredient.quantity, $"craft:{recipe.recipeID}"))
                return false;
        }

        int goldCost = GetEffectiveGoldCost(recipe, times);
        if (goldCost > 0 &&
            !inventory.SpendGold(goldCost, TransactionType.Crafting, $"craft:{recipe.recipeID}"))
            return false;

        bool outputToWarehouse = ShouldStoreOutputInWarehouse(recipe.outputItemID);
        if (!inventory.AddItem(recipe.outputItemID, recipe.outputQty * times, outputToWarehouse, $"craft:{recipe.recipeID}"))
            return false;

        if (recipe.buildingDurabilityCost > 0)
            station.TakeDamage(recipe.buildingDurabilityCost * times, $"craft:{recipe.recipeID}");

        OnCraftCompleted?.Invoke(recipe, times);
        return true;
    }

    int GetEffectiveGoldCost(CraftingRecipeData recipe, int times)
    {
        if (recipe == null) return 0;
        int rawCost = Mathf.Max(0, recipe.goldCost * Mathf.Max(1, times));
        var tool = CSVLoader.Instance?.GetUtilityItem("UT003");
        bool hasCraftAssist = tool != null && Inventory.Instance != null && Inventory.Instance.HasItemAcrossStorage("UT003", 1);
        if (!hasCraftAssist) return rawCost;

        float modifier = 1f + Mathf.Min(0f, tool.goldCostModifierPct / 100f);
        return Mathf.Max(0, Mathf.RoundToInt(rawCost * modifier));
    }

    static bool CanStoreCraftOutput(Inventory inventory, string itemID, int qty)
    {
        if (inventory == null || string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        if (ShouldStoreOutputInWarehouse(itemID))
            return inventory.HasWarehouseItem(itemID) || !inventory.IsWarehouseFull;
        return inventory.CanAddHeroItem(itemID, qty);
    }

    static bool ShouldStoreOutputInWarehouse(string itemID)
        => !string.IsNullOrWhiteSpace(itemID) &&
           (itemID.StartsWith("EQ") || itemID.StartsWith("UT"));

    BuildingInstance FindStation(CraftingRecipeData recipe)
    {
        if (recipe == null || string.IsNullOrWhiteSpace(recipe.stationBuildingID))
            return null;

        var buildings = DailyCycleManager.Instance?.cityBuildings;
        if (buildings == null) return null;
        return buildings.Find(b => b?.data?.buildingID == recipe.stationBuildingID);
    }

    static IEnumerable<(string itemID, int quantity)> GetIngredients(CraftingRecipeData recipe, int times)
    {
        if (!string.IsNullOrWhiteSpace(recipe.input1ID) && recipe.input1Qty > 0)
            yield return (recipe.input1ID, recipe.input1Qty * times);
        if (!string.IsNullOrWhiteSpace(recipe.input2ID) && recipe.input2Qty > 0)
            yield return (recipe.input2ID, recipe.input2Qty * times);
        if (!string.IsNullOrWhiteSpace(recipe.input3ID) && recipe.input3Qty > 0)
            yield return (recipe.input3ID, recipe.input3Qty * times);
    }
}
