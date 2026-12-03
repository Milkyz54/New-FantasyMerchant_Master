#if UNITY_EDITOR
using FantasyMerchant.Environment;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §C07 — force a weather in Play Mode so §20.6 can actually be felt (Editor only).
    /// Weather is rolled per day, so without this the storm multiplier is untestable by hand.
    /// WeatherSystem already ships context-menu entries for Rainy and Heavy Rain; the interesting
    /// ones for C07 are Storm (x0.85 speed, x1.20 stamina) and Freezing, which had none.
    /// </summary>
    public static class WeatherManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/C07 Weather/";

        [MenuItem(Root + "Sunny (x1.00)", false, 2100)]
        private static void ForceSunny() => Force(WeatherType.Sunny);

        [MenuItem(Root + "Rainy (x0.97)", false, 2101)]
        private static void ForceRainy() => Force(WeatherType.Rainy);

        [MenuItem(Root + "Scorching (x0.95 / stamina x1.20)", false, 2102)]
        private static void ForceScorching() => Force(WeatherType.Scorching);

        [MenuItem(Root + "Heavy Rain (x0.92 / stamina x1.10)", false, 2103)]
        private static void ForceHeavyRain() => Force(WeatherType.HeavyRain);

        [MenuItem(Root + "Freezing (x0.90 / stamina x1.15)", false, 2104)]
        private static void ForceFreezing() => Force(WeatherType.Freezing);

        [MenuItem(Root + "Storm (x0.85 / stamina x1.20)", false, 2105)]
        private static void ForceStorm() => Force(WeatherType.Storm);

        private static void Force(WeatherType type)
        {
            if (!Application.isPlaying)
            {
                EditorUtility.DisplayDialog(
                    "C07 Weather Test",
                    "Enter Play Mode first, then run this menu again.",
                    "OK");
                return;
            }

            WeatherSystem.DebugForceWeatherGlobally(type);
            Debug.Log($"[C07] Weather forced to {type}. Walk outdoors on Main / ForestZone / LakeZone to feel it; " +
                      "indoors, in a shop, in the dungeon and inside the house it stays at 1.0.");
        }
    }
}
#endif
