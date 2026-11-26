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

        public bool CanCraft(string recipeId, InventorySystem inventory)
        {
            if (inventory == null || !TryGetRecipe(recipeId, out FoodCraftRecipeJson r) || r.inputs == null)
            {
                return false;
            }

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

            if (!CanCraft(recipeId, inventory))
            {
                return false;
            }

            for (int i = 0; i < r.inputs.Length; i++)
            {
                FoodCraftInputJson inRow = r.inputs[i];
                int need = Mathf.Max(1, inRow.qty);
                bool removed = FantasyMerchant.Inventory.BossHeartItemRules.IsAnyHeartToken(inRow.itemId)
                    ? FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeLowest(inventory, need) // lowest tier first
                    : inventory.RemoveItem(inRow.itemId, need);
                if (!removed)
                {
                    return false;
                }
            }

            int outQty = Mathf.Max(1, r.outputQty);
            if (string.IsNullOrWhiteSpace(r.outputItemId))
            {
                return false;
            }

            inventory.AddItem(r.outputItemId.Trim(), outQty);
            return true;
        }

        public IReadOnlyCollection<string> GetRecipeIds()
        {
            return recipeById.Keys;
        }
    }
}
