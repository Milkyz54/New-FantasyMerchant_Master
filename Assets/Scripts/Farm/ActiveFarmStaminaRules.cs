namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Stamina cost for the farm actions the hero performs by walking to a <see cref="WorldFarmTile"/>
    /// and pressing E. Pure rule, no Unity state.
    /// The old <see cref="FarmSystem"/> path (FarmPanel / FarmInteraction) has charged stamina since
    /// the start, but that path is not the one the game runs: planting, watering and harvesting all
    /// go through WorldFarmTile.Interact, which never charged anything. Same shape of gap as the
    /// dungeon monster count, where the CSV was read and then thrown away.
    /// </summary>
    public static class ActiveFarmStaminaRules
    {
        /// <summary>Action names as StaminaCost.csv spells them.</summary>
        public const string Plant = "Plant";
        public const string Water = "Water";
        public const string Harvest = "Harvest";

        /// <summary>Used when StaminaCost.csv has no row for the action, matching FarmSystem.</summary>
        public const float FallbackCost = 1f;

        /// <summary>
        /// Same order as FarmSystem.GetActionCost: the table value (or the fallback when the table
        /// has nothing useful), then the active hero's resource-cost trait, then the weather.
        /// Never negative, so a bad multiplier cannot hand back free work.
        /// </summary>
        public static float ResolveCost(float tableCost, float heroMultiplier, float weatherMultiplier)
        {
            float baseCost = tableCost > 0f ? tableCost : FallbackCost;
            float scaled = baseCost * heroMultiplier * weatherMultiplier;
            return scaled > 0f ? scaled : 0f;
        }
    }
}
