#if UNITY_EDITOR
using System;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §PAWPRINT (Editor, Play Mode only). The boat to Pawprint Harbor waits for mist and for the first question of the ledger; these go straight there.
    /// They change the running game and what it saves, so take a game that may be thrown away.
    /// </summary>
    public static class PawManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/Pawprint Harbor/";

        [MenuItem(Root + "Prints On The Pier This Morning", false, 2700)]
        private static void Prints()
        {
            if (!Playing()) return;
            SeaSaveBridge.Now.paw = new PawLog { unlocked = true };
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Foggy);
            Clock(8);
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", PawPier.FirstPlank - WorldBodies.HeroFeet);
        }

        [MenuItem(Root + "The Square In The Afternoon", false, 2710)]
        private static void Afternoon() => Town(16, PawMap.Arrival);

        [MenuItem(Root + "The Square At Dusk", false, 2711)]
        private static void Dusk() => Town(18, PawMap.Arrival);

        [MenuItem(Root + "The Square At Night", false, 2712)]
        private static void Night() => Town(21, PawMap.Arrival);

        [MenuItem(Root + "Beside The Ferris Wheel", false, 2713)]
        private static void Wheel() => Town(19, PawMap.Wheel + new Vector2(.2f, -1.2f));

        [MenuItem(Root + "Beside The Carousel", false, 2714)]
        private static void Carousel() => Town(19, PawMap.Carousel + new Vector2(0f, -2.4f));

        [MenuItem(Root + "Before The Stage", false, 2715)]
        private static void Stage() => Town(19, PawMap.Plaza);

        [MenuItem(Root + "The Shows/The Tail Dance", false, 2740)]
        private static void ShowDance() => Show(PawAct.Dance);

        [MenuItem(Root + "The Shows/Somersaults", false, 2741)]
        private static void ShowSomersaults() => Show(PawAct.Somersaults);

        [MenuItem(Root + "The Shows/Jig And The Lyre", false, 2742)]
        private static void ShowLyre() => Show(PawAct.Lyre);

        [MenuItem(Root + "The Shows/The Flying Sweets", false, 2743)]
        private static void ShowSweets() => Show(PawAct.Sweets);

        [MenuItem(Root + "The Shows/The Kitten Choir", false, 2744)]
        private static void ShowChoir() => Show(PawAct.Choir);

        [MenuItem(Root + "The Shows/The Two Jars", false, 2745)]
        private static void ShowJars() => Show(PawAct.Jars);

        [MenuItem(Root + "The Shows/The Cat Who Wanted The Moon", false, 2746)]
        private static void ShowShadows() => Show(PawAct.Shadows);

        [MenuItem(Root + "Story/Part 1, The Bells", false, 2720)]
        private static void One() => Tale(1);

        [MenuItem(Root + "Story/Part 2", false, 2721)]
        private static void Two() => Tale(2);

        [MenuItem(Root + "Story/Part 3", false, 2722)]
        private static void Three() => Tale(3);

        [MenuItem(Root + "Story/Part 4", false, 2723)]
        private static void Four() => Tale(4);

        [MenuItem(Root + "Story/Part 5", false, 2724)]
        private static void Five() => Tale(5);

        [MenuItem(Root + "Told Scenes/The Prints", false, 2730)]
        private static void TellPrints() => Tell(PawScenes.Prints);

        [MenuItem(Root + "Told Scenes/The Harbor Comes In Sight", false, 2731)]
        private static void TellSight() => Tell(PawScenes.Sight);

        [MenuItem(Root + "Told Scenes/The Bells", false, 2732)]
        private static void TellBells() => Tell(PawScenes.Bells);

        [MenuItem(Root + "Told Scenes/The Stamp", false, 2733)]
        private static void TellStamp() => Tell(PawScenes.Stamp);

        [MenuItem(Root + "Told Scenes/The Names", false, 2734)]
        private static void TellNames() => Tell(PawScenes.Names);

        /// <summary>The next evening on which this is on.</summary>
        private static void Show(PawAct act)
        {
            if (!Playing()) return;
            for (int i = 0; i < PawShow.Evenings && PawShow.ActOf(SeaSaveBridge.Day, PawAir.Plain) != act; i++) DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(DailyCycleSystem.Instance.TotalDaysElapsed + 1);
            Town(19, PawMap.Plaza + new Vector2(0f, -1.7f));
        }

        private static void Tell(string scene)
        {
            if (Playing()) PearlStage.Show(scene, null);
        }

        private static void Tale(int chapter) => Town(18, PawMap.Arrival, log =>
        {
            (log.chapter, log.at, log.crossingsDone) = (chapter, "", Mathf.Max(chapter, log.crossingsDone));
            log.chapterCrossing = log.crossingsDone - 1;
        });

        private static void Town(int hour, Vector2 feet, Action<PawLog> more = null)
        {
            if (!Playing()) return;
            var log = SeaSaveBridge.Now.Paw;
            (log.unlocked, log.firstRideUsed, log.inside, log.crossing, log.day) = (true, true, true, CrossingState.AtHarbor, SeaSaveBridge.Day);
            (log.chapter, log.crossingsDone, log.tokens) = (Mathf.Max(1, log.chapter), Mathf.Max(1, log.crossingsDone), Mathf.Max(40, log.tokens));
            log.Set(PawSeen.Arrived);
            more?.Invoke(log);
            Clock(hour);
            ZoneSceneTeleport.LoadSceneWithSpawn(PawHarbor.Scene, feet - WorldBodies.HeroFeet);
        }

        private static void Clock(int hour)
        {
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, 0, clock.Day, clock.Month, clock.Year);
        }

        private static bool Playing()
        {
            if (Application.isPlaying) return true;
            Debug.LogWarning("[Pawprint Harbor] Press Play and begin a game first.");
            return false;
        }
    }
}
#endif
