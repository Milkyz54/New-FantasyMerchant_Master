using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — gradual opening 05:00–08:00 and departure 17:00–21:30.</summary>
    public static class PedestrianEveningDepartRules
    {
        public const int DepartStartHour = 17;
        public const int DepartDoneHour = 19;
        public const int ClearByHour = 21;
        public const int ClearByMinute = 30;

        public static int ResolveTargetCount(int baseCount, int hour, int minute)
        {
            if (baseCount <= 0)
            {
                return 0;
            }

            hour = Mathf.Clamp(hour, 0, 23);
            minute = Mathf.Clamp(minute, 0, 59);
            int dayCount = PedestrianDayNightMultiplier.ScalePedestrianCount(baseCount);
            int nightCount = Mathf.Max(1, Mathf.RoundToInt(baseCount * 0.2f));
            int totalMinutes = hour * 60 + minute;
            int clearByMinutes = ClearByHour * 60 + ClearByMinute;

            if (totalMinutes >= clearByMinutes || hour < 5)
            {
                return 0;
            }

            if (hour < 8)
            {
                float fraction = (totalMinutes - 300) / 180f;
                return Mathf.RoundToInt(dayCount * fraction);
            }

            if (hour >= DepartDoneHour)
            {
                float remaining = (clearByMinutes - totalMinutes) / (float)(clearByMinutes - DepartDoneHour * 60);
                return Mathf.Max(1, Mathf.RoundToInt(nightCount * remaining));
            }

            if (hour >= DepartStartHour)
            {
                float progress = (totalMinutes - DepartStartHour * 60) / 120f;
                return Mathf.RoundToInt(Mathf.Lerp(Mathf.Max(nightCount, dayCount - 1), nightCount, progress));
            }

            return dayCount;
        }
    }
}
