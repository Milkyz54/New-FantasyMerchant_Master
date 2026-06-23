using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-C — HUD uses <see cref="GameClock"/>; economy hooks must match (fallback <see cref="TimeSystem"/>).</summary>
    public static class Am007NightIncomeGameTimeResolveRules
    {
        public static bool TryGetHour(out int hour)
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                hour = clock.Hour;
                return true;
            }

            TimeSystem legacy = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            if (legacy != null)
            {
                hour = legacy.CurrentHour;
                return true;
            }

            hour = 12;
            return false;
        }
    }
}
