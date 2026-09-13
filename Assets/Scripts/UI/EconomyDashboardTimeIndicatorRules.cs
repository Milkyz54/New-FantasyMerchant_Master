using FantasyMerchant.Environment;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardTimeIndicatorRules
    {
        public static string FormatHeaderTime(DayNightSystem dayNight)
        {
            string label = DayNightHudLabelRules.FormatLine(dayNight);
            if (dayNight == null)
            {
                return label;
            }

            if (dayNight.IsNight)
            {
                return $"Night · {label}";
            }

            return $"Day · {label}";
        }
    }
}
