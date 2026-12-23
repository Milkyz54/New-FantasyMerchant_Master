using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Charges stamina for the farm actions driven from <see cref="WorldFarmTile"/>.
    /// Semantics copied from FarmSystem.TrySpendStamina so both paths behave alike: refuse the
    /// action when there is not enough, say so when the bar is empty, and stay out of the way when
    /// no PlayerStats exists (synthetic test scenes), rather than blocking the action.
    /// </summary>
    public static class ActiveFarmStaminaBridge
    {
        private static StaminaCostTable cachedTable;
        private static HeroRosterSystem cachedRoster;

        /// <summary>Statics outlive a play session while domain reload is off, so a kept reference
        /// would point at a destroyed object on the next run.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            cachedTable = null;
            cachedRoster = null;
        }

        /// <summary>True when the action may go ahead. Shows the depleted toast when it may not.</summary>
        public static bool CanAfford(string action) => HasFor(ResolveCost(action));

        /// <summary>The same for a cost that comes from another table; hero and weather change it in the same way.</summary>
        public static bool CanAfford(float tableCost) => HasFor(tableCost > 0f ? Scale(tableCost) : 0f);

        private static bool HasFor(float cost)
        {
            if (cost <= 0f)
            {
                return true;
            }

            PlayerStats stats = ResolveStats();
            if (stats == null)
            {
                return true;
            }

            if (stats.HasStamina(cost))
            {
                return true;
            }

            if (stats.CurrentStamina <= 0f)
            {
                ErrorToastBridge.ShowStaminaDepleted();
            }

            return false;
        }

        /// <summary>Called only after the action actually succeeded, so a refused plant is free.</summary>
        public static void SpendAfterSuccess(string action) => Take(ResolveCost(action));

        public static void Spend(float tableCost) => Take(tableCost > 0f ? Scale(tableCost) : 0f);

        private static void Take(float cost)
        {
            if (cost <= 0f)
            {
                return;
            }

            PlayerStats stats = ResolveStats();
            if (stats != null)
            {
                stats.SpendStamina(cost);
            }
        }

        public static float ResolveCost(string action)
        {
            StaminaCostTable table = ResolveTable();
            return Scale(table != null ? table.GetCost(action) : 0f);
        }

        private static float Scale(float tableCost)
        {
            HeroRosterSystem roster = ResolveRoster();
            float heroMultiplier = roster != null ? roster.GetActiveHeroResourceCostMultiplier() : 1f;
            return ActiveFarmStaminaRules.ResolveCost(
                tableCost,
                heroMultiplier,
                WeatherOutdoorEffectBridge.GetStaminaMultiplier());
        }

        private static PlayerStats ResolveStats()
        {
            return PlayerStats.Instance
                ?? Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
        }

        private static StaminaCostTable ResolveTable()
        {
            if (cachedTable == null)
            {
                cachedTable = Object.FindFirstObjectByType<StaminaCostTable>(FindObjectsInactive.Include);
            }

            return cachedTable;
        }

        private static HeroRosterSystem ResolveRoster()
        {
            if (cachedRoster == null)
            {
                cachedRoster = Object.FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            }

            return cachedRoster;
        }
    }
}
