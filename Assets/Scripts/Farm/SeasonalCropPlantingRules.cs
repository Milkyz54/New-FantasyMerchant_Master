using System;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>§6.2 / §4.2 / §7 — seasonal planting gates (SeasonSystem_FarmAndCraft.md).</summary>
    public static class SeasonalCropPlantingRules
    {
        public const string MagicFruitCropId = "MagicFruit";

        public static bool TryGetDenialMessage(
            string cropId,
            DailyCycleSystem dailyCycle,
            string cropDisplayName,
            out string message)
        {
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out WeatherType weather);
            string seasonSpec = ResolveSeasonSpec(cropId);
            return TryGetDenialMessage(cropId, seasonSpec, season, weather, cropDisplayName, out message);
        }

        public static bool TryGetDenialMessage(
            string cropId,
            string seasonSpec,
            SeasonType season,
            WeatherType weather,
            string cropDisplayName,
            out string message)
        {
            message = null;
            if (string.IsNullOrWhiteSpace(cropId))
            {
                return false;
            }

            string name = string.IsNullOrWhiteSpace(cropDisplayName) ? cropId.Trim() : cropDisplayName.Trim();
            string spec = string.IsNullOrWhiteSpace(seasonSpec) ? "Any" : seasonSpec.Trim();

            if (IsCrop(cropId, MagicFruitCropId))
            {
                if (season != SeasonType.Summer)
                {
                    message = $"{name} cannot grow in this season.";
                    return true;
                }

                if (weather != WeatherType.Sunny)
                {
                    message = $"{name} can only be planted on sunny days.";
                    return true;
                }

                if (MagicFruitDailyPlantLimit.IsLimitReached())
                {
                    message = $"{name}: only {MagicFruitDailyPlantLimit.MaxPerDay} can be planted per day.";
                    return true;
                }

                return false;
            }

            if (!IsSeasonAllowed(spec, season))
            {
                message = season == SeasonType.Winter
                    ? $"{name} cannot grow in winter."
                    : $"{name} cannot be planted this season.";
                return true;
            }

            return false;
        }

        private static string ResolveSeasonSpec(string cropId)
        {
            CropCatalog.EnsureLoaded();
            if (CropCatalog.TryGetByCropId(cropId, out CropDefinition def))
            {
                return def.SeasonSpec;
            }

            return "Any";
        }

        private static bool IsSeasonAllowed(string seasonSpec, SeasonType season)
        {
            if (seasonSpec.Equals("Any", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string token = season switch
            {
                SeasonType.Summer => "Summer",
                SeasonType.Rainy => "Rainy",
                SeasonType.Winter => "Winter",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            string[] parts = seasonSpec.Split('|');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Trim().Equals(token, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCrop(string cropId, string expected) =>
            string.Equals(cropId?.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }
}
