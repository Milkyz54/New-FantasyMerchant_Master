namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// What a failed run costs. Dying took 5% of gold capped at 50, and missing midnight took nothing at
    /// all, so neither outcome was worth avoiding. Now that the money is in the haul rather than the
    /// floor clear reward, the thing to lose is the haul: half of it, rounded down.
    /// That is what turns "one more floor" into a real question — the deeper the player pushes, the more
    /// is riding on getting home.
    /// Only dungeon materials are at risk. Tools, equipment and food the player deliberately packed are
    /// left alone; losing those would punish preparation rather than greed.
    /// </summary>
    public static class DungeonHaulPenaltyRules
    {
        /// <summary>Rounded down, so a single rare item survives — the forgiving half of the choice.</summary>
        public static int ResolveLostQuantity(int carried)
        {
            return carried <= 1 ? 0 : carried / 2;
        }

        /// <summary>
        /// The same categories any merchant will buy. What the player can cash in is what they can drop:
        /// one rule, so the risk always matches the reward.
        /// </summary>
        public static bool IsPenalisedCategory(string category)
        {
            return FantasyMerchant.Economy.CommerceZoneUniversalSellRules
                .IsUniversallySellableCategory(category);
        }

        public static string BuildLossMessage(string reason, int itemsLost)
        {
            if (itemsLost <= 0)
            {
                return reason + " — nothing was carrying over anyway.";
            }

            return $"{reason} — you dropped {itemsLost} item(s) from your haul.";
        }
    }
}
