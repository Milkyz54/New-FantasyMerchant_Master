#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Pawprint Harbor as it is played: the ticket and the bells, every house from inside, the whole story, and the last boat.</summary>
    public sealed class PawprintPlayModeTests
    {
        private const int Elapsed = 13, Purse = 1000;
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly FieldInfo SecondsOfTheHour = typeof(GameBootstrapper).GetField("hourTickTimer", Any);
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;

        private static PawLog Log => SeaSaveBridge.Now.Paw;
        private static PawHarbor Town => PawHarbor.Live;
        private static LedgerSystem Ledger => Object.FindFirstObjectByType<LedgerSystem>();
        private static Vector2 Hero => (Vector2)PlayerStats.Instance.transform.position + WorldBodies.HeroFeet;
        private static bool Here(string scene) => SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers;

        // ---- how a test begins and ends ----------------------------------------------------------------------------------------------------

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        private static void Hour(int hour, int minute = 0)
        {
            foreach (var game in Object.FindObjectsByType<GameBootstrapper>(FindObjectsInactive.Include, FindObjectsSortMode.None)) SecondsOfTheHour.SetValue(game, minute * 50f / 60f);
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, minute, clock.Day, clock.Month, clock.Year);
        }

        private IEnumerator Begin(int hour)
        {
            Told.Clear();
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
            sky = Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather;
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(Elapsed);
            Hour(hour);
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Foggy);
            SeaSaveBridge.Now.sunsetDay = SeaSaveBridge.Day;
            Time.captureDeltaTime = 1f / 30f;
        }

        /// <summary>In the harbor, with the story at this chapter.</summary>
        private IEnumerator Over(int hour, Action<PawLog> more = null)
        {
            yield return Begin(hour);
            var log = Log;
            (log.unlocked, log.chapter, log.crossingsDone, log.firstRideUsed, log.inside, log.crossing) = (true, 1, 1, true, true, CrossingState.AtHarbor);
            log.day = SeaSaveBridge.Day;
            log.Set(PawSeen.Arrived);
            more?.Invoke(log);
            yield return ToTown();
        }

        private static IEnumerator ToTown()
        {
            ZoneSceneTeleport.LoadSceneWithSpawn(PawHarbor.Scene, PawMap.Arrival - WorldBodies.HeroFeet);
            yield return Until(() => Here(PawHarbor.Scene) && Town && Town.Tale, "the harbor");
            yield return Seconds(1f);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            PearlStage.Close();
            PearlTalk.Close();
            PearlPanel.Shut();
            PawWalker.End();
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            original = null;
            var scene = SceneManager.GetActiveScene();
            if (scene.name is not ("Main" or "LakeZone" or PawHarbor.Scene)) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterPawprint" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static IEnumerator Seconds(float s)
        {
            for (float t = 0f; t < s; t += Mathf.Max(Time.deltaTime, .01f)) yield return null;
        }

        private static IEnumerator Until(Func<bool> done, string what, float patience = 40f)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}, chapter {Log.chapter}, task {PawStory.Now(Log)}, talk {PearlTalk.IsOpen}, stage {PearlStage.IsOpen}, panel {PearlPanel.IsOpen}, telling {(Town ? Town.Telling : false)}, free {SeaNow.Free}, hero {Hero}");
                yield return null;
            }
        }

        // ---- somebody who plays ------------------------------------------------------------------------------------------------------------

        private static void Stand(Vector2 feet) => ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, HeroRoom.Near(feet - WorldBodies.HeroFeet));

        /// <summary>What the E key does here and now: the game's own choice among everything near the hero.</summary>
        private static string PressE(string only)
        {
            var choice = typeof(InteractionManager).GetMethod("PickClosest", Any)!.Invoke(InteractionManager.Instance, new object[] { PlayerStats.Instance.transform.position });
            if (choice == null) return null;
            var owner = (MonoBehaviour)choice.GetType().GetField("owner", Any)!.GetValue(choice);
            string name = owner.name == "Talk" ? owner.transform.parent.name : owner.name;
            if (only == name) ((Action)choice.GetType().GetField("onInteract", Any)!.GetValue(choice))();
            return name;
        }

        private static IEnumerator Use(string name, Vector2 feet)
        {
            Stand(feet);
            yield return Until(() => SeaNow.Free && Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Any(one => one.name == name && one.Near), name, 15f);
            yield return Seconds(.1f);
            string did = PressE(name);
            if (did != name)
                Assert.Fail($"E is for {did ?? "nothing"} there and not for {name}: hero {Hero}, day {SeaSaveBridge.Day}, hour {SeaNow.Hour:0.00}, crossing {Log.crossing} of day {Log.ferryDay}, world free {SeaNow.Free}, still {MenuPause.GameStandsStill}, " +
                    $"curtain {SceneCurtain.Covers}, telling {SeaNow.Telling}, keys held back {OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys}, error {ErrorModalController.IsVisible}, fishing {FantasyMerchant.Fishing.FishingLakePlaySession.IsActive}, " +
                    "near " + string.Join(" ", Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Where(one => one.Near).Select(one => one.name)));
        }

        /// <summary>Beside somebody: where the hero has room and E is for them, not for a door or for whoever else is there.</summary>
        private static Vector2 Free(Vector2 at, SeaSpot whose = null)
        {
            bool Good(Vector2 step) => HeroRoom.Fits(at + step - WorldBodies.HeroFeet) && (!whose || HeroRoom.Answers(whose, at + step - WorldBodies.HeroFeet));
            foreach (var step in new Vector2[] { new(0f, -.9f), new(.9f, -.4f), new(-.9f, -.4f), new(1.2f, .3f), new(-1.2f, .3f), new(0f, 1f) }) if (Good(step)) return at + step;
            for (int i = 0; i < 48; i++)
            {
                float turn = (i % 16 - 4) * Mathf.PI / 8f, far = .8f + i / 16 * .4f;
                var step = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far + WorldBodies.HeroFeet;
                if (Good(step)) return at + step;
            }
            return at + new Vector2(0f, -.9f);
        }

        /// <summary>To somebody who stands, and round to their other side when E is for somebody or something else there.</summary>
        private static void Beside(TownFolk one)
        {
            if (!one.Moves && (Vector2.Distance(Hero, one.At) > 1.6f || SeaNow.Free && !one.Spot.Near)) Stand(Free(one.At, one.Spot));
        }

        private static IEnumerator TalkTo(string who)
        {
            TownFolk one = null;
            yield return Until(() => (one = Town.Who(who)) != null, who, 10f);
            float from = Time.realtimeSinceStartup;
            while (!one.Picture.enabled || !one.Spot.Near)
            {
                if (!one.Picture.enabled) break;                                    // asleep somewhere high: E is for the place below
                Beside(one);
                Assert.Less(Time.realtimeSinceStartup - from, 20f, $"{who} cannot be talked to: at {one.At} of {one.Home}, on the way {one.Moves}, hero {Hero}, chapter {Log.chapter}, task {PawStory.Now(Log)}");
                yield return null;
            }
            if (!one.Picture.enabled) yield return Use("Bed_" + who, Free(one.At));
            else Assert.AreEqual("Folk_" + who, PressE("Folk_" + who), $"beside {who} E talks to somebody else");
            yield return null;
        }

        /// <summary>Every told scene and every line since the test began, in the order in which they came.</summary>
        private static readonly List<string> Told = new();

        private static void Follow(string first, string then)
        {
            int at = Told.IndexOf(first);
            Assert.GreaterOrEqual(at, 0, "never told: " + first);
            Assert.AreEqual(then, Told.ElementAtOrDefault(at + 1), "after: " + first);
        }

        /// <summary>Reads on, answers with the first answer, goes home from panels, walks where a shadow is to walk, until this is so.</summary>
        private static IEnumerator PlayOn(Func<bool> done, string what, int answer = 0, int ending = 1, float patience = 150f)
        {
            float from = Time.realtimeSinceStartup;
            PawPanel over = null;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}, chapter {Log.chapter}, task {PawStory.Now(Log)}, at {Log.at}, talk {PearlTalk.IsOpen}, said {SeaTalk.Shown}, free {SeaNow.Free}, hour {SeaNow.Hour}, stage {PearlStage.IsOpen}, panel {PearlPanel.Now<PawPanel>()}, walker {(PawWalker.Live ? PawWalker.Live.At.ToString() : "-")}");
                NobodyInAWall();
                if (PearlStage.IsOpen)
                {
                    if (Told.Count == 0 || Told[^1] != PearlStage.Scene) Told.Add(PearlStage.Scene);
                    if (PearlStage.Age < PearlStage.Length - .1f) PearlStage.Jump(PearlStage.Length - .05f);
                }
                else if (SeaTalk.IsOpen) SeaTalk.Press();
                else if (PearlTalk.IsOpen)
                {
                    if (PearlTalk.Line is { } line && (Told.Count == 0 || Told[^1] != line)) Told.Add(line);
                    if (PearlTalk.Choices > 0) PearlTalk.Choose(Mathf.Min(answer, PearlTalk.Choices - 1));
                    else PearlTalk.Press();
                }
                else if (PearlPanel.Now<PawChoice>() is { } choice)
                {
                    if (over != choice) choice.Pick(ending);
                    else choice.Accept();
                    over = choice;
                }
                else if (PearlPanel.Now<PawBoard>()) PawBoard.Take(true);
                else if (PearlPanel.Now<PawBells>() is { } bells)
                {
                    if (Log.Listening) bells.Go(Log.bellDirection);
                }
                else if (PearlPanel.Now<PawVisit>()) PearlPanel.Shut();
                else if (PawWalker.Live) Follow(PawWalker.Live);
                yield return null;
            }
        }

        private static readonly Queue<Vector2> corners = new();
        private static (PawWalker Who, Vector2 Goal, Vector2 At) led;

        // Whoever walks as a shadow or in a dream goes to what glows, and presses E there. They keep to the way they chose: looked for anew at every step, it can lead to and fro
        // between two places for ever.
        private static void Follow(PawWalker walker)
        {
            if (walker.Dreams && PawDreamPlayer.Push(walker)) return;
            var open = walker.Spots.Where(one => one.Open == null || one.Open()).ToList();
            if (open.Count == 0) return;
            var goal = open[0];
            if (walker.Near == goal) { walker.Press(); return; }
            float gone = (led.At - walker.At).sqrMagnitude;
            if (led.Who != walker || led.Goal != goal.At || gone < 1e-6f || gone > 1f || corners.Count == 0)      // something else to go to, no farther this way, or put down elsewhere
            {
                corners.Clear();
                foreach (var one in PawLand.Own.Ways.Find(walker.At, goal.At)) corners.Enqueue(one);
            }
            while (corners.Count > 1 && (corners.Peek() - walker.At).sqrMagnitude < .05f) corners.Dequeue();
            led = (walker, goal.At, walker.At);
            walker.Walk(1f / 30f, (corners.Peek() - walker.At).normalized);
        }

        private static void NobodyInAWall()
        {
            if (!Town) return;
            foreach (var one in Town.Everybody)
                if (one.Picture.enabled && one.gameObject.activeSelf) Assert.IsTrue(PawLand.Own.Open(one.At, 0f), $"{one.Id} stands in something at {one.At}");
        }

        private static IEnumerator Settle(string what, int answer = 0, int ending = 1) => PlayOn(() => !Town.Tale.Busy && !Town.Telling && !PearlPanel.IsOpen && !PearlTalk.IsOpen, what, answer, ending);

        // ---- the first crossing ------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(600000)]
        public IEnumerator TheFirstTicket_TheBells_AndTheHarbor()
        {
            yield return Begin(8);
            var log = Log;
            log.unlocked = true;
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", PawPier.FirstPlank - WorldBodies.HeroFeet);
            yield return Until(() => Here("LakeZone") && Object.FindFirstObjectByType<PawPier>(), "the lake");
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Foggy);
            Hour(8);
            yield return Until(() => log.crossing == CrossingState.PrintAtDoor, "the prints", 20f);
            yield return Use("Prints", PawPier.FirstPlank);
            Assert.AreEqual(CrossingState.TicketHeld, log.crossing);
            var pier = Object.FindFirstObjectByType<PawPier>();
            yield return PlayOn(() => !pier.Busy && log.Is(PawSeen.Printed) && SeaNow.Free, "the ticket");
            Hour(14);
            Stand(PawPier.Lamp + new Vector2(0f, -.9f));
            yield return Seconds(1f);
            Assert.IsFalse(Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Any(one => one.name == "PutOut" && one.Near), "the boat comes before three");
            Hour(15);
            int gold = Ledger.Gold;
            yield return Use("PutOut", PawPier.Lamp + new Vector2(0f, -.9f));
            yield return PlayOn(() => Here(PawHarbor.Scene) && Town, "the way over");
            Assert.AreEqual(gold, Ledger.Gold, "the first ride is free");
            Assert.AreEqual((1, 1, CrossingState.AtHarbor), (log.chapter, log.crossingsDone, log.crossing));
            yield return PlayOn(() => log.Is(PawSeen.Arrived) && !Town.Tale.Busy, "the welcome");
            Assert.IsTrue(log.Met(PawCat.Tansy) && log.Met(PawCat.Kitten));
            Assert.AreEqual(6, Object.FindFirstObjectByType<PawBoards>().Worn, "the boards on the screen wear the harbor's frames");
            yield return Use("HarborBell", PawMap.HarborBell + new Vector2(0f, -1.1f));
            yield return PlayOn(() => Here("LakeZone"), "the way home");
            Assert.IsFalse(log.inside);
            Assert.Less(Vector2.Distance(Hero, PawPier.Ashore), 1.5f);
            Assert.IsNull(GameObject.Find("HarborFrame"), "the harbor's frames came home with the hero");
        }

        // ---- the houses --------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(600000)]
        public IEnumerator EveryHouse_CanBeEnteredAndLeft()
        {
            yield return Over(18, log => log.chapter = 4);
            foreach (var one in PawMap.Doors)
            {
                var door = one;
                yield return Use(door.Room == "tally" ? "TallyDoor" : "Door" + door.House, door.At + new Vector2(0f, -.25f));
                yield return Until(() => Town.Room != null && !Town.Telling && SeaNow.Free, "the room " + door.Room, 15f);
                Assert.AreEqual(door.Room, Town.Room.Name);
                Assert.IsTrue(Town.Room.View.Contains(Hero), door.Room);
                Assert.IsTrue(Camera.main.transform.position.y > 60f, "the eye stayed in the street");
                yield return Use("WayOut_" + door.Room, Town.Room.Door + Vector2.up * .15f);         // as far down as the wall lets one walk
                yield return Until(() => Town.Room == null && !Town.Telling && SeaNow.Free, "the street before " + door.Room, 15f);
                Assert.Less(Vector2.Distance(Hero, door.At), 1.2f, door.Room);
                Assert.IsTrue(PawGround.Open(Hero, .1f), $"in a wall before {door.Room} at {Hero}");
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator WallsAndWater_StopTheHero_AndNeighboursTalk()
        {
            yield return Over(18);
            // From dry ground to the water, to the wall of the terrace, into a house: something hard lies between.
            foreach (var (from, to, what) in new[] { (PawMap.Arrival, new Vector2(-1f, -12f), "the water of the bay"), (new Vector2(-24f, 8.4f), new Vector2(-24f, 13.6f), "the wall"), (new Vector2(-22.6f, -.6f), new Vector2(-22.6f, 5f), "the Tally House"),
                         (new Vector2(18.2f, -5.2f), new Vector2(20.2f, -5.2f), "the brook"), (new Vector2(18.6f, -2.6f), PawMap.Pool, "the pool"), (new Vector2(7.9f, -.4f), new Vector2(7.9f, 2.4f), "the cupcake") })
                Assert.IsTrue(Physics2D.LinecastAll(from - WorldBodies.HeroFeet, to - WorldBodies.HeroFeet).Any(hit => hit.collider.CompareTag(WorldMovementTagDefinitions.Solid) && !hit.collider.isTrigger), what);
            foreach (var one in PawNeighbours.All)
            {
                var folk = GameObject.Find("Folk_" + one.Id).GetComponent<TownFolk>();
                yield return Until(() =>
                {
                    Beside(folk);
                    return folk.Spot.Near;
                }, one.Name, 20f);
                Assert.AreEqual("Folk_" + one.Id, PressE("Folk_" + one.Id), one.Name);
                yield return Until(() => PearlTalk.IsOpen, one.Name + " to speak", 5f);
                yield return PlayOn(() => !PearlTalk.IsOpen && SeaNow.Free, one.Name);
            }
        }

        // ---- the fair ----------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator TheWheelAndTheCarousel_CarryTheHero_AndLetThemGoWhereTheyGotOn()
        {
            yield return Over(19);
            foreach (var (name, feet) in new[] { ("RideWheel", PawMap.Wheel + new Vector2(.2f, -1f)), ("RideRound", PawMap.Carousel + new Vector2(0f, -2.2f)) })
            {
                yield return Use(name, feet);
                yield return Until(() => PawFair.Riding, name, 10f);
                Assert.IsFalse(PlayerStats.Instance.GetComponent<PlayerController>().CanMove, name + ": the hero could walk off in the air");
                yield return Until(() => !PawFair.Riding && SeaNow.Free, name + " to stop", 90f);
                Assert.IsTrue(PlayerStats.Instance.GetComponent<PlayerController>().CanMove, name + ": the hero cannot walk any more");
                Assert.IsTrue(PawGround.Open(Hero, .1f), $"{name} left the hero in something at {Hero}");
                Assert.Less(Vector2.Distance(Hero, feet), 2.5f, name);
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheShow_IsAnotherOneEveryEvening_AndNobodyStandsStill()
        {
            yield return Over(19);
            Stand(PawMap.Plaza + new Vector2(0f, -2f) - WorldBodies.HeroFeet);
            var show = Town.Show;
            var seen = new HashSet<PawAct>();
            for (int evening = 0; evening < PawShow.Evenings; evening++)
            {
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(Elapsed + evening);
                Hour(19);
                var act = PawShow.ActOf(SeaSaveBridge.Day, Town.Air);
                yield return Until(() => show.Now == act, act + " to begin", 10f);
                Assert.IsTrue(seen.Add(act), act + " twice in a week");
                Assert.Greater(show.Cast, 0, act + ": the stage is empty");
                yield return Seconds(1f);
                var all = Town.GetComponentsInChildren<SpriteRenderer>().Where(one => one.transform.parent && (one.transform.parent.name == "ShowStage" || one.transform.parent.name.StartsWith("Act_", StringComparison.Ordinal))).ToList();
                Assert.Greater(all.Count, 0, act.ToString());
                var before = all.Select(one => (one.transform.position, one.sprite)).ToList();
                var moved = new HashSet<int>();
                for (float t = 0f; t < 9f; t += Time.deltaTime)
                {
                    yield return null;
                    for (int i = 0; i < all.Count; i++)
                    {
                        Assert.NotNull(all[i].sprite, act + ": " + all[i].name + " has no picture");
                        Assert.Less(Vector2.Distance(all[i].transform.position, PawMap.Stage), 7f, act + ": " + all[i].name + " ran away");
                        if (all[i].transform.position != before[i].position || all[i].sprite != before[i].sprite) moved.Add(i);
                    }
                }
                Assert.Greater(moved.Count, 0, act + ": nobody moves");
                if (act != PawAct.Dance)
                {
                    Assert.IsTrue(PressE("Clap") != null, act + ": nothing to do on the plaza");
                    yield return Seconds(.3f);
                }
            }
            Hour(22);
            yield return Until(() => show.Now == PawAct.None, "the evening to end", 10f);
            Assert.AreEqual(0, show.Cast);
        }

        // ---- the save and the clock --------------------------------------------------------------------------------------------------------

        /// <summary>Through the game's own save file, as the pause menu writes it: the harbor, the day and the show of that evening come back, and the hero is at home.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator ASaveMadeInTheHarbor_BringsEverythingBack_AndTheHeroHome()
        {
            yield return Over(19, log =>
            {
                (log.chapter, log.at, log.tokens, log.snacks, log.letters, log.naps, log.crossingsDone) = (3, "register", 17, 2, 1, 1, 4);
                log.Solve(0, true, SeaSaveBridge.Day);
                PawDew.Take(log, 5);
                log.Chat(PawCat.Kettle);
            });
            yield return Until(() => Town.Show.Now != PawAct.None, "the show", 10f);
            var act = Town.Show.Now;
            int day = SeaSaveBridge.Day;
            string harbor = JsonUtility.ToJson(Log), file = JsonUtility.ToJson(save.CaptureCurrentState());

            var other = JsonUtility.FromJson<GameSaveFile>(file);
            (other.currentDay, other.totalGameDaysElapsed, other.longBlue) = (2, 1, null);
            save.ApplySaveFile(other);
            Assert.IsFalse(Log.unlocked, "another game knows nothing of the harbor");
            Assert.AreNotEqual(day, SeaSaveBridge.Day);

            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(file));
            Assert.AreEqual(harbor, JsonUtility.ToJson(Log));
            Assert.AreEqual(day, SeaSaveBridge.Day);
            Hour(19);
            Assert.AreEqual(act, PawShow.ActOf(SeaSaveBridge.Day, Town.Air), "the same evening has the same show");

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            Quiet();
            yield return Until(() => !Log.inside, "the boat to have brought everybody back", 30f);
            Assert.AreEqual(CrossingState.Returned, Log.crossing);
            Assert.AreEqual((3, 17, 2, 4), (Log.chapter, Log.tokens, Log.snacks, Log.crossingsDone), "nothing got lost on the way");
        }

        // ---- the whole story ---------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(1200000)]
        public IEnumerator TheWholeStory_UntilHeSaysHisName([Values(0, 1, 2)] int ending)
        {
            yield return Over(18);
            for (int step = 0; step < 90 && !Log.finalSeen && Log.ending != PawEnding.Keep; step++)
            {
                var task = PawStory.Now(Log);
                int chapter = Log.chapter;
                var log = Log;
                if (task == PawTask.None)
                {
                    Assert.Less(log.chapter, PawLog.Chapters, "the story stands still at the end");
                    // The next evening: home, and back with the next boat.
                    (log.crossingsDone, log.dewThisVisit) = (log.crossingsDone + 1, 0);
                    log.askedDay = new int[PawLog.Questions];
                    yield return ToTown();
                    continue;
                }
                switch (task)
                {
                    case PawTask.Meet:
                        foreach (string who in new[] { PawPeople.Biscuit, PawPeople.Purl, PawPeople.Kettle, PawPeople.Oar, PawPeople.Sal })
                        {
                            yield return TalkTo(who);
                            yield return Settle("hello from " + who);
                        }
                        break;
                    case PawTask.Bells:
                        yield return Use("NinthBell", PawMap.NinthBell + new Vector2(0f, -.7f));
                        yield return Settle("the bells");
                        break;
                    case PawTask.Doors:
                        foreach (int which in PawStory.Printed)
                        {
                            yield return Use("Print" + which, PawMap.Houses[which].At + new Vector2(0f, -.7f));
                            yield return Settle("the doors");
                        }
                        break;
                    case PawTask.Dew:
                    case PawTask.Join:
                        int pair = chapter == 1 ? 0 : chapter - 2;
                        foreach (int drop in new[] { pair * 2 + 1, pair * 2 + 2 }) if (!PawDew.Holds(log, drop)) Assert.IsTrue(PawDew.Take(log, drop), $"no room for word {drop}");
                        PawPage.Show();
                        yield return null;
                        var page = PearlPanel.Now<PawPage>();
                        Assert.NotNull(page);
                        page.Hold(pair * 2 + 1);
                        page.Hold(pair * 2 + 2);
                        PearlPanel.Shut();
                        Assert.IsTrue(PawDew.Known(log, pair), "the two words do not join");
                        yield return Seconds(.2f);
                        break;
                    case PawTask.Bye: case PawTask.Shop: case PawTask.Same: case PawTask.Final: yield return TalkTo(PawPeople.Kitten); yield return Settle(task.ToString()); break;
                    case PawTask.Smudge: case PawTask.WalkA: case PawTask.SmudgeAgain: case PawTask.WalkB:
                        if (SeaNow.Hour < 19f) { Hour(19); yield return Seconds(1.5f); }
                        yield return TalkTo(PawPeople.Smudge);
                        yield return Settle(task.ToString());
                        break;
                    case PawTask.Register:
                        // She takes one in with her, and there lies the book.
                        yield return TalkTo(PawPeople.Tansy);
                        yield return Until(() => Town.Inside && !Town.Telling && SeaNow.Free, "the Tally House", 15f);
                        yield return Use("Register", PawRooms.Register + new Vector2(0f, -.9f));
                        yield return Settle("the Landing Register");
                        break;
                    case PawTask.TansyTold: case PawTask.Circle: case PawTask.Dream: case PawTask.Choose: case PawTask.Later: yield return TalkTo(PawPeople.Tansy); yield return Settle(task.ToString(), 0, ending); break;
                    case PawTask.Drawer:
                        if (!Town.Inside)
                        {
                            yield return Use("TallyDoor", PawMap.Doors[0].At + new Vector2(0f, -.25f));
                            yield return Until(() => Town.Inside && !Town.Telling && SeaNow.Free, "the Tally House", 15f);
                        }
                        yield return Use("Drawer", PawRooms.Drawer + new Vector2(0f, -.8f));
                        yield return Settle("the drawer");
                        yield return Use("WayOut_tally", PawRooms.Tally.Door);
                        yield return Until(() => Town.Room == null && !Town.Telling && SeaNow.Free, "the street", 15f);
                        break;
                    case PawTask.Twins: yield return TalkTo(log.Is(PawSeen.Sal) ? PawPeople.Pepper : PawPeople.Sal); yield return Settle("the twins"); break;
                    case PawTask.Thimble: yield return TalkTo(PawPeople.Thimble); yield return Settle("Thimble"); break;
                    case PawTask.OarBook: case PawTask.OarWays: yield return TalkTo(PawPeople.Oar); yield return Settle("Oar"); break;
                    case PawTask.AskOne: case PawTask.AskTwo: case PawTask.AskThree:
                        int question = task == PawTask.AskOne ? 0 : task == PawTask.AskTwo ? 1 : 2;
                        Assert.IsTrue(PawPage.Knows(question), "the clues are not there: " + question);
                        PawPage.Show(PawPage.Tab.Clues);
                        yield return null;
                        page = PearlPanel.Now<PawPage>();
                        page.Begin(question);
                        page.Pick(PawWords.Keys[question].One);
                        page.Pick(PawWords.Keys[question].Other);
                        page.Say(PawWords.Keys[question].Answer);
                        page.Try();
                        PearlPanel.Shut();
                        Assert.IsTrue(log.Solved(question), "the right answer is not taken");
                        yield return Seconds(.2f);
                        break;
                    default: Assert.Fail("nobody knows what to do with " + task); break;
                }
                Assert.IsTrue(Log.finalSeen || PawStory.Now(Log) != task || Log.chapter != chapter || task is PawTask.Twins or PawTask.Dream, $"{task} in chapter {chapter} does not go on");
            }
            if (ending != 1)
            {
                Assert.AreEqual(ending == 0 ? PawEnding.Break : PawEnding.Keep, Log.ending);
                Assert.AreEqual(PawLog.Chapters, Log.chapter);
                Assert.AreEqual(ending == 0, Log.finalSeen);
                Assert.AreEqual(ending == 0, Log.nibNamed);
                Assert.AreEqual(ending == 0, Log.charmGiven);
                Assert.AreEqual(PawTask.None, PawStory.Now(Log));
                yield break;
            }
            Assert.IsTrue(Log.finalSeen && Log.nibNamed && Log.charmGiven);
            Assert.AreEqual((PawEnding.Choose, PawLog.Chapters), (Log.ending, Log.chapter));
            Assert.AreEqual(63, Log.clues, "not every clue was found");
            // The pages of The Empty Seat, each once and in its place.
            CollectionAssert.AreEqual(new[] { PawSeat.Shop, PawSeat.Cloth, PawSeat.Crate, PawSeat.Paper, PawSeat.Bowl }, Told.Where(PawSeat.All.Contains));
            Follow("[He leans on your arm and is asleep at once. After a while you move. One eye opens.]", PawSeat.Shop);
            Follow(PawSeat.Shop, "Another loss for the shop.");
            Follow(PawWords.Lines("c3_same").Last().Words, PawSeat.Cloth);
            Follow("[Water spills into the print.]", "I nearly copied that print on to a sheet of paper. In the end I kept the paper to wrap fish in.");
            Follow("Then stay until it isn’t.", PawSeat.Crate);
            Follow(PawSeat.Crate, "I know what the seat costs.");
            Follow(PawScenes.Names, PawSeat.Paper);
            Follow(PawSeat.Bowl, "I can hold it with both hands now.");
            // He is called by it from now on, and a save keeps all of it.
            yield return Seconds(.5f);
            Assert.AreEqual(PawWords.Nib, PawPeople.Called(PawPeople.Kitten));
            string kept = JsonUtility.ToJson(Log);
            save.SaveGame();
            Assert.AreEqual(kept, JsonUtility.ToJson(SeaSaveBridge.Now.Paw));
        }

        // ---- the pages of The Empty Seat ---------------------------------------------------------------------------------------------------------

        /// <summary>Whoever does not sit down is not told what it is like. Whoever does pays nothing and gets nothing.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheSmallestShop_IsPaidWithALap([Values(0, 1)] int answer)
        {
            yield return Over(18, log => { log.chapter = 2; log.crossingsDone = 2; Meet(log); Know(log, 0); });
            Assert.AreEqual(PawTask.Shop, PawStory.Now(Log));
            int gold = Ledger.Gold, tokens = Log.tokens;
            yield return TalkTo(PawPeople.Kitten);
            yield return Settle("the shop", answer);
            Assert.AreEqual(answer == 0 ? 1 : 0, Told.Count(one => one == PawSeat.Shop));
            Assert.AreEqual(answer == 0 ? 1 : 0, Told.Count(one => one == "Another loss for the shop."));
            Assert.AreEqual((true, answer == 0), (Log.Is(PawSeen.Shop), Log.Is(PawSeen.SatDown)));
            Assert.AreEqual((gold, tokens), (Ledger.Gold, Log.tokens));
            Assert.AreEqual(PawTask.Smudge, PawStory.Now(Log), "the story goes on in the same way");
        }

        /// <summary>The cloth is folded for everybody; the clue in the bowl is for whoever has put its two words together.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheClueOfTheBowl_ComesAfterTheFoldedCloth([Values(true, false)] bool known)
        {
            const string Teeth = "[There are two small teeth marks on the ear of the bowl. They fit the little gap that shows when he smiles.]";
            yield return Over(18, log =>
            {
                (log.chapter, log.crossingsDone) = (3, 3);
                Meet(log);
                Know(log, 0);
                Know(log, 1);
                log.solved |= 1;
                foreach (int seen in new[] { PawSeen.Shop, PawSeen.Asked, PawSeen.Register, PawSeen.Drawer, PawSeen.Sal, PawSeen.Pepper, PawSeen.Thimble }) log.Set(seen);
                log.dewThisVisit = 0;       // three drops for each visit: these two were heard on another one
                if (known) Know(log, 5);
            });
            Assert.AreEqual(PawTask.Same, PawStory.Now(Log));
            yield return TalkTo(PawPeople.Kitten);
            yield return Settle("the same bowl");
            Follow(PawWords.Lines("c3_same").Last().Words, PawSeat.Cloth);
            Assert.AreEqual(known, Told.Contains(Teeth));
            if (known) Follow(PawSeat.Cloth, Teeth);
            Assert.IsTrue(Log.Is(PawSeen.Same));
            Assert.AreEqual(PawTask.OarBook, PawStory.Now(Log));
        }

        /// <summary>Four answers: names in the book, a paper that is moved, a journal that is moved, and a joke in a boat.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator EachOfTheFourAnswers_HasItsOwnPage([Values(0, 1, 2, 3)] int answer)
        {
            yield return Over(19, log =>
            {
                (log.chapter, log.crossingsDone, log.dreamDone) = (5, 5, true);
                Meet(log);
                for (int i = 0; i < 4; i++) Know(log, i);
                for (int i = 0; i < PawLog.Questions; i++) log.solved |= 1 << i;
                log.Set(PawSeen.Circle);
            });
            Assert.AreEqual(PawTask.Choose, PawStory.Now(Log));
            yield return TalkTo(PawPeople.Tansy);
            yield return Settle("the answer", 0, answer);
            string page = new[] { null, PawSeat.Paper, PawSeat.Lap, null }[answer];
            CollectionAssert.AreEqual(page == null ? new string[0] : new[] { page }, Told.Where(PawSeat.All.Contains));
            Assert.AreEqual(new[] { PawEnding.Break, PawEnding.Choose, PawEnding.Keep, PawEnding.None }[answer], Log.ending);
            Assert.AreEqual((answer == 3 ? 5 : PawLog.Chapters, answer == 3 ? "later" : ""), (Log.chapter, Log.at));
            Assert.AreEqual(answer < 2 ? PawTask.Final : answer == 3 ? PawTask.Later : PawTask.None, PawStory.Now(Log));

            if (answer < 2)
            {
                // His own evening comes for the first two, and it comes once.
                Told.Clear();
                Assert.AreEqual(PawWords.Kitten, PawPeople.Called(PawPeople.Kitten));
                yield return TalkTo(PawPeople.Kitten);
                yield return Settle("his name", 0, answer);
                CollectionAssert.AreEqual(new[] { PawSeat.Bowl }, Told.Where(PawSeat.All.Contains));
                Follow(PawSeat.Bowl, "I can hold it with both hands now.");
                Follow("Hello. My name is Nib.", "And you?");
                Follow("And you?", "[You bend down and whisper it into his ear. The soup boils over at the same moment.]");
                Assert.IsTrue(Log.finalSeen && Log.nibNamed && Log.charmGiven);
                Assert.AreEqual(PawWords.Nib, PawPeople.Called(PawPeople.Kitten));
                Told.Clear();
                yield return TalkTo(PawPeople.Kitten);
                yield return Settle("another talk", 0, answer);
                CollectionAssert.DoesNotContain(Told, PawSeat.Bowl);
            }
            Told.Clear();
            Town.Home();
            yield return PlayOn(() => Here("LakeZone"), "the way home");
            CollectionAssert.AreEqual(answer == 3 ? new[] { PawSeat.Joke } : new string[0], Told.Where(PawSeat.All.Contains));
            Assert.AreEqual(CrossingState.Returned, Log.crossing);
            Assert.AreEqual(answer == 3 ? "later" : "", Log.at, "the question still waits");
        }

        /// <summary>At the shelter: from ten until six, on the days after the stamp was broken. They speak in the fog; under a clear sky they only draw.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheTwins_DrawInTheSand_AndSpeakOnlyInTheFog([Values(true, false)] bool fog)
        {
            yield return Begin(9);
            (Log.unlocked, Log.chapter, Log.ending, Log.endingDay, Log.crossingsDone) = (true, PawLog.Chapters, PawEnding.Break, SeaSaveBridge.Day - 1, 6);
            Meet(Log);
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", PawShelter.At + new Vector2(-.4f, -1.4f) - WorldBodies.HeroFeet);
            yield return Until(() => Here("LakeZone") && Object.FindFirstObjectByType<PawShelter>(), "the lake");
            WeatherSystem.DebugForceWeatherGlobally(fog ? WeatherType.Foggy : WeatherType.Sunny);
            var sand = Object.FindFirstObjectByType<PawSand>();
            bool There() => Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Any(one => one.name == "Twins" && one.Near);
            Hour(fog ? 9 : 18, fog ? 59 : 1);
            Stand(PawShelter.At + new Vector2(-.4f, -1.4f));
            yield return Seconds(.5f);
            Assert.IsFalse(There(), fog ? "one minute to ten" : "one minute after six");
            Assert.AreEqual((0f, 0f), sand.Drawn);
            Hour(fog ? 10 : 17, fog ? 0 : 58);
            Stand(PawShelter.At + new Vector2(-.4f, -1.4f));
            yield return Until(There, "the twins", 10f);
            Assert.AreEqual((0f, 0f), sand.Drawn);
            Told.Clear();
            Assert.AreEqual("Twins", PressE("Twins"));
            yield return Until(() => sand.Drawn == (1f, 1f), "the two pictures", 10f);
            Picture("Sand" + (fog ? "Fog" : "Clear"));
            foreach (string part in new[] { "Sun", "Bridge" }) Assert.IsTrue(sand.transform.Find(part).GetComponent<SpriteRenderer>().sprite, part);
            yield return PlayOn(() => !PearlTalk.IsOpen, "what they say");
            const string Why = "If we know the way here by now, why do we still have to draw the bridge?";
            Assert.AreEqual(fog, Told.Contains(Why));
            if (fog) Follow(Why, "So that we know the next time which way we want to go home.");
            Hour(18, 1);
            yield return Until(() => sand.Drawn == (0f, 0f), "the sand without them", 10f);
        }

        /// <summary>On the morning after his name the pale plank purrs, the time after that it shows a cloth, and from then on it only purrs. It gives nothing.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator ThePalePlank_PurrsOnceHisNameIsKnown_AndShowsTheClothTheSecondTime()
        {
            yield return Begin(9);
            (Log.unlocked, Log.chapter, Log.ending, Log.endingDay, Log.crossingsDone, Log.finalSeen, Log.nibNamed) = (true, PawLog.Chapters, PawEnding.Break, SeaSaveBridge.Day - 1, 6, true, true);
            Meet(Log);
            Log.Set(PawSeen.Plank);
            (Log.day, Log.ferryDay, Log.crossing) = (SeaSaveBridge.Day, SeaSaveBridge.Day, CrossingState.Returned);      // home with the boat; no new prints lie there yet
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", PawPier.Pale - WorldBodies.HeroFeet);
            yield return Until(() => Here("LakeZone") && Object.FindFirstObjectByType<PawPier>(), "the lake");
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Sunny);
            int gold = Ledger.Gold;
            foreach (var (talk, print, cloth) in new[] { ("after_print", true, false), ("after_cloth", true, true), (null, true, true) })
            {
                Told.Clear();
                yield return Use("Plank", PawPier.Pale);
                yield return Seconds(.3f);
                yield return PlayOn(() => !PearlTalk.IsOpen, "the plank");
                CollectionAssert.AreEqual(talk == null ? new string[0] : PawWords.Lines(talk).Select(line => line.Words), Told);
                Assert.AreEqual((print, cloth), (Log.afterPrint, Log.afterCloth));
            }
            Assert.AreEqual(gold, Ledger.Gold);
        }

        /// <summary>The world as the hero sees it, for the people who look at the pictures; only in a copy made for tests.</summary>
        private static void Picture(string name)
        {
            if (!Application.companyName.StartsWith("MilkyzStudioQA") || !Camera.main) return;
            var screen = new RenderTexture(1280, 720, 24);
            var seen = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var (before, active) = (Camera.main.targetTexture, RenderTexture.active);
            Camera.main.targetTexture = RenderTexture.active = screen;
            Camera.main.Render();
            RenderTexture.active = screen;
            seen.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            System.IO.File.WriteAllBytes("Logs/Seat" + name + ".png", seen.EncodeToPNG());
            (Camera.main.targetTexture, RenderTexture.active) = (before, active);
            Object.Destroy(screen);
            Object.Destroy(seen);
        }

        private static void Meet(PawLog log) { for (int i = 0; i < PawLog.Cats; i++) log.Meet((PawCat)i); }

        private static void Know(PawLog log, int pair)
        {
            PawDew.Take(log, pair * 2 + 1);
            PawDew.Take(log, pair * 2 + 2);
            PawDew.Join(log, pair * 2 + 1, pair * 2 + 2);
            Assert.IsTrue(PawDew.Known(log, pair), "the truth of pair " + pair);
        }

        // ---- the last boat -----------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator TheLastBoat_BringsEverybodyHome_AlsoOutOfAHouse()
        {
            yield return Over(22);
            yield return Use("Door20", PawMap.Doors.First(one => one.House == 20).At + new Vector2(0f, -.25f));
            yield return Until(() => Town.Room != null && !Town.Telling && SeaNow.Free, "the cupcake", 15f);
            Hour(23);
            yield return PlayOn(() => Here("LakeZone"), "the last boat");
            yield return Seconds(1f);
            Assert.IsFalse(Log.inside);
            Assert.AreEqual(CrossingState.Returned, Log.crossing);
            Assert.Less(Vector2.Distance(Hero, PawPier.Ashore), 1.5f);
        }
    }

    /// <summary>Pushes the boxes of the dream under the bell, as somebody would who has understood it: the first along its row, the others along their own rows and then up.</summary>
    internal static class PawDreamPlayer
    {
        private const float Net = .2f, Behind = 1.05f, Below = .95f;

        /// <summary>One step of it. False when there is nothing to push, now or any more.</summary>
        public static bool Push(PawWalker walker)
        {
            var stage = GameObject.Find("DreamOne");
            if (!stage || walker.Waits) return false;
            var room = PawRooms.Dream[0];
            var boxes = stage.transform.Cast<Transform>().Where(one => one.name == "Box").Select(one => (Vector2)one.localPosition - room.Middle).ToArray();
            Vector2 feet = walker.At - room.Middle;
            for (int i = 0; i < boxes.Length; i++)
            {
                Vector2 mark = PawDream.Marks[i], box = boxes[i], way = mark - box;
                if (Mathf.Abs(way.x) < .05f && way.y > -1.2f && way.y < .05f) continue;                         // it lies on its mark, or stands above it as a step
                bool along = i == 0 || way.x > .25f;
                Vector2 at = box + (along ? new Vector2(-Behind, 0f) : new Vector2(0f, -Below)), by = along ? Vector2.right : Vector2.up;
                bool behind = along ? feet.x < box.x - .9f && Mathf.Abs(feet.y - box.y) < .25f : feet.y < box.y - .75f && Mathf.Abs(feet.x - box.x) < .25f;
                walker.Walk(1f / 30f, behind ? by : Towards(feet, at, boxes, room));
                return true;
            }
            return false;
        }

        // Around the boxes, never against one.
        private static Vector2 Towards(Vector2 from, Vector2 to, Vector2[] boxes, PawRoom room)
        {
            bool Open(Vector2 at) => room.Floor(at + room.Middle, .3f) && boxes.All(box => Mathf.Abs(at.x - box.x) >= .94f || Mathf.Abs(at.y - box.y) >= .8f);
            var start = Vector2Int.RoundToInt(to / Net);
            var next = new Dictionary<Vector2Int, Vector2Int> { [start] = start };
            var open = new Queue<Vector2Int>(next.Keys);
            while (open.Count > 0)
            {
                var one = open.Dequeue();
                if (((Vector2)one * Net - from).sqrMagnitude < Net * Net) return ((next[one] == one ? to : (Vector2)next[one] * Net) - from).normalized;
                foreach (var step in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down })
                {
                    var there = one + step;
                    if (next.ContainsKey(there) || !Open((Vector2)there * Net)) continue;
                    next[there] = one;
                    open.Enqueue(there);
                }
            }
            return (to - from).normalized;
        }
    }
}
#endif
