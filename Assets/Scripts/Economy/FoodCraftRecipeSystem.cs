using FantasyMerchant.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [Serializable]
    public class FoodCraftInputJson
    {
        public string itemId;
        public int qty;
    }

    [Serializable]
    public class FoodCraftRecipeJson
    {
        public string id;
        public string outputItemId;
        public int outputQty;
        public FoodCraftInputJson[] inputs;
    }

    [Serializable]
    public class FoodCraftRecipeListJson
    {
        public int schemaVersion;
        public string source;
        public FoodCraftRecipeJson[] recipes;
    }

    [DisallowMultipleComponent]
    public class FoodCraftRecipeSystem : MonoBehaviour
    {
        public static FoodCraftRecipeSystem Instance { get; private set; }

        [SerializeField] private string recipesResourcePath = "Data/FoodCraftRecipes";

        private readonly Dictionary<string, FoodCraftRecipeJson> recipeById =
            new Dictionary<string, FoodCraftRecipeJson>(StringComparer.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<FoodCraftRecipeSystem>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FoodCraftRecipeSystem));
            host.AddComponent<FoodCraftRecipeSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadRecipes();
        }

        /// <summary>EditMode tests (Awake may not run).</summary>
        public void RegisterInstanceForEditModeTests()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
            LoadRecipes();
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void LoadRecipes()
        {
            recipeById.Clear();
            TextAsset ta = Resources.Load<TextAsset>(recipesResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[FoodCraftRecipeSystem] Missing json at Resources/" + recipesResourcePath);
                return;
            }

            try
            {
                FoodCraftRecipeListJson list = JsonUtility.FromJson<FoodCraftRecipeListJson>(ta.text);
                if (list?.recipes == null)
                {
                    return;
                }

                for (int i = 0; i < list.recipes.Length; i++)
                {
                    FoodCraftRecipeJson r = list.recipes[i];
                    if (r != null && !string.IsNullOrWhiteSpace(r.id))
                    {
                        recipeById[r.id.Trim()] = r;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FoodCraftRecipeSystem] Parse error: " + ex.Message);
            }
        }

        public bool TryGetRecipe(string recipeId, out FoodCraftRecipeJson recipe)
        {
            recipe = null;
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            return recipeById.TryGetValue(recipeId.Trim(), out recipe);
        }

        // Forest pickups live in the active hero bag. Stage both consumption and output
        // on value-type slots, so a full bag or missing ingredient never spends anything.
        private static bool TryForestRecipe(FoodCraftRecipeJson recipe, bool commit)
        {
            var bag = HeroInventorySystem.Instance;
            if (bag == null || recipe.inputs.Length == 0 || recipe.outputQty <= 0
                || !ItemDatabase.TryGetItem(recipe.outputItemId, out _)) return false;
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var slots = bag.CaptureBagSnapshot(hero);
            foreach (var input in recipe.inputs)
            {
                if (input == null || input.qty <= 0) return false;
                int remaining = input.qty;
                for (int i = 0; i < slots.Length && remaining > 0; i++)
                {
                    if (slots[i].IsEmpty || !string.Equals(slots[i].itemId, input.itemId, StringComparison.OrdinalIgnoreCase)) continue;
                    int used = Math.Min(remaining, slots[i].quantity);
                    slots[i].quantity -= used;
                    remaining -= used;
                    if (slots[i].IsEmpty) slots[i] = HeroItemSlot.Empty;
                }
                if (remaining != 0) return false;
            }
            int target = Array.FindIndex(slots, x => !x.IsEmpty &&
                string.Equals(x.itemId, recipe.outputItemId, StringComparison.OrdinalIgnoreCase));
            if (target < 0) target = Array.FindIndex(slots, x => x.IsEmpty);
            if (target < 0) return false;
            int current = slots[target].IsEmpty ? 0 : slots[target].quantity;
            if (current > int.MaxValue - recipe.outputQty) return false;
            slots[target] = new HeroItemSlot { itemId = recipe.outputItemId, quantity = current + recipe.outputQty };
            if (commit) bag.ApplyBagSnapshot(hero, slots);
            return true;
        }

        public bool CanCraft(string recipeId, InventorySystem inventory)
        {
            if (inventory == null || !TryGetRecipe(recipeId, out FoodCraftRecipeJson r) || r.inputs == null)
            {
                return false;
            }
            if (r.id is "FD-NEW01" or "FD-NEW02" or "FD-NEW03" or "FD-NEW04")
                return TryForestRecipe(r, false);


            for (int i = 0; i < r.inputs.Length; i++)
            {
                FoodCraftInputJson inRow = r.inputs[i];
                if (inRow == null || string.IsNullOrWhiteSpace(inRow.itemId))
                {
                    return false;
                }

                int need = Mathf.Max(1, inRow.qty);
                int have = FantasyMerchant.Inventory.BossHeartItemRules.IsAnyHeartToken(inRow.itemId)
                    ? FantasyMerchant.Inventory.BossHeartItemRules.CountAll(inventory) // V9 §26 H1: any heart tier
                    : inventory.GetCount(inRow.itemId);
                if (have < need)
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryCraft(string recipeId, InventorySystem inventory)
        {
            if (inventory == null || !TryGetRecipe(recipeId, out FoodCraftRecipeJson r) || r.inputs == null)
            {
                return false;
            }
            if (r.id is "FD-NEW01" or "FD-NEW02" or "FD-NEW03" or "FD-NEW04")
                return TryForestRecipe(r, true);


            if (!CanCraft(recipeId, inventory) || r.inputs.Length == 0 || r.outputQty <= 0 ||
                string.IsNullOrWhiteSpace(r.outputItemId) || inventory.GetCount(r.outputItemId.Trim()) > int.MaxValue - r.outputQty)
            {
                return false;
            }

            var stock = inventory.CaptureInventoryForSave();
            for (int i = 0; i < r.inputs.Length; i++)
            {
                FoodCraftInputJson inRow = r.inputs[i];
                int need = Mathf.Max(1, inRow.qty);
                bool removed = FantasyMerchant.Inventory.BossHeartItemRules.IsAnyHeartToken(inRow.itemId)
                    ? FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeLowest(inventory, need) // lowest tier first
                    : inventory.RemoveItem(inRow.itemId, need);
                if (!removed)
                {
                    inventory.RestoreInventoryFromSave(stock);
                    return false;
                }
            }

            inventory.AddItem(r.outputItemId.Trim(), r.outputQty);
            return true;
        }

        public IReadOnlyCollection<string> GetRecipeIds()
        {
            return recipeById.Keys;
        }
    }
}
