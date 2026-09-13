using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — gradual evening depart 17:00–19:00 (walk home before night count).</summary>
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
            int nightCount = Mathf.Max(1, Mathf.RoundToInt(baseCount * 0.2f));
            int dayCount = Mathf.Max(1, Mathf.RoundToInt(baseCount * 1f));
            int totalMinutes = hour * 60 + minute;
            int clearByMinutes = ClearByHour * 60 + ClearByMinute;

            if (totalMinutes >= clearByMinutes || hour < 5)
            {
                return 0;
            }

            if (hour >= DepartDoneHour)
            {
                float elapsed = totalMinutes - DepartDoneHour * 60;
                float window = clearByMinutes - DepartDoneHour * 60;
                float progress = Mathf.Clamp01(elapsed / window);
                return Mathf.Max(0, Mathf.RoundToInt(Mathf.Lerp(nightCount, 0, progress)));
            }

            if (hour >= DepartStartHour)
            {
                float windowHours = DepartDoneHour - DepartStartHour;
                float elapsed = (hour - DepartStartHour) + minute / 60f;
                float progress = Mathf.Clamp01(elapsed / windowHours);
                if (hour == DepartStartHour && minute == 0)
                {
                    progress = Mathf.Max(progress, 1f / 6f);
                }

                return Mathf.Max(nightCount, Mathf.RoundToInt(Mathf.Lerp(dayCount, nightCount, progress)));
            }

            return PedestrianDayNightMultiplier.ScalePedestrianCount(baseCount);
        }
    }
}
