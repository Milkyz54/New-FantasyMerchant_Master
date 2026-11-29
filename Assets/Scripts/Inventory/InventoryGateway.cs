using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// §11.3 — the one door into both inventories.
    ///
    /// Callers stop choosing a store. They say what item and how many; the gateway asks
    /// <see cref="InventoryOwnershipRules"/> where it belongs, validates the whole request, and then
    /// commits once. That is what stops "it went into the bag the player cannot open", which caused
    /// four separate bugs on its own.
    ///
    /// Neither store is removed — plan §11.3 forbids that until the ownership matrix has been traced
    /// against the code. This is the gateway that makes the tracing safe to act on.
    ///
    /// <para>Guarantees</para>
    /// <list type="bullet">
    /// <item>A rejected request changes nothing: quantity, item id and space are checked before any write.</item>
    /// <item><see cref="TryTransfer"/> never leaves half a move — the destination is filled first, and the
    /// source is only debited once that succeeded.</item>
    /// </list>
    /// </summary>
    public static class InventoryGateway
    {
        /// <summary>Resolved per call because the active hero changes.</summary>
        private static string ResolveHeroId()
        {
            return HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
        }

        public static InventoryOwner ResolveOwner(string itemId)
        {
            return InventoryOwnershipRules.ResolveOwnerForItem(itemId);
        }

        /// <summary>How many of an item the player has, in whichever store owns it.</summary>
        public static int Count(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            return ResolveOwner(id) == InventoryOwner.HeroBag
                ? CountIn(InventoryOwner.HeroBag, id)
                : CountIn(InventoryOwner.Main, id);
        }

        /// <summary>How many of an item sit in one specific store, regardless of who owns it.</summary>
        public static int CountIn(InventoryOwner owner, string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();

            if (owner == InventoryOwner.HouseDecoration)
            {
                return 0; // owned by HouseDecorationSystem, see TryAddTo
            }

            if (owner == InventoryOwner.HeroBag)
            {
                HeroInventorySystem hero = HeroInventorySystem.Instance;
                string heroId = ResolveHeroId();
                return hero != null && !string.IsNullOrWhiteSpace(heroId) ? hero.CountItem(heroId, id) : 0;
            }

            InventorySystem main = InventorySystem.Instance;
            return main != null ? main.GetCount(id) : 0;
        }

        /// <summary>Adds to the store that owns the item. False means nothing was stored.</summary>
        public static bool TryAdd(string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity))
            {
                return false;
            }

            return TryAddTo(ResolveOwner(itemId), itemId, quantity);
        }

        /// <summary>Adds to a named store. Used by transfers and by callers that must override the owner.</summary>
        public static bool TryAddTo(InventoryOwner owner, string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity))
            {
                return false;
            }

            string id = itemId.Trim();
            int qty = Mathf.Max(1, quantity);

            if (owner == InventoryOwner.HouseDecoration)
            {
                // Furniture lives in HouseDecorationSystem with its own save. Refuse rather than put
                // it in a store the decoration UI never reads - a silent fallback here would hide
                // the furniture exactly the way the other stores hid items.
                Debug.LogWarning(
                    $"[InventoryGateway] '{id}' belongs to HouseDecorationSystem; add it through that system.");
                return false;
            }

            if (owner == InventoryOwner.HeroBag)
            {
                HeroInventorySystem hero = HeroInventorySystem.Instance;
                string heroId = ResolveHeroId();
                if (hero == null || string.IsNullOrWhiteSpace(heroId))
                {
                    return false;
                }

                return hero.TryAddItem(heroId, id, qty);
            }

            InventorySystem main = InventorySystem.Instance;
            if (main == null)
            {
                return false;
            }

            main.AddItem(id, qty);
            return true;
        }

        /// <summary>Removes from the store that owns the item. False means nothing was removed.</summary>
        public static bool TryRemove(string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity))
            {
                return false;
            }

            return TryRemoveFrom(ResolveOwner(itemId), itemId, quantity);
        }

        public static bool TryRemoveFrom(InventoryOwner owner, string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity))
            {
                return false;
            }

            string id = itemId.Trim();
            int qty = Mathf.Max(1, quantity);

            if (owner == InventoryOwner.HouseDecoration)
            {
                return false; // owned by HouseDecorationSystem, see TryAddTo
            }

            if (owner == InventoryOwner.HeroBag)
            {
                HeroInventorySystem hero = HeroInventorySystem.Instance;
                string heroId = ResolveHeroId();
                if (hero == null || string.IsNullOrWhiteSpace(heroId))
                {
                    return false;
                }

                return hero.TryRemoveItem(heroId, id, qty);
            }

            InventorySystem main = InventorySystem.Instance;
            return main != null && main.RemoveItem(id, qty);
        }

        /// <summary>
        /// Whether a field pickup would fit, without taking anything. Lets a caller leave the item on
        /// the ground instead of consuming it into a full bag.
        /// </summary>
        public static bool CanCollectFieldPickup(string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity))
            {
                return false;
            }

            string heroId = ResolveHeroId();
            return !string.IsNullOrWhiteSpace(heroId)
                && !ItemPickupPopupUiRules.ShouldBlockHeroBagPickup(heroId, itemId.Trim(), quantity);
        }

        /// <summary>
        /// Takes something the hero picked up in the field into the bag they are carrying — the §11.2
        /// travelling row, which is by context rather than category.
        ///
        /// No fallback on purpose: the three pickup callers disagree about what a full bag should mean
        /// (leave it on the ground, or store it elsewhere), so that choice stays with them. This owns
        /// only the part they share.
        /// </summary>
        public static bool TryCollectFieldPickup(string itemId, int quantity)
        {
            if (!CanCollectFieldPickup(itemId, quantity))
            {
                return false;
            }

            return TryAddTo(InventoryOwnershipRules.ResolveOwnerForFieldPickup(), itemId, quantity);
        }

        /// <summary>
        /// Moves items between the stores as one transaction. The destination is filled first and the
        /// source debited only if that worked, so a full hero bag loses nothing: the plan's "ไม่ได้ฝั่ง
        /// ใดฝั่งหนึ่งครึ่งทาง".
        /// </summary>
        public static bool TryTransfer(InventoryOwner from, InventoryOwner to, string itemId, int quantity)
        {
            if (!InventoryOwnershipRules.IsValidRequest(itemId, quantity) || from == to)
            {
                return false;
            }

            string id = itemId.Trim();
            int qty = Mathf.Max(1, quantity);

            if (CountIn(from, id) < qty)
            {
                return false;
            }

            if (!TryAddTo(to, id, qty))
            {
                return false;
            }

            if (TryRemoveFrom(from, id, qty))
            {
                return true;
            }

            // The source refused after the destination accepted — put it back rather than duplicate.
            TryRemoveFrom(to, id, qty);
            return false;
        }
    }
}
