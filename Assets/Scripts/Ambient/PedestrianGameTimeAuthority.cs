using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>Resolves in-game hour/minute from <see cref="GameClock"/> (HUD) with <see cref="TimeSystem"/> fallback.</summary>
    public static class PedestrianGameTimeAuthority
    {
        public static bool TryGetTime(out int hour, out int minute)
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                hour = clock.Hour;
                minute = clock.Minute;
                return true;
            }

            TimeSystem legacy = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            if (legacy != null)
            {
                hour = legacy.CurrentHour;
                minute = 0;
                return true;
            }

            hour = 0;
            minute = 0;
            return false;
        }
    }
}
