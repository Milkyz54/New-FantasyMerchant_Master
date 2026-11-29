namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Which categories count as dungeon haul — the things the player went down to fetch, as opposed to
    /// the tools, food and equipment they packed before leaving.
    ///
    /// It was ported to open selling up, and that turned out to be unnecessary: selling here is already
    /// universal. <c>NpcShopHeroBagSellBridge.CollectSellRows</c> lists everything priced in the hero
    /// bag at every shop and never looks at the merchant kind, so seeds, livestock and minerals alike
    /// already sell anywhere, which is what the owner wants. (<c>NpcShopSellActions.IsSellEligible</c>,
    /// which does check a catalogue, has no callers at all and reads the legacy store besides.)
    ///
    /// What it is actually for is <see cref="FantasyMerchant.Combat.Dungeon.DungeonHaulPenaltyRules"/>:
    /// a failed run drops half of these categories and leaves everything else alone, so dying costs the
    /// greed and not the preparation.
    /// </summary>
    public static class CommerceZoneUniversalSellRules
    {
        /// <summary>Mineral, material and natural: what comes out of the dungeon rather than into it.</summary>
        public static bool IsUniversallySellableCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            return string.Equals(c, "mineral", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "material", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "natural", System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Needs a sell price — an item worth nothing must not open a sale for zero gold.</summary>
        public static bool IsUniversallySellable(string category, int sellPrice)
        {
            return sellPrice > 0 && IsUniversallySellableCategory(category);
        }
    }
}
