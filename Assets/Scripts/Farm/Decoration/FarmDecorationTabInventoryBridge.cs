using System.Collections.Generic;
using FantasyMerchant.Economy;

using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>Migrate legacy hero-bag farm deco once; grant/consume Tab inventory.</summary>
    public static class FarmDecorationTabInventoryBridge
    {
        private static bool s_migratedFromHeroBag;

        public static int CountOwned(string itemId)
        {
            EnsureMigratedFromHeroBag();
            return FarmDecorationTabInventoryRules.Count(itemId);
        }

        public static void GrantPurchased(string itemId, int quantity = 1) =>
            FarmDecorationTabInventoryRules.Add(itemId, quantity);

        public static bool TryConsumeOne(string itemId)
        {
            EnsureMigratedFromHeroBag();
            return FarmDecorationTabInventoryRules.TryConsumeOne(itemId);
        }

        public static bool TryReturnOne(string itemId)
        {
            EnsureMigratedFromHeroBag();
            return FarmDecorationTabInventoryRules.TryReturnOne(itemId);
        }

        public static List<FarmDecorationPanelCandidateRules.DecorationCandidate> CollectTabCandidates()
        {
            EnsureMigratedFromHeroBag();
            ItemDatabase.EnsureLoaded();
            var list = new List<FarmDecorationPanelCandidateRules.DecorationCandidate>(16);
            var raw = new List<(string itemId, int count)>();
            FarmDecorationTabInventoryRules.CollectNonZeroEntries(raw);
            for (int i = 0; i < raw.Count; i++)
            {
                (string itemId, int count) row = raw[i];
                list.Add(new FarmDecorationPanelCandidateRules.DecorationCandidate(
                    row.itemId,
                    ItemDatabase.GetItemDisplayName(row.itemId),
                    row.count));
            }

            list.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, System.StringComparison.OrdinalIgnoreCase));
            return list;
        }

        /// <summary>EditMode tests — reset migration + counts.</summary>
        public static void ResetForTests()
        {
            s_migratedFromHeroBag = false;
            FarmDecorationTabInventoryRules.ClearForTests();
        }

        private static void EnsureMigratedFromHeroBag()
        {
            if (s_migratedFromHeroBag)
            {
                return;
            }

            s_migratedFromHeroBag = true;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return;
            }

            string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(heroId);
            if (bag == null)
            {
                return;
            }

            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || slot.quantity <= 0 || string.IsNullOrWhiteSpace(slot.itemId))
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                if (!FarmDecorationItemDbRules.IsFarmDecorationItemId(id))
                {
                    continue;
                }

                FarmDecorationTabInventoryRules.Add(id, slot.quantity);
                heroInv.TryRemoveItem(heroId, id, slot.quantity);
            }
        }
    }
}
