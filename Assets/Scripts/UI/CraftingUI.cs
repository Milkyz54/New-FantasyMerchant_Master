using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CraftingUI : MonoBehaviour
{
    public Transform recipeContainer;
    public GameObject recipeCellPrefab;
    public TextMeshProUGUI statusText;
    private readonly List<GameObject> _rows = new();

    void Start()
    {
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.OnCraftCompleted += HandleCraftCompleted;
            CraftingManager.Instance.OnCraftFailed += HandleCraftFailed;
        }
        Rebuild();
    }

    void OnDestroy()
    {
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.OnCraftCompleted -= HandleCraftCompleted;
            CraftingManager.Instance.OnCraftFailed -= HandleCraftFailed;
        }
    }

    public void Rebuild()
    {
        foreach (var row in _rows) if (row != null) Destroy(row);
        _rows.Clear();
        if (recipeContainer == null || recipeCellPrefab == null || CSVLoader.Instance?.CraftingRecipes == null) return;

        foreach (var recipe in CSVLoader.Instance.CraftingRecipes)
        {
            var go = Instantiate(recipeCellPrefab, recipeContainer);
            _rows.Add(go);
            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = $"{recipe.outputNameTH} ({recipe.outputItemID})\nCost: {recipe.goldCost}";
        }
    }

    public bool Craft(string recipeID)
    {
        bool ok = CraftingManager.Instance != null && CraftingManager.Instance.Craft(recipeID, 1);
        if (!ok) SetStatus("Craft failed");
        return ok;
    }

    void HandleCraftCompleted(CraftingRecipeData recipe, int times)
    {
        SetStatus($"Crafted {recipe.outputNameTH} x{recipe.outputQty * times}");
        NotificationSystem.Instance?.AddNotification(
            NotificationType.CraftSuccess, recipe.recipeID, $"คราฟ {recipe.outputNameTH} สำเร็จ", 0.7f);
    }

    void HandleCraftFailed(CraftingRecipeData recipe, int _)
    {
        SetStatus($"Craft failed: {recipe?.recipeID ?? "Unknown"}");
    }

    void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}
