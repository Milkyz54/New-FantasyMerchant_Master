namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// §A1 — stamina gate for entering the dungeon. StaminaCost.csv has carried a Dungeon=30 row from the
    /// start, but nothing ever read it: the only consumer of that table is FarmSystem, and it only asks
    /// for Plant / Water / Harvest. With no gate, no meaningful death cost and no penalty for missing
    /// midnight, a run cost the player nothing and could be repeated forever — so no decision was ever
    /// made at the gate.
    /// Charging on entry also revives a chain that is already written but dead: city buildings grant
    /// hourly stamina regen (<c>CityBuffManager.ApplyStaminaRegenHourly</c>), which only means something
    /// once stamina limits how often the player can run.
    /// </summary>
    public static class DungeonEntryStaminaRules
    {
        /// <summary>Row key in <c>Data/StaminaCost.csv</c>.</summary>
        public const string DungeonAction = "Dungeon";

        /// <summary>
        /// Used when the table is absent or not initialised yet — the scene component is set up by
        /// FarmSystem, which may not have run. Matches the value the CSV has always carried, so the gate
        /// behaves the same either way instead of silently disappearing.
        /// </summary>
        public const float DefaultEntryCost = 30f;

        public static float ResolveEntryCost(float tableCost)
        {
            return tableCost > 0f ? tableCost : DefaultEntryCost;
        }

        public static bool CanAfford(float currentStamina, float entryCost)
        {
            return currentStamina >= entryCost;
        }

        /// <summary>How many runs a full stamina bar allows — the per-day budget the player plans around.</summary>
        public static int RunsAffordable(float maxStamina, float entryCost)
        {
            if (entryCost <= 0f)
            {
                return 0;
            }

            return (int)(maxStamina / entryCost);
        }
    }
}
