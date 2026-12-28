using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>The hour, the sky and the danger of this moment, taken from the systems that keep them.</summary>
    public static class SeaNow
    {
        public const string Scene = "OpenSea";
        private static GameClock clock;
        private static BossRaidManager raid;
        private static float nextClock, nextRaid;

        public static float Hour
        {
            get
            {
                if (!clock && Time.unscaledTime >= nextClock)
                {
                    clock = Object.FindFirstObjectByType<GameClock>();
                    nextClock = Time.unscaledTime + 1f;
                }
                return clock ? clock.Hour + clock.Minute / 60f : 12f;
            }
        }

        public static SkyKind Sky => WeatherSkyRules.Today(DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance));

        public static bool Winter
        {
            get
            {
                var seasons = DailyCycleEnvironmentResolver.ResolveSeasonSystem(DailyCycleSystem.Instance);
                return seasons && seasons.CurrentSeason == SeasonType.Winter;
            }
        }

        /// <summary>A boss is on its way to the town or in it.</summary>
        public static bool Danger
        {
            get
            {
                if (!raid && Time.unscaledTime >= nextRaid)
                {
                    raid = Object.FindFirstObjectByType<BossRaidManager>();
                    nextRaid = Time.unscaledTime + 1f;
                }
                return raid && raid.State is BossRaidManager.RaidState.Warning or BossRaidManager.RaidState.Active;
            }
        }

        /// <summary>The boat casts off, sails out or goes home, or the sun goes down over the rail: Esc and the other keys are the scene's.</summary>
        public static bool Telling => SeaSunset.IsOpen || SeaDock.CastingOff || SeaVoyage.Live && SeaVoyage.Live.Telling;

        /// <summary>Nothing lies over the world, so its keys are the player's.</summary>
        public static bool Free => !MenuPause.GameStandsStill && !SceneCurtain.Covers && !SeaTalk.IsOpen && !SeaBoardingPanel.IsOpen &&
            !OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && !ErrorModalController.IsVisible;
    }
}
