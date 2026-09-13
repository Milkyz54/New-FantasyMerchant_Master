using FantasyMerchant.City;
using FantasyMerchant.Environment;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — pure rules for world-event notification copy, style, and carbon crisis band.</summary>
    public static class WorldEventNotificationRules
    {
        public const int CarbonCrisisFallbackMinInclusive = 101;

        public static bool TryMapNightEvent(NightEventType nightEvent, out WorldEventNotificationType type)
        {
            switch (nightEvent)
            {
                case NightEventType.BloodMoon:
                    type = WorldEventNotificationType.BloodMoon;
                    return true;
                case NightEventType.NightFestival:
                    type = WorldEventNotificationType.Festival;
                    return true;
                default:
                    type = default;
                    return false;
            }
        }

        public static bool IsCarbonCrisis(int netCarbon)
        {
            BuildingRulesRootJson rules = BuildingDataCatalog.Rules;
            if (rules?.carbonBands == null)
            {
                return netCarbon >= CarbonCrisisFallbackMinInclusive;
            }

            for (int i = 0; i < rules.carbonBands.Length; i++)
            {
                CarbonBandJson band = rules.carbonBands[i];
                if (band == null || string.IsNullOrEmpty(band.label))
                {
                    continue;
                }

                if (band.label.IndexOf("Crisis", System.StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                if (netCarbon >= band.minInclusive && netCarbon <= band.maxInclusive)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool RequiresWarningIcon(WorldEventNotificationType type)
        {
            return type == WorldEventNotificationType.CarbonCrisis;
        }

        public static ToastQueueStyle ResolveToastStyle(WorldEventNotificationType type)
        {
            return type switch
            {
                WorldEventNotificationType.CarbonCrisis => ToastQueueStyle.Failure,
                WorldEventNotificationType.BloodMoon => ToastQueueStyle.Neutral,
                WorldEventNotificationType.KappaAppearance => ToastQueueStyle.Neutral,
                WorldEventNotificationType.Festival => ToastQueueStyle.Success,
                _ => ToastQueueStyle.Neutral
            };
        }

        public static ToastQueuePriority ResolvePriority(WorldEventNotificationType type)
        {
            return type == WorldEventNotificationType.CarbonCrisis
                ? ToastQueuePriority.P1_High
                : ToastQueuePriority.P2_Medium;
        }

        public static float ResolveDurationSeconds(WorldEventNotificationType type)
        {
            return type == WorldEventNotificationType.CarbonCrisis ? 5f : 4f;
        }

        public static string FormatMessage(WorldEventNotificationType type, int contextValue = 0)
        {
            switch (type)
            {
                case WorldEventNotificationType.BloodMoon:
                    return "\U0001F311 Blood Moon tonight! \u26A0\uFE0F Monsters +30% Stats \u00B7 \U0001F48E Drop \u00D71.5";
                case WorldEventNotificationType.KappaAppearance:
                    return "\U0001F952 Kappa appeared in the forest! \U0001F4A1 Bring a cucumber \u2014 ATK +50%!";
                case WorldEventNotificationType.Festival:
                    return "\U0001F389 Night Festival! Tourists +50 \u00B7 Tourism \u00D72";
                case WorldEventNotificationType.CarbonCrisis:
                    return $"\U0001F534 Crisis! Pollution over the limit! \u26A0\uFE0F Net Carbon: {contextValue}";
                default:
                    return string.Empty;
            }
        }
    }
}
