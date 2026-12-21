using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    [Serializable]
    public class WeaponCraftByHeroItemJson
    {
        public string id;
        public string nameEn;
        public string category;
        public string rarity;
        public int sellPrice;
        public int attackBonus;
        public int defenseBonus;
        public string equipSlot;
        public string ringSlot;
        public string craftAt;
        public string heroLock;
        public string[] heroLockList;

        // What a worn ring gives (WeaponCraft_ByHero_v1_2). Effects with no mechanism in the game (crit, evasion, burn,
        // lifesteal, attack speed, gold drop) are written as the same average gain (owner 2026-12-21). 0 on the rest.
        public int ringHp;
        public int ringAttack;
        public int ringAttackPercent;
        public int ringDamageTakenPercent;
        public int ringDropPercent;
        public int ringShopDiscountPercent;
        public int ringFoodHealPercent;
        public int ringHeroExpPercent;
        public int ringFarmExpPercent;
        public int ringFishExpPercent;
        public int ringRareFishPercent;
    }

    [Serializable]
    public class WeaponCraftByHeroInputJson
    {
        public string docId;
        public string itemId;
        public int qty;
    }

    [Serializable]
    public class WeaponCraftByHeroRecipeJson
    {
        public string id;
        public string outputItemId;
        public int outputQty;
        public WeaponCraftByHeroInputJson[] inputs;
    }

    [Serializable]
    public class WeaponCraftByHeroRootJson
    {
        public int schemaVersion;
        public string source;
        public WeaponCraftByHeroItemJson[] items;
        public WeaponCraftByHeroRecipeJson[] recipes;
    }

    /// <summary>Loads <c>Resources/Data/WeaponCraftByHeroData</c> (WeaponCraft_ByHero v1.3).</summary>
    public static class WeaponCraftByHeroCatalog
    {
        private const string ResourcePath = "Data/WeaponCraftByHeroData";

        private static bool loaded;
        private static WeaponCraftByHeroRootJson root;
        private static readonly Dictionary<string, WeaponCraftByHeroItemJson> ItemsById =
            new Dictionary<string, WeaponCraftByHeroItemJson>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, WeaponCraftByHeroRecipeJson> RecipesById =
            new Dictionary<string, WeaponCraftByHeroRecipeJson>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            ItemsById.Clear();
            RecipesById.Clear();

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                return;
            }

            try
            {
                root = JsonUtility.FromJson<WeaponCraftByHeroRootJson>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[WeaponCraftByHeroCatalog] Parse failed: " + ex.Message);
                return;
            }

            if (root?.items != null)
            {
                for (int i = 0; i < root.items.Length; i++)
                {
                    WeaponCraftByHeroItemJson row = root.items[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    ItemsById[row.id.Trim()] = row;
                }
            }

            if (root?.recipes != null)
            {
                for (int i = 0; i < root.recipes.Length; i++)
                {
                    WeaponCraftByHeroRecipeJson row = root.recipes[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    RecipesById[row.id.Trim()] = row;
                }
            }
        }

        public static void ClearForTests()
        {
            loaded = false;
            root = null;
            ItemsById.Clear();
            RecipesById.Clear();
        }

        public static IReadOnlyList<string> GetRecipeIds()
        {
            EnsureLoaded();
            var ids = new List<string>(RecipesById.Keys);
            ids.Sort(StringComparer.OrdinalIgnoreCase);
            return ids;
        }

        public static bool TryGetRecipe(string recipeId, out WeaponCraftByHeroRecipeJson recipe)
        {
            EnsureLoaded();
            recipe = null;
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            return RecipesById.TryGetValue(recipeId.Trim(), out recipe) && recipe != null;
        }

        public static bool TryGetItem(string itemId, out WeaponCraftByHeroItemJson item)
        {
            EnsureLoaded();
            item = null;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return ItemsById.TryGetValue(itemId.Trim(), out item) && item != null;
        }
    }
}
