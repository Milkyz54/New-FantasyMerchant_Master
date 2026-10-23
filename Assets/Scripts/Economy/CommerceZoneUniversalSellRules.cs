namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Every shop on the commerce lane buys dungeon haul. Shop catalogues are otherwise one-to-one: an
    /// item carries a single <c>npcShopId</c> and only that shop will take it, which is right for seeds
    /// and livestock but wrong for what the player drags out of the dungeon — hunting down the one
    /// merchant who accepts iron ore is friction, not a decision.
    /// Materials also have no <c>npcBuyPrice</c>, since no shop sells them, so they could never satisfy
    /// the catalogue check at all. This rule is the exception that lets them through; their
    /// <c>sellPrice</c> is what the player is paid.
    /// </summary>
    public static class CommerceZoneUniversalSellRules
    {
        /// <summary>Categories that any commerce-zone merchant will take off the player's hands.</summary>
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
