using FantasyMerchant.Environment;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// UI design §19.2 "ฝนตกหนัก → ฝนตกหนักแบบนี้... กัปปะอาจออกมา". The lines sit in HeroSpeechPool.json under
    /// trigger <see cref="TriggerId"/> since §P5-A, but nothing ever asked for them. Owner 2026-12-21: once a
    /// day, the first time the hero is outdoors on a HeavyRain day.
    /// </summary>
    public static class HeroSpeechHeavyRainRules
    {
        public const string TriggerId = "heavyRain";

        /// <summary>Seconds outdoors before the hero speaks, so the bubble is not lost while a scene finishes loading.</summary>
        public const float SettleSeconds = 1.5f;

        public static bool ShouldSpeak(
            WeatherType weather,
            bool outdoor,
            int dayIndex,
            int lastSpokenDayIndex,
            float secondsOutdoors)
        {
            return weather == WeatherType.HeavyRain
                && outdoor
                && dayIndex != lastSpokenDayIndex
                && secondsOutdoors >= SettleSeconds;
        }
    }
}
