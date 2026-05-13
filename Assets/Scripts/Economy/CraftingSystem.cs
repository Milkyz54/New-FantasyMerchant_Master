using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [DisallowMultipleComponent]
    public class CraftingSystem : MonoBehaviour
    {
        [System.Serializable]
        public class CraftRecipe
        {
            public string recipeId;
            public string inputItem;
            public int inputQty;
            public string outputItem;
            public int outputQty;
            public int craftTimeDays;
        }

        public static CraftingSystem Instance { get; private set; }

        [SerializeField] private string recipesResourcePath = "Data/CraftingRecipes";
        [SerializeField] private InventorySystem inventorySystem;
        [SerializeField] private List<CraftRecipe> recipes = new List<CraftRecipe>();

        private readonly Dictionary<string, CraftRecipe> recipeById = new Dictionary<string, CraftRecipe>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeSystem()
        {
            if (GameObject.Find(nameof(CraftingSystem)) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(CraftingSystem));
            host.AddComponent<CraftingSystem>();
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
            ResolveInventoryIfNeeded();
            LoadRecipes();
        }

        public IReadOnlyList<CraftRecipe> GetRecipes()
        {
            return recipes;
        }

        public bool CheckCanCraft(string recipeId)
        {
            ResolveInventoryIfNeeded();
            if (!TryGetRecipe(recipeId, out CraftRecipe recipe) || inventorySystem == null)
            {
                return false;
            }

            int have = inventorySystem.GetCount(recipe.inputItem);
            return have >= recipe.inputQty;
        }

        public bool ExecuteCraft(string recipeId)
        {
            ResolveInventoryIfNeeded();
            if (!TryGetRecipe(recipeId, out CraftRecipe recipe) || inventorySystem == null)
            {
                return false;
            }

            if (inventorySystem.GetCount(recipe.inputItem) < recipe.inputQty)
            {
                return false;
            }

            if (!inventorySystem.RemoveItem(recipe.inputItem, recipe.inputQty))
            {
                return false;
            }

            inventorySystem.AddItem(recipe.outputItem, recipe.outputQty);
            return true;
        }

        private bool TryGetRecipe(string recipeId, out CraftRecipe recipe)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                recipe = null;
                return false;
            }

            return recipeById.TryGetValue(recipeId.Trim(), out recipe);
        }

        private void ResolveInventoryIfNeeded()
        {
            if (inventorySystem != null)
            {
                return;
            }

            GameObject inventoryObject = GameObject.Find(nameof(InventorySystem));
            if (inventoryObject != null)
            {
                inventorySystem = inventoryObject.GetComponent<InventorySystem>();
            }
        }

        private void LoadRecipes()
        {
            recipes.Clear();
            recipeById.Clear();

            TextAsset csv = Resources.Load<TextAsset>(recipesResourcePath);
            if (csv == null)
            {
                Debug.LogWarning("[CraftingSystem] Missing recipes csv at Resources/" + recipesResourcePath);
                return;
            }

            string[] lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 6)
                {
                    continue;
                }

                string recipeId = cols[0].Trim();
                string inputItem = cols[1].Trim();
                string outputItem = cols[3].Trim();
                if (string.IsNullOrWhiteSpace(recipeId) || string.IsNullOrWhiteSpace(inputItem) || string.IsNullOrWhiteSpace(outputItem))
                {
                    continue;
                }

                if (!int.TryParse(cols[2].Trim(), out int inputQty))
                {
                    continue;
                }

                if (!int.TryParse(cols[4].Trim(), out int outputQty))
                {
                    continue;
                }

                if (!int.TryParse(cols[5].Trim(), out int craftDays))
                {
                    craftDays = 0;
                }

                CraftRecipe recipe = new CraftRecipe
                {
                    recipeId = recipeId,
                    inputItem = inputItem,
                    inputQty = Mathf.Max(1, inputQty),
                    outputItem = outputItem,
                    outputQty = Mathf.Max(1, outputQty),
                    craftTimeDays = Mathf.Max(0, craftDays)
                };

                recipes.Add(recipe);
                recipeById[recipe.recipeId] = recipe;
            }
        }
    }
}
