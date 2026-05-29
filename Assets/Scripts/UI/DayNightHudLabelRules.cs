using FantasyMerchant.Environment;

namespace FantasyMerchant.UI
{
    /// <summary>HUD label text for <see cref="DayNightSystem"/> (GameClock-driven).</summary>
    public static class DayNightHudLabelRules
    {
        public static string FormatLine(DayNightSystem dayNight)
        {
            if (dayNight == null)
            {
                return "-- Day/Night";
            }

            if (dayNight.IsMidnight)
            {
                return "Night · Midnight";
            }

            if (dayNight.IsNight)
            {
                return "Night";
            }

            if (dayNight.IsDawn)
            {
                return "Dawn";
            }

            if (dayNight.IsPeak)
            {
                return "Day · Peak";
            }

            return "Day";
        }
    }
}
