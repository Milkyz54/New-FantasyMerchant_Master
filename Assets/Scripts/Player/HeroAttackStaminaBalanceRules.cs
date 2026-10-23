namespace FantasyMerchant.Player
{
    /// <summary>
    /// Recommended attack stamina cost — applied at runtime if still on the legacy value, the same way
    /// <see cref="HeroVitalsBalanceRules"/> raises legacy 100/100 vitals.
    /// The cost is serialized into all 21 scenes, so changing the C# default alone would have no effect;
    /// Unity restores the stored 5 every time a scene loads.
    /// Landing a hit costs very little now: stamina is meant to measure a long trip into the dungeon, not
    /// to end a fight after twenty swings. Depth is still limited by not being able to sit and rest down
    /// there — only carried food and rest spots refill the bar.
    /// </summary>
    public static class HeroAttackStaminaBalanceRules
    {
        /// <summary>The value stored in every scene file.</summary>
        public const float LegacyAttackStaminaCost = 5f;

        public const float RecommendedAttackStaminaCost = 1f;

        /// <summary>
        /// Only replaces the legacy value, so a cost deliberately tuned elsewhere is left alone.
        /// </summary>
        public static bool ShouldApplyRecommended(float currentCost)
        {
            return UnityEngine.Mathf.Approximately(currentCost, LegacyAttackStaminaCost);
        }

        /// <summary>How many landed hits a bar allows — the trip length the player plans around.</summary>
        public static int HitsAffordable(float stamina, float costPerHit)
        {
            if (costPerHit <= 0f)
            {
                return 0;
            }

            return (int)(stamina / costPerHit);
        }
    }
}
