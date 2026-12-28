#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The right tune really plays in every place, goes round without a seam, and there is always exactly one ear (owner, 2026-12-26).</summary>
    public sealed class SoundPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Pen = "pen-for-the-ear";

        [UnitySetUp]
        public IEnumerator Quietly()
        {
            LogAssert.ignoreFailingMessages = true;
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            went = false;
            yield return null;
        }

        private static bool went;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.timeScale = 1f;
            OnboardingSaveBridge.ResetForTests();
            if (!went) yield break;                         // the scene the tests are run from must stay
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheMusic" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static IEnumerator Go(string scene)
        {
            went = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 12; i++) yield return null;             // what a scene builds for itself stands after its first frames
            Noon();
        }

        // Both clocks, as in the game: the hour that strikes every 50 seconds comes from the TimeSystem, and it took a clock that was turned alone back to the day.
        private static void Noon(int hour = 12)
        {
            foreach (TimeSystem hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            if (Object.FindFirstObjectByType<GameClock>() is { } clock) typeof(GameClock).GetProperty(nameof(GameClock.Hour)).SetValue(clock, hour);
        }

        private static IEnumerator Until(System.Func<bool> what, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; !what() && Time.realtimeSinceStartup < end;) yield return null;
        }

        private static void OneEar(string where)
        {
            AudioListener[] ears = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Where(e => e.isActiveAndEnabled).ToArray();
            Assert.AreEqual(1, ears.Length, $"{where}: {string.Join(", ", ears.Select(e => e.name))}");
        }

        [UnityTest]
        public IEnumerator EveryPlaceHasItsOwnTuneAndOneEar()
        {
            foreach (var (scene, tune) in new[]
                     {
                         ("Main", "home_day"), ("CityIndoor", "market_day"), ("ShopInterior_Seed", "shop"), ("ShopInterior_Fortune", "fortune"), ("ShopInterior_ApeLoan", "ape"), ("ForestZone", "forest"), ("LakeZone", "lake"), ("Barn", "barn"), ("Dungeon", "dungeon_1"),
                     })
            {
                if (scene == "Barn")                                      // it sends everybody home who comes without a pen
                {
                    Assert.IsTrue(AnimalFarmSystem.Instance.TryRegisterPen(Pen, AnimalFarmSystem.LivestockPenBuildingId));
                    BarnNavContext.SetEntering(Pen, Vector3.zero);
                }
                yield return Go(scene);
                yield return Until(() => SoundHost.Tune == tune && SoundHost.TunePlays, 6f);
                Assert.AreEqual(tune, SoundHost.Tune, scene);
                Assert.IsTrue(SoundHost.TunePlays, $"{tune} is meant to be heard in {scene} and is not");
                OneEar(scene);
            }
            BarnNavContext.Clear();
            AnimalFarmSystem.Instance.RemovePenRefundContents(Pen);
        }

        [UnityTest]
        public IEnumerator TheHomeTuneBecomesAMusicBoxAtNight()
        {
            yield return Go("Main");
            yield return Until(() => SoundHost.Tune == "home_day", 5f);
            Assert.AreEqual("home_day", SoundHost.Tune);
            Noon(22);
            yield return Until(() => SoundHost.Tune == "home_night" && SoundHost.TunePlays, 12f);
            Assert.AreEqual("home_night", SoundHost.Tune);
            Assert.IsTrue(SoundHost.TunePlays);
            Assert.Greater(SoundHost.Air("crickets") + SoundHost.Air("wind"), 0f, "the night has no air");
        }

        [UnityTest]
        public IEnumerator TheTitlePageHasItsOwnTune()
        {
            yield return Go("Main");
            OnboardingSaveBridge.ResetForTests();
            OnboardingTitleScreenModal.Show();
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible);
            yield return Until(() => SoundHost.Tune == "title" && SoundHost.TunePlays, 5f);
            Assert.AreEqual("title", SoundHost.Tune);
            Assert.IsTrue(SoundHost.TunePlays);
            OnboardingTitleScreenModal.Hide();
            yield return Until(() => SoundHost.Tune == "home_day", 5f);
            Assert.AreEqual("home_day", SoundHost.Tune);
        }

        [UnityTest]
        public IEnumerator TheForestIsAlive()
        {
            yield return Go("ForestZone");
            GameObject falls = GameObject.Find("Falls");
            Assert.IsTrue(falls, "the falls have another name now, the ear looks for them where they were");
            Assert.Less(Vector2.Distance(falls.transform.position, Map.ForestScenery.CliffFoot), 1f, "the ear looks for the falls where they were");
            Transform hero = Player.PlayerStats.Instance.transform;
            Vector2 bank = Map.ForestScenery.Perch + Vector2.down * .9f;                 // as near as anybody can walk: before them lies the pool
            hero.position = new Vector3(bank.x, bank.y, hero.position.z);
            int before = SoundHost.Noises;
            yield return Until(() => SoundHost.Air("falls") > .5f && SoundHost.Air("wind") > .3f && SoundHost.Noises > before, 14f);
            Assert.Less(Vector2.Distance(hero.position, bank), 1f, "the hero does not stand where the test has put them");
            Assert.Greater(SoundHost.Air("falls"), .5f, "nobody hears the waterfall beside it");
            Assert.Greater(SoundHost.Air("wind"), .3f);
            Assert.Greater(SoundHost.Air("leaves"), .2f);
            Assert.Greater(SoundHost.Noises, before, "no bird has sung");
            Assert.Zero(SoundHost.Air("waves"));
        }

        [UnityTest]
        public IEnumerator ACampfire_CracklesForWhoeverComesNear()
        {
            yield return Go("ForestZone");
            var flames = new HashSet<Sprite>(WorldArt.Frames("campfire"));
            SpriteRenderer fire = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).FirstOrDefault(one => one.sprite && flames.Contains(one.sprite));
            Assert.IsTrue(fire, "the camp in the forest has no fire any more");
            Transform hero = Player.PlayerStats.Instance.transform;
            Assert.Greater(Vector2.Distance(hero.position, fire.transform.position), 8f);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.Zero(SoundHost.Air("fire"), "it is heard from afar");
            hero.position = new Vector3(fire.transform.position.x, fire.transform.position.y - 1.1f, hero.position.z);
            yield return Until(() => SoundHost.Air("fire") > .5f, 6f);
            Assert.Greater(SoundHost.Air("fire"), .5f);
        }

        [UnityTest]
        public IEnumerator TheLakeIsAlive()
        {
            yield return Go("LakeZone");
            Transform hero = Player.PlayerStats.Instance.transform;
            hero.position = new Vector3(14f, -.4f, hero.position.z);
            yield return Until(() => SoundHost.Air("waves") > .8f && SoundHost.Air("wind") > .3f, 8f);
            Assert.Greater(SoundHost.Air("waves"), .8f, "the hero stands at the water");
            Assert.Greater(SoundHost.Air("wind"), .3f);
            Assert.Zero(SoundHost.Air("cave"));
        }

        /// <summary>A short body instead of a whole tune: it must come round again and again, and at every turn the next one begins exactly where the last ends.</summary>
        [UnityTest]
        public IEnumerator ATuneGoesRoundWithoutASeam()
        {
            const int rate = 44100;
            var wave = new float[(int)(rate * 2.0f)];
            for (int i = 0; i < wave.Length; i++) wave[i] = .2f * Mathf.Sin(2f * Mathf.PI * 441f * i / rate);
            AudioClip clip = AudioClip.Create("hum", wave.Length, 1, rate, false);
            clip.SetData(wave, 0);
            var home = new GameObject("Reel");
            var reel = new SoundReel(home.transform, "hum");
            reel.Begin(new SoundRow { Id = "hum", Kind = SoundKind.Tune, Loud = 1f, Seconds = 1.6f }, clip);
            reel.Go(1f, 0f);
            float next = 0f;
            for (float end = Time.realtimeSinceStartup + 7.2f; Time.realtimeSinceStartup < end;)
            {
                reel.Step(Time.unscaledDeltaTime, 1f);
                if (Time.realtimeSinceStartup > next)
                {
                    next = Time.realtimeSinceStartup + .3f;
                    Assert.IsTrue(reel.Playing, $"silent after {reel.Rounds} rounds");
                }
                yield return null;
            }
            Assert.That(reel.Rounds, Is.InRange(3, 5));
            reel.Go(0f, .1f);
            for (int i = 0; i < 200 && !reel.Over; i++)
            {
                reel.Step(Time.unscaledDeltaTime, 1f);
                yield return null;
            }
            reel.Step(.1f, 1f);
            Assert.IsFalse(reel.Playing, "it goes on although nobody wants it");
            Object.Destroy(home);
        }

        [UnityTest]
        public IEnumerator FogAndFloodFollowTheStreetAndClearWithTheSky()
        {
            yield return Go("Main");
            yield return Go("CityIndoor");
            var weather = DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance);
            Assert.IsNotNull(weather);
            var was = weather.CurrentWeather;
            Vector3 street = Ambient.CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths()[0][0] + Vector3.right * 4;
            var hero = Player.PlayerStats.Instance.transform;
            var prior = hero.position;
            try
            {
                Map.ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, street);
                weather.RestoreSavedWeather(WeatherType.Foggy);
                yield return Until(() => SoundHost.Air("mist_air") > .1f, 8f);
                Assert.Greater(SoundHost.Air("mist_air"), .1f);
                Assert.Zero(SoundHost.Air("flood_street"));
                weather.RestoreSavedWeather(WeatherType.Storm);
                Map.ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, street);
                yield return Until(() => GameObject.Find("FloodedStreets") && SoundHost.Air("flood_street") > .25f, 9f);
                Assert.Greater(SoundHost.Air("flood_street"), .25f, "Ear at " + SoundHost.Ear);
                var water = GameObject.Find("FloodedStreets");
                Assert.IsNotNull(water);
                var roads = water.GetComponentsInChildren<SpriteRenderer>();
                Assert.AreEqual(3, roads.Length);
                Assert.AreEqual(0, water.GetComponentsInChildren<Collider2D>().Length);
                Assert.Less(roads[0].sortingOrder, WorldArt.Standing);
                var first = roads[0].sprite;
                yield return Until(() => roads[0].sprite != first, 3f);
                Assert.AreNotSame(first, roads[0].sprite);
                Assert.Greater(SoundHost.Air("rain_hard"), 0);
                Assert.Greater(SoundHost.Air("storm"), 0);
                Map.ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, Map.CityIndoorCommercialZoneLayoutRules.CitySpawnInFrontOfMainExit);
                // The gate is just inside the audible range of the last row of shops.
                float distance = Ambient.CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths()
                    .Min(path => Vector2.Distance(path[1], hero.position));
                float expected = SoundRules.Reach(distance, 1.8f, 14f);
                Assert.Less(expected, .03f);
                yield return Until(() => Mathf.Abs(SoundHost.Air("flood_street") - expected) < .002f, 6f);
                Assert.AreEqual(expected, SoundHost.Air("flood_street"), .002f, $"Far position {hero.position}, listener {SoundHost.Ear}");
                weather.RestoreSavedWeather(WeatherType.Sunny);
                yield return Until(() => !water.activeSelf && SoundHost.Air("storm") == 0, 8f);
                Assert.IsFalse(water.activeSelf);
                Assert.Zero(SoundHost.Air("mist_air") + SoundHost.Air("storm") + SoundHost.Air("flood_street"));
            }
            finally
            {
                weather.RestoreSavedWeather(was);
                Map.ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, prior);
            }
        }

        [UnityTest]
        public IEnumerator SteppingOutOfAShopTheMarketGoesOn()
        {
            yield return Go("CityIndoor");
            yield return Until(() => SoundHost.Tune == "market_day" && SoundHost.TunePlays, 6f);
            yield return new WaitForSecondsRealtime(2.5f);
            float was = At();
            Assert.Greater(was, 1.5f);
            yield return Go("ShopInterior_Seed");
            yield return Until(() => SoundHost.Tune == "shop" && SoundHost.TunePlays, 6f);
            yield return Go("CityIndoor");
            yield return Until(() => SoundHost.Tune == "market_day" && SoundHost.TunePlays, 6f);
            Assert.Greater(At(), was, "it began from its first bar again");
        }

        private static float At()
        {
            object host = typeof(SoundHost).GetField("live", Any).GetValue(null);
            return ((SoundReel)typeof(SoundHost).GetField("tune", Any).GetValue(host)).Position;
        }
    }
}
#endif
