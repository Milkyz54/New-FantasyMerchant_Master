using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [Serializable]
    public class ItemDbEntry
    {
        public string id;
        public string docId;
        public string nameTh;
        public string nameEn;
        public string category;
        public string tier;
        public int sellPrice;
        public int npcBuyPrice;
        public int hpBonus;
        public int staminaBonus;
        public string rarity;
        public string npcShopId;
        /// <summary>Max durability for farm/equipment tools (§FE-3). 0 = use runtime default.</summary>
        public int maxDurability;
        /// <summary>Flat gold repair cost at NPC craft (§FE-3 §8). 0 = use tier table.</summary>
        public int repairCost;
        /// <summary>High-level type e.g. FarmTool (§FE-3).</summary>
        public string itemType;
        /// <summary>Farm tool subtype e.g. Hoe, Axe (§FE-3).</summary>
        public string subType;
    }

    [Serializable]
    public class BuffDbEntry
    {
        public string name;
        public string effect;
        public int durationMinutes;
        public int costGold;
        public string resourceUsed;
        public string scalingPerLevel;
        public string type;
    }

    [Serializable]
    public class AnimalFarmDefJson
    {
        public string id;
        public string nameTh;
        public string nameEn;
        public string productItemId;
        public int cycleMinutes;
        /// <summary>In-game days of daily feeding required to complete a production cycle. If 0, derived from <see cref="cycleMinutes"/>.</summary>
        public int productionGameDays;
        public string feedItemId;
        /// <summary>A second thing collected with the product, e.g. the chicken's meat with its egg (FoodCraft_BuffSystem).</summary>
        public string byproductItemId;
    }

    [Serializable]
    public class ItemDbRoot
    {
        public int schemaVersion;
        public string source;
        public ItemDbEntry[] items;
        public AnimalFarmDefJson[] animals;
        public BuffDbEntry[] buffs;
    }

    public static class ItemDatabase
    {
        private const string ResourcePath = "Data/ItemDB";
        private static bool loaded;
        private static readonly Dictionary<string, ItemDbEntry> ById =
            new Dictionary<string, ItemDbEntry>(StringComparer.OrdinalIgnoreCase);
        private static BuffDbEntry[] buffsCache = Array.Empty<BuffDbEntry>();
        private static AnimalFarmDefJson[] animalsCache = Array.Empty<AnimalFarmDefJson>();
        private static readonly Dictionary<string, AnimalFarmDefJson> AnimalsById =
            new Dictionary<string, AnimalFarmDefJson>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                loaded = true;
                return;
            }

            try
            {
                ItemDbRoot root = JsonUtility.FromJson<ItemDbRoot>(ta.text);
                ById.Clear();
                if (root?.items != null)
                {
                    for (int i = 0; i < root.items.Length; i++)
                    {
                        ItemDbEntry e = root.items[i];
                        if (e != null && !string.IsNullOrWhiteSpace(e.id))
                        {
                            ById[e.id.Trim()] = e;
                        }
                    }
                }

                buffsCache = root?.buffs ?? Array.Empty<BuffDbEntry>();
                animalsCache = root?.animals ?? Array.Empty<AnimalFarmDefJson>();
                AnimalsById.Clear();
                if (animalsCache != null)
                {
                    for (int a = 0; a < animalsCache.Length; a++)
                    {
                        AnimalFarmDefJson an = animalsCache[a];
                        if (an != null && !string.IsNullOrWhiteSpace(an.id))
                        {
                            AnimalsById[an.id.Trim()] = an;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ItemDatabase] Failed to parse ItemDB.json: " + ex.Message);
            }

            loaded = true;
        }

        public static bool TryGetItem(string itemId, out ItemDbEntry entry)
        {
            EnsureLoaded();
            entry = null;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return ById.TryGetValue(itemId.Trim(), out entry);
        }

        public static int GetSuggestedSellPrice(string itemId)
        {
            if (!TryGetItem(itemId, out ItemDbEntry e) || e == null)
            {
                return 0;
            }

            return Mathf.Max(0, e.sellPrice);
        }

        public static IReadOnlyList<BuffDbEntry> GetBuffs()
        {
            EnsureLoaded();
            return buffsCache;
        }

        public static IReadOnlyList<AnimalFarmDefJson> GetAnimalDefinitions()
        {
            EnsureLoaded();
            return animalsCache;
        }

        public static bool TryGetAnimalDefinition(string animalId, out AnimalFarmDefJson def)
        {
            EnsureLoaded();
            def = null;
            if (string.IsNullOrWhiteSpace(animalId))
            {
                return false;
            }

            return AnimalsById.TryGetValue(animalId.Trim(), out def);
        }

        public static string GetItemDisplayName(string itemId)
        {
            if (TryGetItem(itemId, out ItemDbEntry e) && e != null)
            {
                return GetItemDisplayName(e);
            }

            return string.IsNullOrWhiteSpace(itemId) ? string.Empty : itemId.Trim();
        }

        public static string GetItemDisplayName(ItemDbEntry e)
        {
            if (e == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(e.nameEn))
            {
                return e.nameEn.Trim();
            }

            return string.IsNullOrWhiteSpace(e.id) ? string.Empty : e.id.Trim();
        }

        public static string GetAnimalDisplayName(AnimalFarmDefJson a)
        {
            if (a == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(a.nameEn))
            {
                return a.nameEn.Trim();
            }

            return string.IsNullOrWhiteSpace(a.id) ? string.Empty : a.id.Trim();
        }

        public static string GetAnimalDisplayNameById(string animalId)
        {
            if (TryGetAnimalDefinition(animalId, out AnimalFarmDefJson a) && a != null)
            {
                return GetAnimalDisplayName(a);
            }

            return GetItemDisplayName(animalId);
        }

        /// <summary>Days of consecutive daily feeding (after sleep/day advance) needed to reach harvest.</summary>
        public static int GetAnimalProductionGameDays(AnimalFarmDefJson def)
        {
            if (def == null)
            {
                return 1;
            }

            if (def.productionGameDays > 0)
            {
                return Mathf.Max(1, def.productionGameDays);
            }

            if (def.cycleMinutes >= 1440)
            {
                return Mathf.Max(1, def.cycleMinutes / 1440);
            }

            return 1;
        }

        public static int GetNpcBuyPrice(string itemId)
        {
            if (!TryGetItem(itemId, out ItemDbEntry e) || e == null)
            {
                return 0;
            }

            if (string.Equals(e.id, SeasonalNpcShopItemGate.FungicideItemId, StringComparison.OrdinalIgnoreCase)
                && !SeasonalNpcShopItemGate.IsAvailableForPurchase(e.id, SeasonalPriceRules.ResolveCurrentSeason()))
                return 0;
            return FantasyMerchant.Story.FinalRewards.Price(Mathf.Max(0, e.npcBuyPrice));
        }

        public static int GetTotalNpcPurchaseCost(string itemId, int quantity)
        {
            int unit = GetNpcBuyPrice(itemId);
            return unit * Mathf.Max(0, quantity);
        }

        public static List<ItemDbEntry> GetAllItemEntriesSnapshot()
        {
            EnsureLoaded();
            var list = new List<ItemDbEntry>();
            foreach (KeyValuePair<string, ItemDbEntry> pair in ById)
            {
                if (pair.Value != null)
                {
                    list.Add(pair.Value);
                }
            }

            return list;
        }

        public static void CollectNpcShopConsumables(
            List<ItemDbEntry> seeds,
            List<ItemDbEntry> animalFeeds,
            List<ItemDbEntry> general)
        {
            seeds.Clear();
            animalFeeds.Clear();
            general.Clear();
            List<ItemDbEntry> all = GetAllItemEntriesSnapshot();
            for (int i = 0; i < all.Count; i++)
            {
                ItemDbEntry e = all[i];
                if (e == null || e.npcBuyPrice <= 0)
                {
                    continue;
                }

                // Routed to merchant specialist shops via npcShopId — exclude from legacy bucketing.
                if (!string.IsNullOrWhiteSpace(e.npcShopId))
                {
                    continue;
                }

                string cat = e.category ?? string.Empty;
                if (string.Equals(cat, "seed", StringComparison.OrdinalIgnoreCase))
                {
                    seeds.Add(e);
                }
                else if (string.Equals(cat, "animal_feed", StringComparison.OrdinalIgnoreCase))
                {
                    animalFeeds.Add(e);
                }
                else
                {
                    general.Add(e);
                }
            }
        }

        public static bool TryResolveNpcMerchantShopTag(NpcMerchantShopKind kind, out string tag)
        {
            switch (kind)
            {
                case NpcMerchantShopKind.SeedShop:
                    tag = "SeedShop";
                    return true;
                case NpcMerchantShopKind.LivestockShop:
                    tag = "LivestockShop";
                    return true;
                case NpcMerchantShopKind.MaterialShop:
                    tag = "MaterialShop";
                    return true;
                case NpcMerchantShopKind.NolandFishingShop:
                    tag = "NolandShop";
                    return true;
                case NpcMerchantShopKind.RobinFarmDecorationShop:
                    tag = FarmDecorationItemDbRules.RobinFarmDecorationShopTag;
                    return true;
                default:
                    tag = string.Empty;
                    return false;
            }
        }

        /// <summary>Items tagged with <see cref="ItemDbEntry.npcShopId"/> matching the merchant kind (sorted by English display name / id).</summary>
        public static void CollectNpcMerchantShopInventory(NpcMerchantShopKind shopKind, List<ItemDbEntry> dst)
        {
            dst.Clear();
            if (!TryResolveNpcMerchantShopTag(shopKind, out string tag))
            {
                return;
            }

            EnsureLoaded();
            List<ItemDbEntry> all = GetAllItemEntriesSnapshot();
            for (int i = 0; i < all.Count; i++)
            {
                ItemDbEntry e = all[i];
                if (e == null || e.npcBuyPrice <= 0 || string.IsNullOrWhiteSpace(e.npcShopId))
                {
                    continue;
                }

                if (!string.Equals(e.npcShopId.Trim(), tag, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                dst.Add(e);
            }

            SeasonalNpcShopItemGate.FilterMerchantInventory(dst);
            dst.Sort(MerchantInventoryDisplayOrder);
        }

        private static int MerchantInventoryDisplayOrder(ItemDbEntry a, ItemDbEntry b)
        {
            return string.Compare(MerchantSortKey(a), MerchantSortKey(b), StringComparison.OrdinalIgnoreCase);
        }

        private static string MerchantSortKey(ItemDbEntry x)
        {
            return GetItemDisplayName(x);
        }
    }
}
