using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;

namespace FantasyMerchant.House
{
    /// <summary>
    /// What the TV says about today's weather. It used to read "Town market mood: 1.15x (season + weather)",
    /// a number no price ever used: plan §4.1 has no weather step in the price. Owner 2026-12-21: say what the
    /// weather really does. Every figure here is read from the rule that applies it, so the TV cannot drift.
    /// </summary>
    public static class TVWeatherNewsRules
    {
        public static string WeatherLine(WeatherType weather)
        {
            return "Weather today: " + WeatherHudLabelRules.Format(weather) + ".";
        }

        /// <summary>The same words as the corner display uses for today's sky.</summary>
        public static string WeatherLine(SkyKind sky)
        {
            return "Weather today: " + WeatherHudLabelRules.Format(sky) + ".";
        }

        public static string EffectsLine(WeatherType weather, SeasonType season)
        {
            var parts = new List<string>();

            float walk = WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather, true);
            float stamina = WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(weather, true);
            var outdoors = new List<string>();
            if (walk < 0.999f || walk > 1.001f)
            {
                outdoors.Add("walking x" + walk.ToString("0.00"));
            }

            if (stamina < 0.999f || stamina > 1.001f)
            {
                outdoors.Add("farm work stamina x" + stamina.ToString("0.00"));
            }

            parts.Add(outdoors.Count == 0
                ? "Outdoors: no weather effects."
                : "Outdoors: " + string.Join(", ", outdoors) + ".");

            if (SeasonalWateringRules.WeatherAutoWaters(weather))
            {
                parts.Add("The rain waters your crops.");
            }

            if (SeasonalWateringRules.WateringCanChargeCost(weather) > 1)
            {
                parts.Add("Watering uses " + SeasonalWateringRules.WateringCanChargeCost(weather) + " can charges.");
            }

            if (season == SeasonType.Summer && weather == WeatherType.Sunny)
            {
                parts.Add("Magic Fruit can be planted today.");
            }

            if (KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(weather))
            {
                parts.Add("The Kappa may appear in the forest tonight.");
            }

            if (SeasonalFungusRules.IsRainySeasonFungusContext(season) && SeasonalFungusRules.WasHeavyRainDay(weather))
            {
                parts.Add("Crops may catch fungus tomorrow: Fungicide at the " + WorldFarmTileFungusRules.FungicideShopText() + ".");
                parts.Add("Heavy rain favors golden mushrooms in new forest spawns.");          // Mac 2026-12-21 forest tip
            }

            if (season == SeasonType.Winter && weather == WeatherType.Freezing)
            {
                parts.Add("Freezing weather favors ice fish in new forest spawns.");           // Mac 2026-12-21 forest tip
            }

            return string.Join(" ", parts);
        }
    }
}
