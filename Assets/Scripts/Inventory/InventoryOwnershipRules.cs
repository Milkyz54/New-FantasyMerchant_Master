using System;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    /// <summary>Which store is authoritative for an item.</summary>
    public enum InventoryOwner
    {
        /// <summary>Legacy <c>Economy.InventorySystem</c> — one global store, no slot limit.</summary>
        Main = 0,

        /// <summary>Per-hero bag, 20 slots, what the player opens with [I].</summary>
        HeroBag = 1,

        /// <summary>
        /// The third store: <c>House.HouseDecorationSystem.virtualInventory</c>, with its own save
        /// through <c>HouseDecorationSaveBridge</c>. Its own summary says "virtual furniture inventory
        /// (not main InventorySystem)" — furniture is seen and placed from the house decoration UI,
        /// never from the hero bag. Plan V9 line 22 says three stores; this is the one easily missed.
        /// </summary>
        HouseDecoration = 2
    }

    /// <summary>
    /// §11.2 — the ownership matrix, as data instead of a decision repeated at every call site.
    ///
    /// The game has two stores: an uncapped global dictionary and a 20-slot-per-hero bag. Until now
    /// each caller picked one for itself, and four separate bugs came from picking the store the
    /// player cannot open — world pickups, boss hearts, and two more. The gateway asks this table
    /// instead, so "it went into the wrong bag" stops being possible to write.
    ///
    /// Categories are the real ones in ItemDB.json (231 items, 24 categories). The split follows what
    /// the item is for: things the hero carries and uses on the road go in the bag the player opens;
    /// bulk production and economy stock stays in the main store, which has no slot limit and so can
    /// never reject a harvest.
    ///
    /// NOTE for the owner: plan §11.2 lists Boss Heart under the main store. Boss Heart's category is
    /// <c>special_seed</c>, which this table puts in the hero bag, matching the behaviour approved in
    /// play on 2026-11-29 — the heart has to be visible to the player. The plan text and this table
    /// disagree on that one row; the table follows the tested decision.
    /// </summary>
    public static class InventoryOwnershipRules
    {
        /// <summary>Carried and used by the hero: gear, consumables, and dungeon haul.</summary>
        private static readonly string[] HeroBagCategories =
        {
            "weapon", "armor", "head", "ring", "tool",
            "food", "food_hp", "food_stamina", "meat", "fish",
            "mineral", "material", "natural", "mushroom_gift", "special_seed",

            // TRACED 2026-11-29, and it corrected this table. Harvested crops go to the hero bag via
            // FarmHarvestItemPickupBridge, not to the main store as first written here. The owner's
            // own screenshot shows Cucumber (crop_harvest) x7 sitting in the bag. Had the first
            // version been used to migrate the farm, the harvest would have moved out of the bag the
            // player watches — the very bug this table exists to prevent.
            "crop_harvest"
        };

        /// <summary>
        /// Bulk production and economy stock. The main store has no slot limit, so a harvest or a
        /// livestock delivery can never be refused for want of space.
        /// </summary>
        private static readonly string[] MainStoreCategories =
        {
            // TRACED: AnimalFarmSystem adds produce and feed through InventorySystem.AddItem.
            "animal_product", "animal_livestock", "animal_feed",

            // TRACED: MarriageSystem:223 adds the wedding ring through InventorySystem.AddItem.
            "wedding",

            // TRACED, and the answer is "both". FarmPanel:188/1528/1537 takes seeds from the main
            // store while FarmPlotHeroBagBridge:84 takes them from the hero bag; fishing is the same
            // shape, FishingSystem:85 against FishingCatchHeroBagBridge:22. Listing one owner here
            // would be a lie either way, which is why the gateway reads and removes across both
            // stores (CountTotal, TryRemoveAnywhere) instead of trusting this row for consumption.
            "seed", "fishing_supply",

            // TRACED: no code references this category at all — it is data-only, for NPC-side items.
            "npc_only"
        };

        /// <summary>
        /// Furniture: bought and placed through <c>HouseDecorationSystem</c>, which keeps its own
        /// inventory and its own save file. It never passes through either of the other two stores.
        /// </summary>
        private static readonly string[] HouseDecorationCategories =
        {
            "farm_decoration"
        };

        /// <summary>Unknown categories go to the main store: it cannot run out of room, so nothing is lost.</summary>
        public const InventoryOwner FallbackOwner = InventoryOwner.Main;

        public static InventoryOwner ResolveOwnerForCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return FallbackOwner;
            }

            string key = category.Trim();

            for (int i = 0; i < HeroBagCategories.Length; i++)
            {
                if (string.Equals(HeroBagCategories[i], key, StringComparison.OrdinalIgnoreCase))
                {
                    return InventoryOwner.HeroBag;
                }
            }

            for (int i = 0; i < MainStoreCategories.Length; i++)
            {
                if (string.Equals(MainStoreCategories[i], key, StringComparison.OrdinalIgnoreCase))
                {
                    return InventoryOwner.Main;
                }
            }

            for (int i = 0; i < HouseDecorationCategories.Length; i++)
            {
                if (string.Equals(HouseDecorationCategories[i], key, StringComparison.OrdinalIgnoreCase))
                {
                    return InventoryOwner.HouseDecoration;
                }
            }

            return FallbackOwner;
        }

        /// <summary>Owner for an item id, read from ItemDB. Unknown ids fall back to the main store.</summary>
        public static InventoryOwner ResolveOwnerForItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return FallbackOwner;
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId.Trim(), out ItemDbEntry entry) && entry != null)
            {
                return ResolveOwnerForCategory(entry.category);
            }

            return FallbackOwner;
        }

        /// <summary>Every category this table knows, so a test can prove none was left unclaimed.</summary>
        public static string[] GetKnownCategories()
        {
            var all = new string[
                HeroBagCategories.Length + MainStoreCategories.Length + HouseDecorationCategories.Length];
            HeroBagCategories.CopyTo(all, 0);
            MainStoreCategories.CopyTo(all, HeroBagCategories.Length);
            HouseDecorationCategories.CopyTo(all, HeroBagCategories.Length + MainStoreCategories.Length);
            return all;
        }

        public static bool IsValidRequest(string itemId, int quantity)
        {
            return !string.IsNullOrWhiteSpace(itemId) && quantity > 0;
        }

        /// <summary>
        /// §11.2 row "ของในกระเป๋าฮีโร่ระหว่างเดินทาง": anything the hero picks up in the field goes to
        /// the bag they are carrying, whatever its category. Ownership has two axes, not one — a
        /// crop in the barn belongs to the main store, the same crop looted mid-run belongs to the bag
        /// the player can open right then. Routing field pickups by category alone would put some of
        /// them back out of sight, which is the bug this whole gateway exists to prevent.
        /// </summary>
        public static InventoryOwner ResolveOwnerForFieldPickup()
        {
            return InventoryOwner.HeroBag;
        }
    }
}
