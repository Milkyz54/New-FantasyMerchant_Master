#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>A short voyage with open ears: sails, way, about, anchor, dusk, and the boat being left.</summary>
    public sealed class OpenSeaSoundsPlayModeTests
    {
        private const int Elapsed = 13;
        private readonly List<string> heard = new();
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;

        private void Hear(string id) => heard.Add(id);

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        private static void Hour(int hour)
        {
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, 0, clock.Day, clock.Month, clock.Year);
        }

        private static IEnumerator Until(Func<bool> done, string what, float patience = 30f)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, "waited for " + what);
                yield return null;
            }
        }

        private IEnumerator AtSea()
        {
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            Quiet();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
            save = Object.FindFirstObjectByType<SaveSystem>();
            original = save.CaptureCurrentState();
            save.ApplySaveFile(new GameSaveFile { currentDay = Elapsed + 1, totalGameDaysElapsed = Elapsed, gold = 1000 });
            Quiet();
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(Elapsed);
            sky = Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather;
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Sunny);
            Hour(10);
            var log = SeaSaveBridge.Now;
            while (!log.Comes(SeaSaveBridge.Day)) log.seed++;
            Assert.IsTrue(log.Board(SeaSaveBridge.Day, 10, fare => Object.FindFirstObjectByType<LedgerSystem>().TryRecordExpense("Boat fare", fare)));
            log.fleetDay = log.inkDay = SeaSaveBridge.Day;      // nobody else comes by today
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt);
            yield return Until(() => SceneManager.GetActiveScene().name == SeaNow.Scene && !SceneCurtain.Covers && !SeaCrossing.Busy && SeaVoyage.Live && !SeaVoyage.Live.Touring, "the sea", 60f);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            SoundHost.Sounded -= Hear;
            Time.timeScale = 1f;
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            original = null;
            var scene = SceneManager.GetActiveScene();
            if (scene.name is not ("Main" or "LakeZone" or "OpenSea")) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheSounds" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator TheBoatIsHeard_FromTheSailsToTheAnchor()
        {
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            SoundHost.Sounded += Hear;
            yield return new WaitForSecondsRealtime(3f);
            Assert.AreEqual("sea_day", SoundHost.Tune);
            Assert.IsTrue(SoundHost.TunePlays, "the tune is on its way out of the speakers");
            Assert.Less(SoundHost.Air("boat_wake"), .05f, "the boat lies at anchor");
            heard.Clear();

            voyage.TakeWheel();
            voyage.Helm = Vector2.right;
            yield return new WaitForSecondsRealtime(4f);
            Assert.AreEqual(1, heard.FindAll(h => h == "boat_sails_up").Count, string.Join(" ", heard));
            Assert.Greater(SoundHost.Air("boat_wake"), .6f, "she runs, and the water with her");
            Assert.IsFalse(heard.Contains("boat_anchor"));
            heard.Clear();

            float speed = Time.timeScale;
            try
            {
                Time.timeScale = 0f;
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.IsEmpty(heard.FindAll(h => h.StartsWith("boat_")), "no new boat sounds while paused");
            }
            finally { Time.timeScale = speed; }

            voyage.Helm = Vector2.left;
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(1, heard.FindAll(h => h == "boat_about").Count, string.Join(" ", heard));
            for (int leg = 0; leg < 4; leg++)        // to and fro: straight on to the left is the way home
            {
                voyage.Helm = leg % 2 == 0 ? Vector2.right : Vector2.left;
                yield return new WaitForSecondsRealtime(3f);
            }
            Assert.IsTrue(heard.Contains("boat_creak") || heard.Contains("boat_rope"), "not a word from her timbers: " + string.Join(" ", heard));
            heard.Clear();

            voyage.Helm = Vector2.zero;
            voyage.LetGo();
            yield return new WaitForSecondsRealtime(4.5f);
            CollectionAssert.AreEqual(new[] { "boat_sails_down", "boat_anchor" }, heard.FindAll(h => h is "boat_sails_down" or "boat_anchor" or "boat_sails_up"), "first the sails, then the anchor, each once");
            Assert.Less(SoundHost.Air("boat_wake"), .1f, "she lies still again");

            heard.Clear();
            yield return new WaitForSecondsRealtime(5f);
            Assert.IsEmpty(heard.FindAll(h => h.StartsWith("boat_")), "no creaks or rope while anchored");
            Hour(20);
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual("sea_night", SoundHost.Tune);
            yield return Until(() => SoundHost.TunePlays, "the tune of the night", 15f);
            heard.Clear();

            voyage.TakeWheel();
            yield return new WaitForSecondsRealtime(.5f);
            voyage.Taken();
            yield return new WaitForSecondsRealtime(3f);
            Assert.IsFalse(heard.Contains("boat_sails_down") || heard.Contains("boat_anchor"), "nobody is aboard to hear it: " + string.Join(" ", heard));
        }
    }
}
#endif
