#if UNITY_EDITOR
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor Play Mode: force Heavy Rain / advance day for Phase 5 fungus smoke tests.
    /// Does not ship in player builds.
    /// </summary>
    internal sealed class WeatherFungusDebugHotkey : MonoBehaviour
    {
        // Mac: F10–F12 are volume keys — use Shift+letter instead (or Fn+F10 on external keyboard).
        [SerializeField] private KeyCode forceHeavyRainKey = KeyCode.H;
        [SerializeField] private KeyCode advanceDayKey = KeyCode.N;
        [SerializeField] private KeyCode jumpRainySeasonKey = KeyCode.R;
        [SerializeField] private KeyCode forceFungusKey = KeyCode.F;
        [SerializeField] private KeyCode forceWildMushroomKey = KeyCode.M;
        [SerializeField] private KeyCode jumpWinterSeasonKey = KeyCode.W;
        [SerializeField] private KeyCode forceWinterSpawnKey = KeyCode.Y;
        private const int RainySeasonStartCompletedDayTicks = 40;
        private const int WinterSeasonStartCompletedDayTicks = 80;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<WeatherFungusDebugHotkey>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(WeatherFungusDebugHotkey));
            DontDestroyOnLoad(go);
            go.AddComponent<WeatherFungusDebugHotkey>();
        }

        private void Start()
        {
            Debug.Log(
                "[WeatherFungusDebugHotkey] Shift+R = Rainy. Shift+W = Winter (day 81). Shift+H = Heavy Rain. " +
                "Shift+N = next day. Shift+F = fungus. Shift+M = wild mushrooms. Shift+Y = winter forest spawns.");
        }

        private void Update()
        {
            if (IsShiftHotkeyDown(forceHeavyRainKey))
            {
                WeatherSystem.DebugForceWeatherGlobally(WeatherType.HeavyRain);
                Debug.Log("[WeatherFungusDebugHotkey] Heavy Rain set — press Shift+N once for fungus morning check.");
            }

            if (IsShiftHotkeyDown(advanceDayKey))
            {
                DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                    FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
                if (cycle == null)
                {
                    Debug.LogWarning("[WeatherFungusDebugHotkey] No DailyCycleSystem — cannot advance day.");
                    return;
                }

                cycle.AdvanceDay();
                Debug.Log("[WeatherFungusDebugHotkey] Advanced one day (OnDayAdvanced fired).");
            }

            if (IsShiftHotkeyDown(jumpRainySeasonKey))
            {
                DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                    FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
                if (cycle == null)
                {
                    Debug.LogWarning("[WeatherFungusDebugHotkey] No DailyCycleSystem — cannot jump season.");
                    return;
                }

                cycle.ApplyLoadedTotalDaysElapsed(RainySeasonStartCompletedDayTicks);
                WeatherSystem.DebugForceWeatherGlobally(WeatherType.HeavyRain);
                Debug.Log("[WeatherFungusDebugHotkey] Jumped to Rainy season (day 41) + Heavy Rain.");
            }

            if (IsShiftHotkeyDown(forceFungusKey))
            {
                FarmPlotWorldInteract[] plots = FindObjectsByType<FarmPlotWorldInteract>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
                int forced = 0;
                for (int i = 0; i < plots.Length; i++)
                {
                    if (plots[i] == null)
                    {
                        continue;
                    }

                    plots[i].DebugForceFungusInitial();
                    if (plots[i].HasActiveFungus)
                    {
                        forced++;
                    }
                }

                Debug.Log($"[WeatherFungusDebugHotkey] Forced fungus on {forced} planted plot(s). Look for orange square on crop.");
            }

            if (IsShiftHotkeyDown(forceWildMushroomKey))
            {
                WildMushroomSpawnCoordinator.DebugForceSpawnRound();
                Debug.Log("[WeatherFungusDebugHotkey] Wild mushroom spawn round forced. Visit ForestZone to see mushrooms.");
            }

            if (IsShiftHotkeyDown(jumpWinterSeasonKey))
            {
                DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                    FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
                if (cycle == null)
                {
                    Debug.LogWarning("[WeatherFungusDebugHotkey] No DailyCycleSystem — cannot jump season.");
                    return;
                }

                cycle.ApplyLoadedTotalDaysElapsed(WinterSeasonStartCompletedDayTicks);
                WeatherSystem.DebugForceWeatherGlobally(WeatherType.Freezing);
                Debug.Log("[WeatherFungusDebugHotkey] Jumped to Winter season (day 81) + Freezing weather.");
            }

            if (IsShiftHotkeyDown(forceWinterSpawnKey))
            {
                WinterForestSpawnCoordinator.DebugForceSpawnRound();
                Debug.Log("[WeatherFungusDebugHotkey] Winter forest spawn forced. Visit ForestZone.");
            }
        }

        private static bool IsShiftHotkeyDown(KeyCode letter)
        {
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            return shift && Input.GetKeyDown(letter);
        }
    }
}
#endif
