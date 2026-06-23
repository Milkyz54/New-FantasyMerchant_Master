using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationPanelCandidateRules
    {
        public readonly struct DecorationCandidate
        {
            public readonly string ItemId;
            public readonly string DisplayName;
            public readonly int BagCount;
            public readonly RobinTabInventoryCatalogRules.EntryKind Kind;

            public DecorationCandidate(
                string itemId,
                string displayName,
                int bagCount,
                RobinTabInventoryCatalogRules.EntryKind kind = RobinTabInventoryCatalogRules.EntryKind.FarmOutdoor)
            {
                ItemId = itemId ?? string.Empty;
                DisplayName = displayName ?? string.Empty;
                BagCount = bagCount;
                Kind = kind;
            }

            public bool IsHouseFurniture => Kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture;

            public string RowLabel => $"{DisplayName} ×{BagCount}";
        }

        public static List<DecorationCandidate> CollectHeroBagDecorationCandidates() =>
            RobinTabInventoryCatalogRules.CollectAllOwned();
    }
}
