#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The Long Blue as it is played: from the pier out to sea and back, a save at sea, a great wave, ten in the evening.</summary>
    public sealed class LongBlueVoyagePlayModeTests
    {
        private const int Elapsed = 13, Purse = 1000;
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;

        private static readonly FieldInfo SecondsOfTheHour = typeof(GameBootstrapper).GetField("hourTickTimer", BindingFlags.Instance | BindingFlags.NonPublic);
        private static LedgerSystem Ledger => Object.FindFirstObjectByType<LedgerSystem>();
        private static bool Here(string scene) => SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers && !SeaCrossing.Busy;

        /// <summary>The game past its title, on a summer morning on which the boat has come.</summary>
        private IEnumerator Begin(WeatherType weather, int hour)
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
            save.ApplySaveFile(new GameSaveFile { currentDay = Elapsed + 1, totalGameDaysElapsed = Elapsed, gold = Purse });
            Quiet();
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(Elapsed);
            sky = Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather;
            WeatherSystem.DebugForceWeatherGlobally(weather);
            Hour(hour);
            var log = SeaSaveBridge.Now;
            while (!log.Comes(SeaSaveBridge.Day) || !SeaRules.NoNameThere(log.seed, SeaSaveBridge.Day)) log.seed++;
            Time.captureDeltaTime = 1f / 30f;
        }

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();       // or the hints of the first days stay on for the tests that come after
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        /// <summary>Straight to the deck, for what is not about boarding.</summary>
        private static IEnumerator AtSea()
        {
            Assert.IsTrue(SeaSaveBridge.Now.Board(SeaSaveBridge.Day, 10, fare => Ledger.TryRecordExpense("Boat fare", fare)));
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt);
            yield return Until(() => Here(SeaNow.Scene), "the sea");
            yield return Seconds(.5f);
        }

        /// <summary>The beginning of that hour. The seconds of the running one are counted elsewhere, and go on from one test to the next.</summary>
        private static void Hour(int hour)
        {
            foreach (var game in Object.FindObjectsByType<GameBootstrapper>(FindObjectsInactive.Include, FindObjectsSortMode.None)) SecondsOfTheHour.SetValue(game, 0f);
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, 0, clock.Day, clock.Month, clock.Year);
        }

        private static void Put(SeaVoyage voyage, Vector2 at) =>
            typeof(SeaVoyage).GetField("at", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(voyage, at);

        /// <summary>What the E key does here and now: the game's own choice among everything near the hero. Null when there is nothing.</summary>
        private static string PressE()
        {
            const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var choice = typeof(InteractionManager).GetMethod("PickClosest", Any)!.Invoke(InteractionManager.Instance, new object[] { PlayerStats.Instance.transform.position });
            if (choice == null) return null;
            var owner = (MonoBehaviour)choice.GetType().GetField("owner", Any)!.GetValue(choice);
            ((Action)choice.GetType().GetField("onInteract", Any)!.GetValue(choice))();
            return owner.name;
        }

        private static bool KeysBelongToAScene => OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys;

        private static void Stand(Vector2 at) => ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, HeroRoom.Near(at));

        private static IEnumerator Seconds(float s)
        {
            for (float t = 0f; t < s; t += Mathf.Max(Time.deltaTime, .01f)) yield return null;
        }

        private static IEnumerator Until(Func<bool> done, string what, float patience = 60f)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}");
                yield return null;
            }
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            original = null;
            var scene = SceneManager.GetActiveScene();
            if (scene.name is not ("Main" or "LakeZone" or "OpenSea")) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheSea" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator FromThePier_OutToSea_AndBackToThePier()
        {
            yield return Begin(WeatherType.Sunny, 10);
            var ledger = Ledger;
            Assert.AreEqual(Purse, ledger.Gold);
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, SeaDock.Step);
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the lake");
            SeaDock dock = null;
            yield return Until(() => (dock = Object.FindFirstObjectByType<SeaDock>()) && dock.Boat && dock.Spot.Near, "the boat at the end of the pier");
            var water = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            yield return Until(() => water.Any(one => one && one.name == "FloeSeal" && one.forceRenderingOff), "room for the boat among the fish and floes", 10f);
            Assert.IsTrue(water.Any(one => one && one.name == "Fish" && !one.forceRenderingOff), "no fish leaps anywhere any more");

            // He tells the fare in his sleep once, then there is the card. Saying no costs nothing.
            yield return Seconds(.2f);
            Assert.AreEqual(dock.Spot.name, PressE(), "E does something else at the end of the pier");
            yield return Until(() => SeaTalk.IsOpen, "the captain");
            for (int i = 0; i < 40 && SeaTalk.IsOpen; i++)
            {
                SeaTalk.Press();
                yield return null;
            }
            yield return Until(() => SeaBoardingPanel.IsOpen, "the card");
            SeaBoardingPanel.Close();
            yield return Seconds(.5f);
            Assert.AreEqual(Purse, ledger.Gold, "looking at the card cost something");
            Assert.IsFalse(SeaSaveBridge.Now.aboard);
            Assert.AreEqual(dock.Spot.name, PressE());
            yield return Until(() => SeaBoardingPanel.IsOpen, "the card, without the talk");
            SeaBoardingPanel.Accept();
            Assert.IsTrue(KeysBelongToAScene, "the menu can be opened, and the game saved, while the boat casts off");
            yield return Until(() => SeaVoyage.Live && SeaVoyage.Live.Touring && !SceneCurtain.Covers, "the view from above");
            var voyage = SeaVoyage.Live;
            Assert.IsTrue(KeysBelongToAScene, "Esc would open the menu instead of ending the view from above");
            yield return Until(() => Here(SeaNow.Scene) && !voyage.Touring, "the end of the view from above");
            Assert.AreEqual(Purse - SeaRules.Fare, ledger.Gold);
            Assert.IsTrue(SeaSaveBridge.Now.aboard);
            Assert.IsFalse(KeysBelongToAScene, "the keys do not work at sea");
            Assert.IsFalse(SeaHands.Busy, "the hero can walk");
            var feet = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            foreach (var push in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down, new Vector2(1f, 1f), new Vector2(-1f, -1f) })
            {
                var deck = SeaBoat.DeckBounds(SeaVoyage.Side);
                deck.Expand(.02f);
                Assert.IsTrue(deck.Contains((Vector3)PlayerMovementBlockingBridge.ResolvePosition(feet, push * 25f)), $"over the rail with {push}");
            }

            // The wheel: full speed, then a glide and an anchor that holds.
            Stand(SeaBoat.HelmAt);
            yield return Seconds(.2f);
            Assert.IsNotNull(PressE(), "nothing to do at the wheel");
            Assert.IsTrue(voyage.Steering && SeaHands.Busy, "E at the wheel does not take it");
            Assert.IsFalse(HeroSitRestRules.CanStartSitRest(), "the hero sits down with the wheel in hand");
            Assert.IsNull(PressE(), "something else answers to E while the hands are on the wheel");
            voyage.Helm = Vector2.up;
            Vector2 from = voyage.At;
            yield return Seconds(2.5f);
            Assert.AreEqual(SeaRules.Speed, voyage.Way.magnitude, .1f);
            Assert.Greater(voyage.At.y, from.y + 7f);
            voyage.LetGo();
            Assert.IsFalse(voyage.Steering);
            yield return Seconds(SeaRules.DriftSeconds + .3f);
            Assert.Less(voyage.Way.magnitude, .01f);
            from = voyage.At;
            yield return Seconds(1f);
            Assert.Less(Vector2.Distance(from, voyage.At), .02f, "the anchor does not hold");
            Assert.IsFalse(SeaHands.Busy, "the hands are still on the wheel");

            // Through The Narrows the captain takes over.
            Put(voyage, SeaMap.Start + Vector2.right * 7f);
            voyage.TakeWheel();
            voyage.Helm = Vector2.left;
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the pier");
            Assert.AreEqual(Purse - SeaRules.Fare, ledger.Gold, "the way back is in the fare");
            Assert.Less(Vector2.Distance(PlayerStats.Instance.transform.position, SeaDock.Ashore), 1.5f);
            yield return Seconds(3f);
            Assert.IsFalse(SeaSaveBridge.Now.aboard);
            Assert.AreEqual(1, SeaSaveBridge.Now.trips);
            Assert.AreEqual(Elapsed + 1, SeaSaveBridge.Day);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator SavedAtSea_TheGameGoesOnAtSea()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            Put(voyage, new Vector2(14f, 8f));
            voyage.TakeWheel();
            voyage.Helm = Vector2.left;
            yield return Seconds(1f);
            voyage.LetGo();
            yield return Seconds(SeaRules.DriftSeconds + .3f);
            Vector2 at = voyage.At;
            var kept = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(save.CaptureCurrentState()));
            Assert.AreEqual(SeaNow.Scene, kept.playerSceneName);

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 20; i++) yield return null;
            Quiet();
            save = Object.FindFirstObjectByType<SaveSystem>();
            // While tests run the game does not go on to the scene that a save names. Here it has to.
            EditorPrefs.DeleteKey(PlayModeTestRuntimeGuard.EditorPrefsKey);
            try
            {
                save.ApplySaveFile(kept);
                Quiet();
                yield return Until(() => Here(SeaNow.Scene), "the sea after loading");
            }
            finally { EditorPrefs.SetBool(PlayModeTestRuntimeGuard.EditorPrefsKey, true); }
            voyage = SeaVoyage.Live;
            Assert.Less(Vector2.Distance(at, voyage.At), .05f, "the boat is somewhere else");
            Assert.IsTrue(SeaSaveBridge.Now.facesLeft && voyage.Ship.Way == -1, "the bow looks the other way");
            Assert.IsTrue(SeaSaveBridge.Now.aboard);
            Assert.IsFalse(voyage.Touring);
            Assert.AreEqual(Purse - SeaRules.Fare, Ledger.Gold, "loading at sea cost something");
            var deck = SeaBoat.DeckBounds(SeaVoyage.Side);
            deck.Expand(.6f);
            Assert.IsTrue(deck.Contains((Vector2)PlayerStats.Instance.transform.position), "the hero is in the water");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AGreatWave_IsSeenLongBefore_TurnsTheWheel_AndTakesNothing()
        {
            yield return Begin(WeatherType.Storm, 10);
            yield return AtSea();
            Assert.AreEqual(SkyKind.Storm, SeaNow.Sky);
            var voyage = SeaVoyage.Live;
            string Owned()
            {
                var now = save.CaptureCurrentState();
                return now.gold + JsonUtility.ToJson(PlayerStats.Instance);
            }
            Put(voyage, new Vector2(6f, 8f));
            float quiet = 0f;
            for (; !voyage.CrestComes && quiet < 60f; quiet += Time.deltaTime) yield return null;
            Assert.That(quiet, Is.InRange(SeaRules.StormWarning - 2f, SeaRules.StormWarning + 1f), "half a minute without one");
            yield return Until(() => !voyage.CrestComes, "the first wave to pass");

            voyage.TakeWheel();
            string owned = Owned();
            voyage.Helm = Vector2.right;
            yield return Seconds(1f);
            voyage.Swell(Vector2.down);
            yield return Until(() => voyage.Spinning, "the hit from the side");
            float spun = 0f;
            for (; voyage.Spinning && spun < 10f; spun += Time.deltaTime) yield return null;
            Assert.AreEqual(SeaRules.SpinSeconds, spun, .2f);
            yield return Until(() => !voyage.CrestComes, "the wave to pass");

            // With the bow to it nothing turns. And no wave slips by because the boat sails to meet it, however many pictures a second there are.
            Put(voyage, new Vector2(-5f, -17f));
            voyage.Helm = Vector2.down;
            yield return Seconds(1.6f);
            float pace = Time.captureDeltaTime;
            foreach (int pictures in new[] { 30, 37, 45, 60 })
            {
                Time.captureDeltaTime = 1f / pictures;
                Put(voyage, new Vector2(-5f, -17f));
                yield return null;
                int met = voyage.WavesMet;
                voyage.Swell(Vector2.up);
                for (float t = 0f; voyage.CrestComes && t < 20f; t += Time.deltaTime)
                {
                    Assert.IsFalse(voyage.Spinning, "the bow was in the wave");
                    yield return null;
                }
                Assert.AreEqual(met + 1, voyage.WavesMet, $"waves that went under the boat at {pictures} pictures a second");
            }
            Time.captureDeltaTime = pace;
            Assert.AreEqual(owned, Owned(), "the storm took something");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheSunset_ComesByItselfOnceADay_AndStaysForWhoeverWants()
        {
            yield return Begin(WeatherType.Sunny, 16);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            voyage.TakeWheel();
            voyage.Helm = Vector2.right;
            yield return Seconds(5f);
            Assert.IsFalse(SeaSunset.IsOpen, "the sun goes down at four");
            Hour(SeaRules.SunsetFrom);
            yield return Until(() => SeaSunset.IsOpen, "the sunset", 10f);
            Assert.IsTrue(KeysBelongToAScene, "Esc would open the menu over the sunset");
            SeaSunset.Press();
            Assert.IsTrue(SeaSunset.Stays, "E does not keep it");
            yield return Seconds(SeaRules.DriftSeconds + .3f);
            Assert.Less(voyage.Way.magnitude, .01f, "the boat sails on while nobody steers");
            SeaSunset.Press();
            yield return Until(() => !SeaSunset.IsOpen, "the way back to the wheel", 5f);
            Assert.IsTrue(voyage.Steering && !KeysBelongToAScene);
            yield return Seconds(2f);
            Assert.IsFalse(SeaSunset.IsOpen, "it comes a second time on the same day");

            // From the second day on it takes two seconds, and nothing has to be pressed.
            SeaSaveBridge.Now.sunsetDay--;
            yield return Until(() => SeaSunset.IsOpen, "the sunset of another day", 10f);
            float lasts = 0f;
            for (; SeaSunset.IsOpen && lasts < 5f; lasts += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
            Assert.That(lasts, Is.InRange(1.5f, 2.2f));
        }

        /// <summary>Owner, 2026-12-29: no island and no rock is sailed through, however the wind and the waves push.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator InAStorm_AtFullSail_TheHullTouchesNoLand([Values(0, 1)] int half)
        {
            yield return Begin(WeatherType.Storm, 10);
            // A day on which the Isle With No Name is there as well.
            var log = SeaSaveBridge.Now;
            while (!SeaRules.NoNameThere(log.seed, SeaSaveBridge.Day) || !log.Comes(SeaSaveBridge.Day)) log.seed++;
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            voyage.TakeWheel();
            int runs = 0;
            float least = float.MaxValue;
            foreach (var isle in SeaMap.Isles.Where((_, i) => i % 2 == half))
                for (int i = 0; i < 8; i++)
                {
                    var side = new Vector2(Mathf.Cos(i * Mathf.PI / 4f), Mathf.Sin(i * Mathf.PI / 4f));
                    Vector2 from = isle.Middle + side * 30f;
                    // As near as it gets on open water, so that nobody waits for the way there.
                    while (!SeaShores.Touches(from - side * 6f, true) && (from - isle.Middle).magnitude > 8f) from -= side * .5f;
                    if (SeaShores.Touches(from, true) || !SeaMap.Sailed.Contains(from) || SeaMap.InTheStrait(from)) continue;
                    runs++;
                    Put(voyage, from);
                    if (i % 2 == 0) voyage.Swell(-side);            // and a great wave behind it
                    voyage.Helm = -side;
                    for (float t = 0f; t < 3.4f; t += Time.deltaTime)
                    {
                        Assert.IsFalse(SeaShores.Touches(voyage.At, true, 0f), $"the hull is on {isle.Id} at {voyage.At}, coming from {from}");
                        least = Mathf.Min(least, Vector2.Distance(voyage.At, isle.Middle));
                        yield return null;
                    }
                }
            Assert.Greater(runs, 15, "hardly any island was steered at");
            Assert.Greater(least, 3f);
            // Loaded on land, the boat lies beside it.
            voyage.Helm = Vector2.zero;
            Put(voyage, SeaMap.Isles[half].Middle);
            yield return null;
            yield return null;
            Assert.IsFalse(SeaShores.Touches(voyage.At, true, 0f), "a boat on land stays there");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator NoIslandLetsTheBoatIn_AndNothingAtSeaIsTakenForSomethingElse()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            foreach (var part in voyage.GetComponentsInChildren<Transform>(true))
            {
                Assert.IsFalse(WorldArtCatalog.TryByName(part.name, out _), $"{part.name} gets the picture of another thing");
                Assert.IsNull(WorldArtCatalog.PlacedId(part.name), $"{part.name} is taken for a building");
            }
            voyage.TakeWheel();
            foreach (var isle in SeaMap.Isles.Where(isle => !isle.IsCoast))
                foreach (var side in new[] { Vector2.down, Vector2.right })
                {
                    Put(voyage, isle.Middle + Vector2.Scale(side, isle.Half) + side * 9f);
                    voyage.Helm = -side;
                    for (float t = 0f; t < 5f; t += Time.deltaTime)
                    {
                        var off = voyage.At - isle.Middle;
                        Assert.Greater(new Vector2(off.x / isle.Half.x, off.y / isle.Half.y).magnitude, 1f, $"the boat is on {isle.Name}");
                        yield return null;
                    }
                }

            // What swims on the Whale Road stays there.
            voyage.Helm = Vector2.zero;
            Put(voyage, SeaMap.WhaleRoad);
            yield return Until(() => voyage.Life.WhalePasses, "something large under the water", 20f);
            Put(voyage, new Vector2(45f, 36f));
            yield return Seconds(.5f);
            Assert.IsFalse(voyage.Life.WhalePasses, "it follows the boat to the islands");

            // Past the northern coast there is more sea to the west, and an end of it, but no way home.
            Put(voyage, new Vector2(SeaMap.HomeLine + 4f, 19f));
            voyage.Helm = Vector2.left;
            yield return Seconds(5f);
            Assert.IsFalse(voyage.Leaving, "the trip ends in the middle of the sea");
            Assert.That(voyage.At.x, Is.InRange(SeaMap.Waters.xMin + 6.9f, SeaMap.HomeLine));

            // In The Narrows the boat glides to the line and no further. Home it goes when somebody steers there.
            Put(voyage, new Vector2(SeaMap.HomeLine + 4f, SeaMap.Narrows.y));
            yield return Seconds(.3f);
            Assert.Less(voyage.Way.x, -4f, "too slow to glide over the line");
            voyage.LetGo();
            yield return Seconds(SeaRules.DriftSeconds + .5f);
            Assert.Less(voyage.Way.magnitude, .01f);
            Assert.AreEqual(SeaMap.HomeLine + 1f, voyage.At.x, .05f);
            voyage.Helm = Vector2.zero;
            voyage.TakeWheel();
            yield return Seconds(.5f);
            Assert.IsTrue(voyage.Steering && !voyage.Leaving, "whoever only takes the wheel is sent home");
            voyage.Helm = Vector2.left;
            yield return Until(() => voyage.Leaving, "the way home", 10f);
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the pier");
        }

        /// <summary>On the page of keys E can become another one. Whatever stands on the screen at sea has to name that one.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator WithAnotherKeyInPlaceOfE_TheLinesAtSeaNameThatKey()
        {
            const string chosen = "FantasyMerchant.Shortcuts.v1";
            string was = PlayerPrefs.GetString(chosen, "");
            string Shown<T>(string name) where T : MonoBehaviour =>
                Object.FindFirstObjectByType<T>().GetComponentsInChildren<Text>(true).Single(text => text.name == name).text;
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            try
            {
                ShortcutKeys.Reset();
                SeaVoyage.Live.TakeWheel();
                yield return Seconds(.2f);
                Assert.AreEqual("E", Shown<SeaHud>("E"));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.E, KeyCode.X));
                yield return Seconds(.2f);
                Assert.AreEqual("X", Shown<SeaHud>("E"), "at the wheel");
                SeaVoyage.Live.LetGo();
                SeaSunset.Show(5f, null);
                Assert.AreEqual("X  " + SeaWords.KeepWatching, Shown<SeaSunset>("Key"));
                SeaSunset.Press();
                Assert.AreEqual("X  " + SeaWords.Back, Shown<SeaSunset>("Key"));
                SeaSunset.Close();
                SeaTalk.Play(null, SeaWords.FirstMeeting);
                Assert.AreEqual("X", Shown<SeaTalk>("Next"));
            }
            finally
            {
                SeaTalk.Close();
                SeaSunset.Close();
                if (was.Length == 0) PlayerPrefs.DeleteKey(chosen);
                else PlayerPrefs.SetString(chosen, was);
                PlayerPrefs.Save();
                ShortcutKeys.Reload();
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AtTenInTheEvening_TheBoatIsHomeByItself()
        {
            yield return Begin(WeatherType.Sunny, 20);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            Put(voyage, new Vector2(14f, 8f));
            yield return Seconds(1f);
            Assert.IsFalse(voyage.Leaving);
            Hour(SeaRules.HomeHour);
            yield return Until(() => voyage.Leaving, "the captain to turn the boat round", 10f);
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the pier");
            Assert.AreEqual(Purse - SeaRules.Fare, Ledger.Gold, "being late cost something");
            Stand(SeaDock.Step);
            yield return Seconds(.4f);
            PressE();
            yield return Seconds(.4f);
            Assert.IsFalse(SeaBoardingPanel.IsOpen, "the boat goes out again at night");
            yield return Seconds(3f);
            Assert.IsFalse(SeaSaveBridge.Now.aboard);
            Assert.AreEqual(Elapsed + 1, SeaSaveBridge.Day, "the night was lost");
        }

        // ---- the rail (round 7B) ------------------------------------------------------------------------------------------------------------

        private static MonoBehaviour Line => (MonoBehaviour)typeof(FishingLakePlaySession).GetField("s_host", All).GetValue(null);
        private static bool Bites => Line && (bool)Line.GetType().GetField("roundActive", All).GetValue(Line);
        private const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        /// <summary>Pulls with the needle in the green or beside it.</summary>
        private static void Pull(bool green)
        {
            float N(string name) => (float)Line.GetType().GetField(name, All).GetValue(Line);
            Line.GetType().GetField("indicatorPos", All).SetValue(Line, green ? N("greenAt") + N("greenWidth") * .5f : N("greenAt") > .5f ? .02f : .98f);
            Line.GetType().GetMethod("Pull", All).Invoke(Line, null);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator FromTheHelm_OneGetsEverywhereOnDeck_WhicheverWayTheBoatLooks()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            SeaSaveBridge.Now.sunsetDay = SeaSaveBridge.Day;
            var voyage = SeaVoyage.Live;
            var hero = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var skin = hero.GetComponent<Collider2D>();
            float wide = WorldMovementBlockingRules.ResolveBodyRadius(hero, skin);
            var spots = Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None);
            var looked = typeof(SeaSpot).GetField("looked", All);
            foreach (int side in new[] { 1, -1 })
            {
                voyage.Ship.Face(side, true);
                yield return null;
                yield return null;
                Assert.AreEqual(side, SeaVoyage.Side);
                Physics2D.SyncTransforms();
                var from = voyage.Ship.Stand(SeaBoat.HelmAt);
                var feet = new HashSet<Vector2Int> { Vector2Int.zero };
                var next = new Queue<Vector2Int>(feet);
                Vector2 At(Vector2Int step) => from + (Vector2)step * .1f;
                while (next.Count > 0)
                {
                    var one = next.Dequeue();
                    foreach (var way in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    {
                        var to = one + way;
                        if (feet.Contains(to) || WorldMovementBlockingRules.WouldBlockPosition(At(to), wide, hero.gameObject.GetInstanceID(), skin)) continue;
                        feet.Add(to);
                        next.Enqueue(to);
                    }
                }
                foreach (var (what, at, far) in new[] { ("the captain", SeaBoat.WakeAt, 1.9f), ("the wheel", SeaBoat.WheelAt, 1.6f), ("the Sea Book", SeaBoat.BookAt, 1.3f), ("the far end of the rail", new Vector2(-4.6f, -.45f), .4f) })
                    Assert.IsTrue(feet.Any(step => Vector2.Distance(At(step), voyage.Ship.Stand(at)) < far * .9f), $"a hero {wide} wide does not get from the helm to {what}, with the bow to the {(side > 0 ? "right" : "left")}");

                // And for everything on deck there is room enough where E is for it and for nothing else, by day and while the sun goes down.
                foreach (int hour in new[] { 10, SeaRules.SunsetFrom })
                {
                    Hour(hour);
                    yield return null;
                    var found = new Dictionary<string, int>();
                    foreach (var step in feet)
                    {
                        hero.transform.position = At(step);
                        looked!.SetValue(null, -1);
                        foreach (var one in spots.Where(one => one.Near)) found[one.name] = found.TryGetValue(one.name, out int n) ? n + 1 : 1;
                    }
                    Stand(from);
                    yield return null;
                    foreach (string what in new[] { "Wheel", "Captain", "Book", "Spyglass", "Gull" }.Concat(hour == 10 ? Array.Empty<string>() : new[] { "Rail" }))
                        Assert.That(found.TryGetValue(what, out int places) ? places : 0, Is.GreaterThan(15), $"E is hardly ever for \"{what}\" at {hour} o'clock, with the bow to the {(side > 0 ? "right" : "left")}");
                }
                Hour(10);
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AtTheRail_TheLakesOwnGame_BringsInWhatLivesInTheSea()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            var spot = voyage.Fishing.GetComponent<FishingSpot>();
            string who = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
            var bag = HeroInventorySystem.Instance;
            try
            {
                SeaSaveBridge.Now.sunsetDay = SeaSaveBridge.Day;
                Put(voyage, new Vector2(45f, -7f));
                Stand(voyage.Fishing.transform.position);
                Assert.IsFalse(FishingAction.TryStartLakeCast(spot, out _), "one fishes with bare hands");
                bag.TryAddItem(who, "FishingRod", 1);
                bag.TryAddItem(who, FishingBaitUseBridge.BasicBaitId, 5);
                ActiveFarmToolStore.SetEquipped("FishingRod");
                yield return Until(() => spot.ShouldShowFishingPrompt, "F at the rail", 10f);

                // A miss, the same fish once more, and it is in the bag, on a card and in the book.
                SeaFishing.Next = SeaFish.Of("sea_crab");
                Assert.IsTrue(FishingAction.TryStartLakeCast(spot, out string said), said);
                Assert.IsTrue(FishingLakePlaySession.IsActive);
                Assert.AreEqual(4, bag.CountItem(who, FishingBaitUseBridge.BasicBaitId));
                yield return Until(() => Bites, "a bite");
                Pull(false);
                Assert.IsFalse(Bites);
                yield return Until(() => Bites, "the same fish again");
                Assert.AreEqual("sea_crab", voyage.Fishing.Hooked.Id);
                Pull(true);
                yield return Until(() => SeaCatchCard.IsOpen, "the card");
                Assert.AreEqual(1, bag.CountItem(who, "sea_crab"));
                Assert.AreEqual(1, SeaSaveBridge.Now.Fish.Times(SeaFish.Of("sea_crab")));
                Assert.AreEqual(SeaFish.Of("sea_crab").About, SeaCatchCard.Words);
                Assert.IsTrue(SeaNow.Free, "the small card holds the hero");
                yield return Until(() => !SeaCatchCard.IsOpen && !FishingLakePlaySession.IsActive, "its end");

                // One of the six special ones stops the clock for a scene of its own.
                SeaFishing.Next = SeaFish.Of("sea_manta");
                yield return Seconds(.5f);
                Assert.IsTrue(FishingAction.TryStartLakeCast(spot, out said), said);
                yield return Until(() => Bites, "the manta");
                Pull(true);
                yield return Until(() => SeaCatchScene.IsOpen, "its scene");
                Assert.IsTrue(MenuPause.GameStandsStill && SeaNow.Telling);
                string counted = string.Format(SeaWords.BookCount, 2, SeaFish.Kinds);
                Assert.IsTrue(Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(one => one.text.StartsWith(counted, StringComparison.Ordinal)), "the scene counts the fish it shows: " + counted);
                for (int i = 0; i < 40 && SeaCatchScene.IsOpen; i++)
                {
                    SeaCatchScene.Turn();
                    yield return null;
                    yield return null;
                }
                yield return Until(() => SeaTalk.IsOpen, "the captain, who has seen it with his eyes shut", 10f);
                for (int i = 0; i < 20 && SeaTalk.IsOpen; i++)
                {
                    SeaTalk.Press();
                    yield return null;
                }
                yield return Until(() => SeaNow.Free && !SeaHands.Busy, "the hands free again", 10f);
                Assert.AreEqual(2, SeaSaveBridge.Now.Fish.Known);

                // The dice of the place: every bite here lives here, now, under this sky.
                for (int i = 0; i < 60; i++)
                {
                    var fish = SeaFishRules.Pick(SeaForecast.Water(voyage.At, SeaSaveBridge.Now), 0f, () => UnityEngine.Random.value);
                    Assert.IsTrue(fish.Bites(SeaForecast.Water(voyage.At, SeaSaveBridge.Now)), fish.Id);
                }
            }
            finally
            {
                SeaFishing.Next = null;
                SeaCatchScene.Close();
                SeaTalk.Close();
                ActiveFarmToolStore.ResetForTests();
                EquipmentDurabilityStore.ClearForTests();
                bag.ClearAllBags();
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheSmallMap_IsAChart_WithTheBoatOnIt_AndFogOverWhatIsFar()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea();
            var voyage = SeaVoyage.Live;
            var map = Object.FindFirstObjectByType<MiniMap>(FindObjectsInactive.Include);
            yield return Until(() => map.Shown, "the chart", 10f);
            Assert.IsTrue(map.Marks.Contains("map_lake"), string.Join(", ", map.Marks.Distinct()));
            Assert.IsTrue(map.Marks.Contains("map_fish"), "no place with fish that are not in the book yet");
            Put(voyage, new Vector2(-46f, -40f));           // both places on open water
            yield return Seconds(.2f);
            Vector2 from = map.HeroOnMap;
            Put(voyage, new Vector2(-46f + SeaMap.Painted.width * .25f, -40f));
            yield return Seconds(.2f);
            Assert.AreEqual(from.x + .25f, map.HeroOnMap.x, .03f, "a quarter of the sea is a quarter of the chart");
            Assert.AreEqual(from.y, map.HeroOnMap.y, .02f);
            Assert.IsFalse(map.Misty);
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Foggy);
            yield return Until(() => map.Misty, "fog over what is far on the chart", 10f);
        }
    }
}
#endif
