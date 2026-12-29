using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Resolves day/night + night-event combat modifiers for dungeon.</summary>
    public static class DungeonDayNightCombatAuthority
    {
        public static DayNightSystem ResolveDayNightSystem()
        {
            return SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
        }

        public static NightEventSystem ResolveNightEventSystem()
        {
            DayNightSystem dayNight = ResolveDayNightSystem();
            if (dayNight != null)
            {
                NightEventSystem onHost = dayNight.GetComponent<NightEventSystem>();
                if (onHost != null)
                {
                    return onHost;
                }
            }

            return Object.FindFirstObjectByType<NightEventSystem>(FindObjectsInactive.Include);
        }

        public static float GetDayNightDungeonScale(DayNightSystem dayNight = null)
        {
            dayNight ??= ResolveDayNightSystem();
            return dayNight != null
                ? dayNight.GetMultiplier(DayNightMultiplierType.Dungeon)
                : 1f;
        }

        public static float GetNightEventStatScale(NightEventSystem events = null)
        {
            events ??= ResolveNightEventSystem();
            return events != null ? events.GetDungeonStatMultiplier() : NightEventSystem.DungeonScale(false,false);
        }

        public static float GetNightEventDropScale(NightEventSystem events = null)
        {
            events ??= ResolveNightEventSystem();
            return events != null ? events.GetDropMultiplier() : NightEventSystem.DungeonScale(false,true);
        }
    }
}
