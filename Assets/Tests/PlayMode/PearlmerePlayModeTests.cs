#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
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
    /// <summary>Pearlmere as it is played: the song at the rocks, five evenings in the city, both endings, the counter, a save, the last ride home.</summary>
    public sealed class PearlmerePlayModeTests
    {
        // SeaVoyage changes zoom in Update. Measure after camera motion and lighting in LateUpdate.
        [DefaultExecutionOrder(30000)]
        private sealed class TintCheck : MonoBehaviour
        {
            public Exception Failure;
            private void LateUpdate()
            {
                try { DebtJourneyTests.AssertTintCoverage(Camera.main); }
                catch (Exception error) { Failure=error; }
                finally { enabled=false; }
            }
        }

        private static IEnumerator CheckAndCapture(string label)
        {
            var check=Camera.main.gameObject.AddComponent<TintCheck>();
            try
            {
                yield return null;
                Assert.IsFalse(check.enabled,"Missing late camera sample");
                if(check.Failure!=null) throw check.Failure;
                DebtJourneyTests.CaptureWorld(label);
            }
            finally { Object.Destroy(check); }
        }

        private const int Elapsed = 13, Purse = 1000;
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;
        private int pick;

        private static readonly FieldInfo SecondsOfTheHour = typeof(GameBootstrapper).GetField("hourTickTimer", Any);
        private static LedgerSystem Ledger => Object.FindFirstObjectByType<LedgerSystem>();
        private static PearlLog Log => SeaSaveBridge.Now.Pearl;
        private static PearlCity City => PearlCity.Live;
        private static Vector2 Hero => PlayerStats.Instance.transform.position;
        private static bool Seen(Vector2 at) => Camera.main.WorldToViewportPoint(at) is { x: > .02f and < .98f, y: > .02f and < .98f };
        private static bool Here(string scene) => SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers && !SeaCrossing.Busy;

        // ---- how a test begins and ends ----------------------------------------------------------------------------------------------------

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
            sky = Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather;
            Day(Elapsed, hour);
            WeatherSystem.DebugForceWeatherGlobally(weather);
            var log = SeaSaveBridge.Now;
            while (!log.Comes(SeaSaveBridge.Day)) log.seed++;
            log.sunsetDay = SeaSaveBridge.Day;      // the sun goes down in another test
            log.metWake = true;
            Time.captureDeltaTime = 1f / 30f;
            pick = 0;
        }

        /// <summary>In the city, with the story at this step.</summary>
        private IEnumerator Down(string step, Vector2 at, WeatherType weather = WeatherType.Sunny, int hour = 16, Action<PearlLog> more = null)
        {
            yield return Begin(weather, hour);
            (Log.at, Log.trips, Log.inside) = (step, 1, true);
            more?.Invoke(Log);
            ZoneSceneTeleport.LoadSceneWithSpawn(PearlCity.Scene, at);
            yield return Until(() => Here(PearlCity.Scene) && City && SeaNow.Free, "the city");
            yield return Seconds(.4f);
        }

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        private static void Day(int elapsed, int hour)
        {
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(elapsed);
            Hour(hour);
        }

        private static void Hour(int hour, int minute = 0)
        {
            foreach (var game in Object.FindObjectsByType<GameBootstrapper>(FindObjectsInactive.Include, FindObjectsSortMode.None)) SecondsOfTheHour.SetValue(game, minute * 50f / 60f);
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, minute, clock.Day, clock.Month, clock.Year);
        }

        [UnityTest]
        public IEnumerator PlumhollowStreetAndQuayShareOneTrip()
        {
            yield return Begin(WeatherType.Sunny, 15);
            var book = DebtSaveBridge.Current(save);
            var board = typeof(FarlightVisit).GetMethod("Board", Any);
            Assert.True((bool)board.Invoke(book.Visit, new object[] { Elapsed + 1, 1 }));
            // A resumed visit lands at the very same gate without another menu.
            yield return Until(() => Here(PlumTown.Scene) && PlumTown.Live && SeaNow.Free, "river landing");
            yield return Seconds(.5f);
            DebtJourneyTests.CaptureWorld("Gate");
            Assert.True(Seen(Hero));
            Assert.AreEqual(PlumFolk.All.Length, PlumTown.Live.Everybody.Count());
            Assert.NotNull(PlumTown.Live.Who("bao"));
            var keeper = PlumTown.Live.Who("hua");
            PlumTown.Live.Bring(PlumFolk.All[1].At + Vector2.down * 1.2f);
            yield return Until(() => keeper.Spot.Near, "spice merchant");
            keeper.Spot.Use();
            yield return Until(() => Here(PlumTown.Scene) && GameObject.Find("Square"), "spice counter");
            var current = PlumTown.Live.GetComponent<DebtOpening>();
            Assert.True(current.Book.Visit.Met(1),JsonUtility.ToJson(current.Book.Visit));
            Assert.AreEqual(1, current.Book.Visit.Trips);
            Assert.AreEqual(Purse, Ledger.Gold);
        }

        [UnityTest]
        public IEnumerator PlumhollowMeadowsBendAndItsWaterRuns()
        {
            yield return Begin(WeatherType.Sunny, 15);
            Assert.True((bool)typeof(FarlightVisit).GetMethod("Board", Any).Invoke(DebtSaveBridge.Current(save).Visit, new object[] { Elapsed + 1, 1 }));
            yield return Until(() => Here(PlumTown.Scene) && PlumTown.Live && SeaNow.Free, "river landing");
            yield return Seconds(.5f);
            var built = PlumTown.Live.Built;
            var meadow = built.Meadow;
            Assert.Greater(meadow.Plants.Count, 380);
            Assert.True(meadow.Plants.All(one => one.sprite && one.sharedMaterial.GetFloat("_Sway") > .5f && !one.GetComponent<Collider2D>()), "a tuft does not bend, or is hard");
            foreach (var tree in built.Blossoms) Assert.Greater(tree.sharedMaterial.GetFloat("_Sway"), .5f, tree.name);
            Assert.AreEqual(PlumMeadow.Grasses, meadow.Plants[0].sharedMaterial.GetFloat("_Sway"), .001f);
            Assert.AreEqual(1f, GameObject.Find("Ground_Hollow").GetComponent<SpriteRenderer>().sharedMaterial.GetFloat("_Meadow"), "no gusts over the painted grass");
            Assert.AreEqual(4, built.Stream.Waters.Count);
            // On a still and sunny day there is wind in the town all the same, and it comes in gusts.
            float low = 1f, high = 0f;
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                low = Mathf.Min(low, meadow.Blows);
                high = Mathf.Max(high, meadow.Blows);
                yield return null;
            }
            Assert.GreaterOrEqual(low, PlumMeadow.Breeze - .001f);
            Assert.Greater(high - low, .04f);
            Assert.Greater(meadow.Flying, 9);
            if (!Application.companyName.StartsWith("MilkyzStudioQA")) yield break;
            var lens = Camera.main.transform;
            var home = lens.position;
            // Looked at twice, half a second apart: the water has moved on, the crowns and the grass have bent, and the stones lie still.
            var views = new (string Name, Vector2 At)[]
            {
                ("RiverBend", new(-31f, -21f)), ("Brook", new(-25f, 18f)), ("Meadow", new(-41f, 3f)), ("Bay", new(27f, -19f)), ("GardenMeadow", new(38f, 12f)), ("SouthMeadow", new(-18f, -31f)), ("Trees", built.Blossoms[0].transform.position),
            };
            foreach (var (name, at) in views)
            {
                lens.position = new Vector3(at.x, at.y, home.z);
                DebtJourneyTests.CaptureWorld("Wind_" + name + "0");
                yield return Seconds(.5f);
                lens.position = new Vector3(at.x, at.y, home.z);
                DebtJourneyTests.CaptureWorld("Wind_" + name + "1");
                float moved = Moved(name);
                Debug.Log($"[Wind] {name} {moved:P1}");
                Assert.Greater(moved, .015f, name + " stands still");
            }
            lens.position = home;

            static float Moved(string name)
            {
                Texture2D a = new(2, 2), b = new(2, 2);
                a.LoadImage(System.IO.File.ReadAllBytes($"Logs/DebtWind_{name}0.png"));
                b.LoadImage(System.IO.File.ReadAllBytes($"Logs/DebtWind_{name}1.png"));
                Color32[] one = a.GetPixels32(), other = b.GetPixels32();
                int off = 0;
                for (int i = 0; i < one.Length; i++) if (Mathf.Abs(one[i].g - other[i].g) > 10) off++;
                Object.Destroy(a);
                Object.Destroy(b);
                return off / (float)one.Length;
            }
        }

        [UnityTest]
        public IEnumerator FifthLampFollowsFogAndStopsAtNoon()
        {
            yield return Begin(WeatherType.Foggy,8);
            ZoneSceneTeleport.LoadSceneWithSpawn("ForestZone",ForestScenery.Forks[0].At);
            yield return Until(()=>Here("ForestZone") && GameObject.Find("FogLamp4"),"fog lamps");
            Hour(8);
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Foggy);
            var memory=Object.FindFirstObjectByType<FifthLamp>();
            int visit=0;
            foreach(int i in new[]{0,2,0,1,2,3,4})
            {
                var spot=GameObject.Find("FogLamp"+i).GetComponent<SeaSpot>();
                Stand(spot.transform.position+Vector3.down*.6f);
                yield return Until(()=>spot.Near,"approach "+i+" "+SeaNow.Sky+" "+SeaNow.Hour,50);
                spot.Use();
                yield return null;
                if(++visit==2)
                {
                    Assert.Zero(memory.Count);
                    Assert.True(GameObject.Find("QuarryLine").GetComponent<Text>().text.Contains("first lamp"));
                }
            }
            Assert.AreEqual(5,memory.Count);
            Assert.IsTrue(GameObject.Find("QuarryLine").GetComponent<Text>().text.Contains("hammer"));
            for(int i=0;i<10;i++) yield return null;
            Assert.True(GameObject.Find("FallingStone"));
            for(int i=0;i<25;i++) yield return null;
            DebtJourneyTests.CaptureWorld("FifthLamp");
            Hour(12);
            yield return null;yield return null;
            Assert.False(GameObject.Find("FogLamp4").GetComponentInChildren<SpriteRenderer>().enabled);
            Assert.False(GameObject.Find("QuarryCaption").GetComponent<Canvas>().enabled);
        }

        [UnityTest]
        public IEnumerator HeavyRainOpensMintAndFailedStrikeReturnsShovelWear()
        {
            yield return Begin(WeatherType.Sunny, 12);
            ZoneSceneTeleport.LoadSceneWithSpawn("ForestZone", ForestZoneExpandedLayoutRules.WaterZoneLocalPosition+Vector3.down*2);
            yield return Until(()=>Here("ForestZone") && GameObject.Find("BehindTheFalls"),"the falls");
            var journal=DebtSaveBridge.Current(Object.FindFirstObjectByType<SaveSystem>());
            int today=SeaSaveBridge.Day;
            Assert.True(journal.Mint.Dawn(today,true,0));
            Hour(12);
            var spot=GameObject.Find("BehindTheFalls").GetComponent<SeaSpot>();
            Stand(spot.transform.position+Vector3.down*1.8f);
            yield return Until(()=>spot.Near,"the opening",10);
            spot.Use();
            yield return null;
            Assert.True(MineralRoom.Live);
            yield return DebtJourneyTests.Picture("Mint");
            for(int i=0;i<=40;i++)
            {
                var seam=GameObject.Find("Seam"+i).GetComponent<RectTransform>();
                Assert.Less(-seam.anchoredPosition.y+seam.rect.height,963f,"Ore overlaps report "+i);
            }
            var hero=FarmPlotHeroBagBridge.ResolveActiveHeroId();
            if(FarmPlotHeroBagBridge.CountItem("Shovel")==0)
                Assert.True(HeroInventorySystem.Instance.TryAddItem(hero,"Shovel",1));
            Assert.True(FarmToolSystem.TryEquipFromHeroBag("Shovel"));
            EquipmentDurabilityStore.RestoreToMax("Shovel");
            int wear=EquipmentDurabilityStore.GetCurrent("Shovel");
            var button=GameObject.Find("Seam0").GetComponent<Button>();
            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
            button.onClick.Invoke();
            ErrorModalController.Hide();
            Assert.AreEqual(wear,EquipmentDurabilityStore.GetCurrent("Shovel"));
            Assert.AreEqual(3,journal.Mint.Left(0,12));
            yield return null;
            for(int i=0;i<3;i++) button.onClick.Invoke();
            Assert.AreEqual(wear-3,EquipmentDurabilityStore.GetCurrent("Shovel"));
            Assert.AreEqual(1,journal.Mint.Cleared);
            Assert.False(button.interactable);
            Hour(15);
            yield return null;
            Assert.True(button.interactable);
            Hour(0);
            yield return null; yield return null;
            Assert.False(MineralRoom.Live);
        }

        private Dictionary<string, int> homeBeforeJourney;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            PearlStage.Close();
            PearlTalk.Close();
            PearlSong.Close();
            PearlPanel.Shut();
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            if (homeBeforeJourney != null && HouseDecorationSystem.Instance)
                HouseDecorationSystem.Instance.ReplaceVirtualInventoryFromSave(homeBeforeJourney);
            homeBeforeJourney = null;
            original = null;
            var scene = SceneManager.GetActiveScene();
            if (scene.name is not ("Main" or "LakeZone" or "OpenSea" or "Pearlmere" or "Plumhollow" or "ForestZone")) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterPearlmere" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static IEnumerator Seconds(float s)
        {
            for (float t = 0f; t < s; t += Mathf.Max(Time.deltaTime, .01f)) yield return null;
        }

        private static IEnumerator Until(Func<bool> done, string what, float patience = 60f)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}, step {PearlStory.Now(Log)?.Id}");
                yield return null;
            }
        }

        // ---- somebody who plays ------------------------------------------------------------------------------------------------------------

        private static void Stand(Vector2 at) => ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, HeroRoom.Near(at));

        private static void Bag(string id, int count) => Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), id, count), id);

        /// <summary>What the E key does here and now: the game's own choice among everything near the hero. Null when there is nothing. Pressed only for this one, if one is named.</summary>
        private static string PressE(string only = null)
        {
            var choice = typeof(InteractionManager).GetMethod("PickClosest", Any)!.Invoke(InteractionManager.Instance, new object[] { PlayerStats.Instance.transform.position });
            if (choice == null) return null;
            var owner = (MonoBehaviour)choice.GetType().GetField("owner", Any)!.GetValue(choice);
            string name = owner.name == "Talk" ? owner.transform.parent.name : owner.name;
            if (only == null || only == name) ((Action)choice.GetType().GetField("onInteract", Any)!.GetValue(choice))();
            return name;
        }

        /// <summary>To this place, and E as soon as it offers that.</summary>
        private static IEnumerator Use(string name, Vector2 at)
        {
            Stand(at);
            yield return Until(() => SeaNow.Free && Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None).Any(one => one.name == name && one.Near), name, 20f);
            yield return Seconds(.2f);
            Assert.AreEqual(name, PressE(name), "E does something else there");
        }

        // Beside somebody, where there is room for the hero.
        private static Vector2 Free(Vector2 at)
        {
            foreach (var step in new Vector2[] { new(.7f, -.5f), new(-.7f, -.5f), new(1.1f, .5f), new(-1.1f, .5f), new(0f, -.7f) })
                if (HeroRoom.Fits(at + step)) return at + step;
            return at + new Vector2(.7f, -.5f);
        }

        /// <summary>Up to one of the people, and E.</summary>
        private static IEnumerator TalkTo(string who)
        {
            TownFolk one = null;
            yield return Until(() => (one = City.Who(who)) != null, who, 10f);
            float from = Time.realtimeSinceStartup;
            while (true)
            {
                if (!one.Moves && Vector2.Distance(Hero, one.At) > 1.4f) Stand(Free(one.At));
                if (one.Spot.Near) break;
                Assert.Less(Time.realtimeSinceStartup - from, 20f, $"{who} cannot be talked to: at {one.At} of {one.Home}, on the way {one.Moves}, the hero at {Hero}, step {PearlStory.Now(Log)?.Id}, free {SeaNow.Free}, clock {PearlCity.Step}");
                yield return null;
            }
            yield return null;
            Assert.AreEqual("Folk_" + who, PressE(), $"beside {who} E talks to somebody else");
        }

        /// <summary>Reads on, plays every note and tries every answer, until this is so.</summary>
        private IEnumerator PlayOn(Func<bool> done, string what, int ending = 1)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                NobodyInAWall();
                Assert.Less(Time.realtimeSinceStartup - from, 150f, $"waited for {what} in {SceneManager.GetActiveScene().name}, step {PearlStory.Now(Log)?.Id}, talk {PearlTalk.IsOpen}, song {PearlSong.IsOpen}, scene {PearlStage.Scene}, panel {PearlPanel.IsOpen}");
                if (PearlStage.IsOpen)
                {
                    if (PearlStage.Age < PearlStage.Length - .1f) PearlStage.Jump(PearlStage.Length - .05f);
                }
                else if (PearlTalk.IsOpen)
                {
                    if (PearlTalk.Choices > 0) PearlTalk.Choose(pick++ % PearlTalk.Choices);
                    else PearlTalk.Press();
                }
                else if (PearlSong.IsOpen)
                {
                    var (at, start, width) = PearlSong.Bar;
                    if (at > start + .01f && at < start + width - .01f) PearlSong.Press();
                }
                else if (PearlPanel.Now<PearlAsk>() is { } ask) Answer(ask);
                else if (PearlPanel.Now<PearlChoose>() is { } choose) choose.Take(ending);
                yield return null;
            }
        }

        private static void NobodyInAWall()
        {
            if (!City) return;
            foreach (var one in City.Everybody)
                if (one.Picture.enabled) Assert.IsTrue(PearlMap.InHall(one.At) || PearlMap.Open(one.At, 0f), $"{one.Id} swims through a wall at {one.At}");
        }

        // First a name that is wrong, then the right one with its two clues.
        private void Answer(PearlAsk ask)
        {
            var question = (PearlQuestion)typeof(PearlAsk).GetField("question", Any)!.GetValue(ask);
            int before = Log.misses;
            ask.Toggle(question.First);
            ask.Toggle(question.Second);
            ask.Name(question.Names.First(name => name != question.Right));
            ask.Try();
            Assert.AreEqual(before + 1, Log.misses);
            Assert.IsTrue(PearlPanel.IsOpen, "a wrong name was taken for an answer");
            ask.Name(question.Right);
            ask.Try();
            Assert.IsFalse(PearlPanel.Now<PearlAsk>() == ask, "the right answer is not taken");
        }

        /// <summary>Does what the city asks for until the evening is over.</summary>
        private IEnumerator Evening(int round, int ending = 1)
        {
            for (int i = 0; i < 40 && !Log.Told && !PearlStory.Now(Log).Rest; i++)
            {
                var step = PearlStory.Now(Log);
                Assert.AreEqual(round, step.Round, "another evening begins by itself");
                bool hall = PearlMap.InHall(Hero);
                string who = step.Who.FirstOrDefault(one => !City.Tale.Did(step, one));
                bool inside = step.Hall || who != null && PearlMap.InHall(City.Who(who).At);
                if (hall != inside)
                {
                    yield return hall ? Use("ThroneDoor", PearlMap.ThroneDoor + Vector2.up * .4f) : Use("PalaceDoor", PearlMap.PalaceDoor + Vector2.down * .8f);
                    yield return Until(() => PearlMap.InHall(Hero) == inside && SeaNow.Free && !City.Telling, "the door");
                    continue;
                }
                Assert.IsTrue(City.Tale.Target(step) is { } goal && PearlMap.InHall(goal) == inside, step.Id + ": no light over the goal");
                if (who == null) Stand(step.At);
                else yield return TalkTo(who);
                int had = step.Who.Count(one => City.Tale.Did(step, one));
                yield return PlayOn(() => !City.Tale.Busy && !SeaNow.Telling && (Log.Told || PearlStory.Now(Log) != step || step.Who.Count(one => City.Tale.Did(step, one)) > had), step.Id, ending);
                yield return null;
            }
        }

        private IEnumerator GoUp(string scene)
        {
            yield return Use("StairOfAir", PearlMap.Air + new Vector2(0f, -1.2f));
            Assert.IsNotNull(PearlPanel.Now<PearlCard>(), "nobody asks before going up");
            PearlCard.Take();
            yield return PlayOn(() => Here(scene), "the way up");
            yield return Seconds(.3f);
        }

        // ---- the story ----------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(900000)]
        public IEnumerator TheWholeStory_FromTheSongAtTheRocks_ToTheNightTheLakeStoodUp([Values(1, 2)] int ending)
        {
            yield return Begin(WeatherType.Sunny, 17);
            homeBeforeJourney = HouseDecorationSystem.Instance.CopyVirtualInventory();
            foreach (var (id, count) in PearlRules.BreathPearl) Bag(id, count);
            Bag(PearlRules.Shell, 12);
            Assert.IsTrue(SeaSaveBridge.Now.Board(SeaSaveBridge.Day, 10, fare => true));
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt + new Vector2(1.6f, -.3f));
            yield return Until(() => Here(SeaNow.Scene), "the sea");
            var shoal = Object.FindFirstObjectByType<PearlShoal>();
            Assert.IsNotNull(shoal);
            yield return Seconds(.5f);
            Assert.IsNull(shoal.Spot, "she is heard from the other end of the sea");
            typeof(SeaVoyage).GetField("at", Any)!.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 10f));
            yield return Until(() => shoal.Sings && shoal.Spot && shoal.Spot.Near, "the song", 20f);
            yield return Until(() => Seen(PearlShoal.Rock - SeaVoyage.Live.At) && Seen(PearlShoal.Rock - SeaVoyage.Live.At + Vector2.up * 2.6f) && Seen(Hero), "a look at who sings on the rocks", 10f);
            yield return Until(() => PressE("Listen") == "Listen", "somebody to listen to", 10f);
            yield return PlayOn(() => PearlPanel.Now<PearlCard>(), "the way down");
            Assert.AreEqual(PearlStory.Dive, PearlStory.Now(Log).Id);
            Assert.IsTrue(Log.Has(PearlClue.Receipt));
            Assert.AreEqual((0, 0, 12), (PearlMarket.Count("Crystal"), PearlMarket.Count("starfish"), PearlMarket.Count(PearlRules.Shell)), "the pearl is made of two crystals, a starfish and a shell");
            PearlCard.Take();
            yield return PlayOn(() => Here(PearlCity.Scene) && City, "the city");
            yield return Until(() => SeaNow.Free, "the end of the way down");
            Assert.AreEqual(12, PearlMarket.Count(PearlRules.Shell), "the first ride is free");
            Assert.Less(Vector2.Distance(Hero, PearlMap.OldStreet), 1.5f);
            Assert.IsFalse(City.GateOpen);
            Assert.That(SeaNow.Hour, Is.InRange(18f, 18.5f), "an hour on the way");

            yield return Evening(1);
            Assert.IsTrue(City.GateOpen && Log.Missing(PearlDebt.Laughter));
            Assert.Greater(SeaNow.Hour, 20.98f, "the page takes something at one minute to nine");
            Assert.IsTrue(PearlStory.Now(Log).Rest);
            Assert.IsNotNull(City.Tale.Target(PearlStory.Now(Log)), "nothing shows the way home");
            yield return GoUp(LakeNavContext.LakeSceneName);
            Assert.Less(Vector2.Distance(Hero, SeaDock.Ashore + Vector2.left * 1.4f), 1.5f);
            Assert.IsFalse(Log.inside || SeaSaveBridge.Now.aboard);
            yield return Seconds(1f);
            var pier = Object.FindFirstObjectByType<PearlPier>();
            Assert.IsFalse(pier.There, "one round for each evening");

            for (int round = 2; round <= 5; round++)
            {
                Day(round < 4 ? Elapsed + round - 1 : 80 + round, 17);          // the last two evenings are in the winter
                Assert.AreEqual(round >= 4, SeaNow.Winter);
                yield return Until(() => pier.There && pier.Spot, "her at the pier", 10f);
                int shells = PearlMarket.Count(PearlRules.Shell);
                yield return Use("TakeHerHand", PearlPier.Calls);
                PearlCard.Take();
                yield return PlayOn(() => Here(PearlCity.Scene) && City && SeaNow.Free, "the city");
                Assert.AreEqual(shells - PearlRules.Fare, PearlMarket.Count(PearlRules.Shell));
                Assert.IsTrue(City.GateOpen);
                yield return Evening(round, ending);
                if (round == 5) break;
                Assert.IsTrue(PearlStory.Now(Log).Rest, "evening " + round);
                if (round == 2) Assert.IsTrue(Log.Missing(PearlDebt.Blue) && Log.Has(PearlClue.SalesBook) && City.Part == "grey");
                if (round == 3) Assert.IsTrue(Log.Missing(PearlDebt.Name) && Log.Has(PearlClue.Line) && Log.Has(PearlClue.Painting));
                if (round == 4) Assert.IsTrue(Log.back == 7 && City.Part == null, "everything is bought back");
                yield return GoUp(LakeNavContext.LakeSceneName);
                yield return Seconds(.3f);
                pier = Object.FindFirstObjectByType<PearlPier>();
            }

            Assert.AreEqual((ending, SeaSaveBridge.Day), (Log.ending, Log.toldDay));
            var home = HouseDecorationSystem.Instance.CopyVirtualInventory();
            int Given(string id) => (home.TryGetValue(id, out int now) ? now : 0)
                - (homeBeforeJourney.TryGetValue(id, out int had) ? had : 0);
            Assert.AreEqual((ending == 1 ? 1 : 0, ending == 2 ? 1 : 0),
                (Given(PearlMarket.Bell), Given(PearlMarket.Shell)), "exactly one gift for the chosen ending");
            if (ending == 2)
            {
                Assert.AreEqual(Purse, Ledger.Gold);
                yield break;
            }
            Assert.IsTrue(SeaSaveBridge.Now.Fish.lastLetter);
            Assert.AreEqual(Purse, Ledger.Gold, "the story costs and brings no gold");
            Assert.IsNull(City.Tale.Now);
            // Bread again on Baker's Row, and Nerissa beside it.
            Assert.Less(Vector2.Distance(City.Nerissa.Home, new Vector2(PearlMap.Bakery.x, -24f)), 5f);
            var hero = PlayerStats.Instance;
            hero.SpendStamina(60f);
            float tired = hero.CurrentStamina;
            yield return Use("Loaf", new Vector2(PearlMap.Bakery.x, -24.6f));
            Assert.AreEqual(tired + PearlRules.LoafStamina, hero.CurrentStamina, 1f);
            yield return Seconds(.3f);
            // One loaf for each visit. Whoever stays a little longer reads the last page again; it costs nothing and gives nothing.
            int gold = Ledger.Gold;
            string told = JsonUtility.ToJson(Log);
            yield return Use("TwoLoaves", new Vector2(PearlMap.Bakery.x, -24.6f));
            Assert.AreEqual(PearlSeat.Rings, PearlStage.Scene);
            yield return PlayOn(() => !PearlStage.IsOpen && SeaNow.Free, "the last page");
            Assert.AreEqual((gold, told), (Ledger.Gold, JsonUtility.ToJson(Log)));
            yield return TalkTo("maelis");
            Assert.AreEqual(PearlWords.Talk("idle_maelis_told")[0].Words, PearlTalk.Line);
            PearlTalk.Close();
            yield return GoUp(LakeNavContext.LakeSceneName);

            // From now on the stair opens with the tide.
            pier = Object.FindFirstObjectByType<PearlPier>();
            Day(Log.toldDay, 17);
            yield return Seconds(.5f);
            Assert.AreEqual(Log.toldDay + 1, SeaSaveBridge.Day);
            Assert.IsFalse(pier.There, "no tide on the day after");
            Day(Log.toldDay - 1 + PearlRules.Week, 17);
            yield return Until(() => pier.There, "her on the day of the tide", 10f);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator OnAWetEvening_SheSitsOnTheEndOfThePier_AndNowhereElse()
        {
            yield return Begin(WeatherType.Rainy, 18);
            (Log.at, Log.trips) = ("r2_market", 2);
            Bag(PearlRules.Shell, 5);
            var page = DebtSaveBridge.Current(save).Third;
            JsonUtility.FromJsonOverwrite($"{{\"date\":{SeaSaveBridge.Day},\"waterDay\":{SeaSaveBridge.Day}}}", page);
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, SeaDock.Ashore + Vector2.left * 6f);
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the lake");
            var pier = Object.FindFirstObjectByType<PearlPier>();
            var dock = Object.FindFirstObjectByType<SeaDock>();
            static ThirdVisitor Guest() => Object.FindFirstObjectByType<ThirdVisitor>();
            SpriteRenderer Mine() => pier.transform.Find("Nerissa").GetComponent<SpriteRenderer>();
            yield return Until(() => pier.There && dock.Boat, "an evening of the tide", 10f);
            Assert.IsTrue(Mine().enabled && !Guest() && !pier.Sits && !dock.Aside);
            Assert.AreEqual(PearlFriend.NameAt, page.Points, "whoever has been in the city with her knows her name on the pier");
            Assert.AreEqual(SeaDock.Berth.x, dock.Boat.transform.position.x, .01f);

            Hour(19);
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                Assert.IsFalse(Guest() && Mine().enabled, "there are two of her");
                yield return null;
            }
            Assert.IsTrue(Guest() && pier.Sits && pier.There && dock.Aside);
            // The boat has made room: nothing of it lies over her or her tail.
            var her = Guest().GetComponent<SpriteRenderer>().bounds;
            foreach (string part in new[] { "Deck", "Side" })
                Assert.Greater(dock.Boat.transform.Find("Sway/" + part).GetComponent<SpriteRenderer>().bounds.min.x, her.max.x, part + " lies over her tail");
            Assert.IsFalse(dock.Spot.isActiveAndEnabled, "the boat takes nobody aboard there");

            // Beside her E is for her, and she has a name.
            Stand((Vector2)Guest().transform.position + Vector2.left * 1.4f);
            yield return Seconds(.4f);
            Assert.IsTrue(InteractionHintRegistry.TryGetBest(Hero, InteractionHintUiRules.DefaultMaxDistance, out var prompt));
            Assert.AreEqual("Nerissa", prompt.Label);
            yield return CheckAndCapture("NerissaPier");
            Assert.Greater(InteractionHintUiRules.GetWorldAnchor(prompt.Point.position, .75f).y - .5f, her.max.y, "the prompt hides her face");
            yield return Until(() => PressE("LakeSinger") == "LakeSinger", "her on the end of the pier", 10f);
            var journal = Object.FindFirstObjectByType<DebtJournalPanel>();
            Assert.IsNotNull(journal);
            Assert.IsTrue(journal.GetComponentsInChildren<Text>().Any(text => text.name == "Speaker" && text.text == "Nerissa"), "she is a stranger again");
            Assert.AreEqual("LakeSinger", journal.GetComponentsInChildren<Image>().First(image => image.name == "Illustration").sprite.texture.name);
            Assert.AreEqual(PearlWords.MovesOver, SeaTalk.Line, "she has not greeted anybody");
            yield return null;
            Assert.IsFalse(Object.FindFirstObjectByType<SeaTalk>().GetComponentInChildren<Canvas>(true).enabled, "the caption lies over the journal");
            Object.Destroy(journal.gameObject);
            yield return Seconds(.3f);
            Time.timeScale = 1f;

            // Where she waits on other evenings, the stair still takes one down until eight.
            yield return Use("Stair", PearlPier.Calls);
            Assert.IsNotNull(PearlPanel.Now<PearlCard>());
            PearlPanel.Shut();
            Hour(20);
            yield return Until(() => !pier.There && Guest() && !Mine().enabled, "the end of the hours of the stair", 10f);
            Hour(23);
            yield return Until(() => !Guest() && !dock.Aside && Mathf.Approximately(dock.Boat.transform.position.x, SeaDock.Berth.x), "the boat back at the pier", 20f);
            Assert.IsTrue(dock.Spot.isActiveAndEnabled);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator WhoHasListened_HasTheWheelBack_AndHearsHerFromTheRestOfTheDeck()
        {
            yield return Begin(WeatherType.Sunny, 17);
            Log.at = PearlStory.Pearl;                                          // the song has been sung together, and nothing to make the pearl of is in the bag
            Assert.IsTrue(SeaSaveBridge.Now.Board(SeaSaveBridge.Day, 10, fare => true));
            Vector2 helm = SeaBoat.HelmAt + new Vector2(.35f, 0f), away = SeaBoat.HelmAt + Vector2.left * 1.6f;
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, helm);
            yield return Until(() => Here(SeaNow.Scene), "the sea");
            var shoal = Object.FindFirstObjectByType<PearlShoal>();
            var at = typeof(SeaVoyage).GetField("at", Any)!;
            foreach (var side in new[] { new Vector2(-24f, 0f), new Vector2(21f, 0f), new Vector2(0f, -11f), new Vector2(-2f, 10f) })
            {
                at.SetValue(SeaVoyage.Live, PearlShoal.Rock + side);
                yield return Until(() => shoal.Spot && shoal.Spot.Near && Seen(Hero) && Seen(PearlShoal.Rock - SeaVoyage.Live.At) && Seen(PearlShoal.Rock - SeaVoyage.Live.At + Vector2.up * 2.6f), "her and the song, with the boat at " + side, 20f);
                yield return CheckAndCapture("NerissaShoal"+(int)side.x);
            }
            Stand(helm);
            yield return Until(() => PressE("Listen") == "Listen", "her, even at the wheel", 10f);
            yield return PlayOn(() => !PearlTalk.IsOpen && SeaNow.Free, "what she needs");
            Assert.AreEqual(PearlStory.Pearl, PearlStory.Now(Log).Id);
            Stand(helm);
            yield return Until(() => PressE("nothing") == "Wheel", "the wheel, now that she has been heard", 10f);
            Stand(SeaVoyage.Live.Ship.Stand(SeaBoat.WakeAt) + new Vector2(.6f, -.7f));
            yield return Until(() => PressE("nothing") == "Captain", "the captain, who knows the way home", 10f);
            Stand(away);
            yield return Until(() => PressE("ListenAgain") == "ListenAgain", "her, a few steps from the wheel", 10f);
            yield return PlayOn(() => !PearlTalk.IsOpen && SeaNow.Free, "what she needs, once more");
            Stand(helm);
            yield return Until(() => PressE("Wheel") == "Wheel" && SeaVoyage.Live.Steering, "the wheel in the hand", 10f);
            SeaVoyage.Live.LetGo();

            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 40f));
            yield return Seconds(.5f);
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 10f));
            Stand(helm);
            yield return Until(() => PressE("nothing") == "Listen", "her again, for whoever comes back", 10f);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TheLullaby_IsAnEndAsGoodAsTheOther()
        {
            yield return Down("r5_waking", new Vector2(0f, -8f), hour: 17, more: log => (log.paid, log.back, log.clues) = (7, 7, 31));
            static int InTheHouse(string id) => HouseDecorationSystem.Instance.CopyVirtualInventory().TryGetValue(id, out int n) ? n : 0;
            Stand(PearlStory.Of("r5_waking").At);
            yield return PlayOn(() => Log.Told, "the end of the story", 2);
            Assert.AreEqual(1, InTheHouse(PearlMarket.Shell), "whoever closes the game now never gets the present");
            yield return PlayOn(() => !City.Tale.Busy && !SeaNow.Telling, "what is said afterwards", 2);
            Assert.AreEqual(2, Log.ending);
            Assert.AreEqual((1, 0), (InTheHouse(PearlMarket.Shell), InTheHouse(PearlMarket.Bell)));
            // One minute to nine belongs to the city again: nothing goes dark, and nothing is taken.
            Hour(20, 59);
            yield return Seconds(1f);
            Assert.IsFalse(City.Hushed);
            Assert.AreEqual(7, Log.back);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator EveryEvening_TheCityFallsSilentForAMoment_UntilThePageIsBurnt()
        {
            yield return Down("r2_market", new Vector2(0f, -4f), hour: 20);
            Hour(20, 59);
            yield return Until(() => City.Hushed, "the Hush", 10f);
            Assert.IsTrue(SeaNow.Telling, "the menu opens in the Hush");
            float beat = PearlCity.Beat;
            yield return null;
            yield return null;
            Assert.AreEqual(beat, PearlCity.Beat, "the water goes on in the Hush");
            yield return Until(() => !City.Hushed && SeaNow.Free, "its end", 20f);
            Assert.AreEqual(0, Log.paid, "only the story lets the page take something");
            yield return Seconds(1f);
            Assert.IsFalse(City.Hushed, "it comes once a night");
            Assert.AreNotEqual(beat, PearlCity.Beat);
            // The city is left in the middle of another one. Outside, the clock goes on.
            Hour(20, 30);
            City.Hush(PearlDebt.Laughter, null);
            yield return Until(() => City.Hushed, "another Hush", 10f);
            Assert.IsTrue(MenuPause.Held);
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, SeaDock.Ashore + Vector2.left * 1.4f);
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the lake");
            Assert.IsFalse(MenuPause.Held, "the clock stands still for good");
            Assert.Greater(Time.timeScale, 0f);
        }

        /// <summary>The curious talk to the whole crowd before they come to the fountain. The feast asks for five people, and nobody may be left who has not been met.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator WhoHasMetEverybodyOnTheWay_GoesOnWithTheStory()
        {
            var feast = PearlStory.Of("r1_feast");
            yield return Down("r1_sisters", new Vector2(0f, -11f), more: log => { foreach (string who in feast.Who) log.Meet(who); });
            Stand(PearlStory.Of("r1_sisters").At);
            yield return PlayOn(() => PearlStory.Past(Log, feast.Id) && !City.Tale.Busy && !SeaNow.Telling, "the end of the feast");
            Assert.AreEqual("r1_glim", PearlStory.Now(Log).Id);
            // The game was closed after the last of the three debts was bought back, and before the next step was written down.
            (Log.at, Log.paid, Log.back) = ("r4_debts", 7, 7);
            yield return Until(() => PearlStory.Now(Log).Id == "r4_balance", "the step after the debts", 10f);
        }

        // ---- the ways ------------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator DebtOldStreetKeepsTheModelAndTheFreedClerk()
        {
            yield return Down("r1_gate",PearlMap.OldStreet,more:log=>
            {
                var book=DebtSaveBridge.Current(save);
                JsonUtility.FromJsonOverwrite("{\"result\":1}",book.Final);
                JsonUtility.FromJsonOverwrite("{\"gifts\":32}",book.Fair);
            });
            yield return Use("LittleTown",PearlMap.OldStreet);
            Assert.AreEqual(PearlMap.OldHouses.Length,GameObject.Find("OldStreet").transform.childCount);
            yield return Seconds(.4f);
            yield return DebtJourneyTests.Picture("Miniature",Object.FindFirstObjectByType<SeaTalk>().GetComponentInChildren<Canvas>());
            SeaTalk.Close();
            yield return null;
            yield return Use("FreeClerk",new Vector2(-20f,-25.3f));
            Assert.IsTrue(SeaTalk.IsOpen);
            yield return Seconds(.6f);
            yield return DebtJourneyTests.Picture("Corin",Object.FindFirstObjectByType<SeaTalk>().GetComponentInChildren<Canvas>());
            SeaTalk.Close();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator EveryDoor_EverybodyAndEverySpot_CanBeWalkedTo_AndTheGateHoldsUntilItIsOpened()
        {
            yield return Down("r1_gate", PearlMap.OldStreet);
            var below = Walk(PearlMap.OldStreet);
            Assert.IsTrue(Near(below, PearlMap.OldAir, 1f) && Near(below, PearlStory.Of("r1_gate").At, 1.6f) && Near(below, new Vector2(40f, -25f), 1.5f), "the old street has an end too early");
            Assert.IsFalse(below.Any(at => at.y > -14f), "there is a way past the shut gate");

            City.OpenGate(true);
            Physics2D.SyncTransforms();
            var all = Walk(PearlMap.OldStreet);
            Assert.Greater(all.Max(at => at.y), 0f, "the open gate lets nobody through");
            foreach (var step in PearlStory.Steps.Where(step => step.Round > 0 && step.At != Vector2.zero && !step.Hall)) Assert.IsTrue(Near(all, step.At, step.Reach * .6f), $"{step.Id}: nobody gets to {step.At}, only to {all.OrderBy(at => (at - step.At).sqrMagnitude).First()}");
            foreach (var step in PearlStory.Steps)
                foreach (string row in step.Cast)
                {
                    var part = row.Split(' ');
                    var at = new Vector2(float.Parse(part[1], CultureInfo.InvariantCulture), float.Parse(part[2], CultureInfo.InvariantCulture));
                    if (!PearlMap.InHall(at)) Assert.IsTrue(Near(all, at, 1.7f), $"{step.Id}: {part[0]} at {at} is out of reach");
                }
            foreach (var one in City.Everybody.Where(one => !PearlMap.InHall(one.Home))) Assert.IsTrue(Near(all, one.Home, 1.7f), $"{one.Id} at home at {one.Home} is out of reach");
            var spots = City.GetComponentsInChildren<SeaSpot>(true).Where(spot => spot.name != "Talk").ToArray();
            Assert.Greater(spots.Length, 12);
            foreach (var spot in spots.Where(spot => !PearlMap.InHall(spot.transform.position))) Assert.IsTrue(Near(all, spot.transform.position, 1.4f), $"{spot.name} at {spot.transform.position} is out of reach");
            foreach (var at in all) Assert.IsTrue(at.y < -20f || Mathf.Abs(at.x) < 2.6f && at.y < -14f || PearlMap.Inside(at) > -.02f, $"one walks off the whale at {at}");

            // The hall is a room: one gets from its door to the thrones and the painting, and not out of it.
            var hall = Walk(PearlMap.ThroneDoor + Vector2.up * .6f);
            foreach (var spot in spots.Where(spot => PearlMap.InHall(spot.transform.position))) Assert.IsTrue(Near(hall, spot.transform.position, 1.2f), spot.name);
            Assert.IsTrue(Near(hall, City.Who("maelis").Home, 1.7f), "the Queen is out of reach");
            foreach (var at in hall) Assert.IsTrue(PearlMap.ThroneHall.Contains(at), $"through the wall of the hall at {at}");
        }

        private static bool Near(HashSet<Vector2> reached, Vector2 at, float far) => reached.Any(one => (one - at).sqrMagnitude <= far * far);

        // Half a step at a time, by the rules that hold the hero.
        private static HashSet<Vector2> Walk(Vector2 from)
        {
            const float Step = .5f;
            var body = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var skin = body.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(body, skin);
            var seen = new HashSet<Vector2> { from };
            var next = new Queue<Vector2>(seen);
            while (next.Count > 0)
            {
                var one = next.Dequeue();
                foreach (var way in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
                {
                    var to = one + way * Step;
                    if (seen.Contains(to) || WorldMovementBlockingRules.WouldBlockPosition(to, radius, body.gameObject.GetInstanceID(), skin) || WorldMovementTagBlockingRules.SegmentHitsSolid(one, to, radius, skin)) continue;
                    seen.Add(to);
                    next.Enqueue(to);
                }
            }
            return seen;
        }

        // ---- nothing hard is walked through (owner, 2026-12-29) --------------------------------------------------------------------------------

        private const float Stride = .09f, Round = .25f;
        // Kelp, shells and stars on the sand, lanterns on a string, whatever swims, bubbles, light: one goes through all of these.
        private static readonly string[] Soft = { "p_weed", "p_star", "p_shell", "p_string", "p_air", "s_", "i_", "h_gate_arch" };
        private static bool IsSoft(string picture) => Soft.Any(kind => picture.StartsWith(kind, StringComparison.Ordinal));
        private static bool Hits(Vector2 feet, float radius) => WorldMovementTagBlockingRules.OverlapsSolid(feet, radius, PlayerStats.Instance.GetComponentInChildren<Collider2D>());

        [UnityTest, Timeout(300000)]
        public IEnumerator NothingHard_IsWalkedThrough_AndBubblesAndKelpAre()
        {
            yield return Down("r2_market", new Vector2(0f, -4f));
            Assert.IsTrue(City.GateOpen);
            Physics2D.SyncTransforms();
            var open = new List<string>();
            var shut = new List<string>();
            int hard = 0, soft = 0;
            foreach (var art in City.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!art.enabled || !art.sprite || art.name is "Shade" || art.sortingOrder is not (WorldArt.Standing or WorldArt.Flat) || art.GetComponentInParent<TownFolk>()) continue;
                Vector2 foot = art.transform.position;
                string picture = art.sprite.name;
                if (!IsSoft(picture))
                {
                    hard++;
                    // The two pillars of the gate stand beside its middle, and between them is the way.
                    var feet = picture == "h_gate_open" ? new[] { foot + Vector2.left * 3.6f, foot + Vector2.right * 3.6f } : new[] { foot };
                    foreach (var at in feet) if (!Hits(at + Vector2.up * .15f, Round)) open.Add($"{picture} at {at}");
                }
                else if (PearlMap.Open(foot, .5f))
                {
                    soft++;
                    if (Hits(foot, .4f)) shut.Add($"{picture} at {foot}");
                }
            }
            Assert.Greater(hard, 130, "hardly anything stands in the city");
            Assert.Greater(soft, 60, "hardly anything floats in the city");
            Assert.IsEmpty(open, $"{open.Count} of {hard} can be walked through: " + string.Join(", ", open.Take(12)));
            Assert.IsEmpty(shut, $"{shut.Count} of {soft} stop the hero: " + string.Join(", ", shut.Take(12)));

            // From eight sides at everything that stands: as far as its edge, and never into it.
            var hero = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var skin = hero.GetComponentInChildren<Collider2D>();
            foreach (var one in City.Everybody) one.Show(false);
            City.Nerissa.Show(false);
            float wide = WorldMovementBlockingRules.ResolveBodyRadius(hero, hero.GetComponent<Collider2D>()) + .02f;      // whoever stands in a wall may step out of it, to any side
            int pushed = 0, stopped = 0;
            foreach (var (art, foot, edge) in PearlMap.InTheWay)
                for (int side = 0; side < 8; side++)
                {
                    var way = new Vector2(Mathf.Cos(side * Mathf.PI / 4f), Mathf.Sin(side * Mathf.PI / 4f));
                    Vector2 middle = foot + edge.Room.center, at = middle - way * (new Vector2(edge.Room.width, edge.Room.height).magnitude * .5f + .9f);
                    if (!PearlMap.Open(at, .5f) || WorldMovementBlockingRules.WouldBlockPosition(at, wide, 0, skin)) continue;
                    pushed++;
                    Vector2 from = at;
                    int steps = Mathf.CeilToInt((middle - at).magnitude / Stride) + 14;
                    for (int step = 0; step < steps; step++)
                    {
                        hero.position = at;
                        hero.transform.position = at;
                        var to = PlayerMovementBlockingBridge.ResolvePosition(hero, way * Stride);
                        if ((to - at).sqrMagnitude < 1e-6f) { stopped++; break; }
                        at = to;
                        Assert.IsFalse(edge.Near(at - foot, 0f), $"the hero walks into {art} at {foot} from side {side}, from {from} to {at}");
                    }
                }
            Assert.Greater(pushed, 500, "hardly anything can be reached");
            Assert.Greater(stopped, 200, "hardly anything stops anybody");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Nobody_IsWalkedThrough_NotEvenThoseWhoSwimBesideOne()
        {
            yield return Down("r2_market", new Vector2(0f, -4f));
            yield return Seconds(6f);           // until everybody is where the evening wants them
            var hero = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var skin = hero.GetComponentInChildren<Collider2D>();
            Vector2 home = hero.position, feet = WorldBodies.HeroFeet;
            Assert.AreEqual(-.5f, feet.y, .06f, "the hero's feet are not where the picture shows them");
            var people = City.Everybody.Append(City.Nerissa).Where(one => one.Picture.enabled).ToArray();
            Assert.Greater(people.Length, 18);
            int met = 0;
            foreach (var one in people)
            {
                Assert.IsTrue(one.TryGetComponent(out WorldBody body) && body.Stands && body.Firm > 0f, one.Id + " has no body");
                for (int side = 0; side < 8; side++)
                {
                    var way = new Vector2(Mathf.Cos(side * Mathf.PI / 4f), Mathf.Sin(side * Mathf.PI / 4f));
                    Vector2 at = body.Feet - feet - way * 1.6f;
                    if (WorldMovementBlockingRules.WouldBlockPosition(at, Round, 0, skin)) continue;
                    met++;
                    for (int step = 0; step < 30; step++)
                    {
                        hero.position = at;
                        hero.transform.position = at;
                        at = PlayerMovementBlockingBridge.ResolvePosition(hero, way * Stride);
                        Vector2 off = at + feet - body.Feet;
                        Assert.Greater(new Vector2(off.x / body.Room.x, off.y / body.Room.y).magnitude, .98f, $"the hero walks into {one.Id} from side {side}");
                    }
                }
            }
            Assert.Greater(met, 90, "hardly anybody can be reached");
            Stand(home);
        }

        /// <summary>She is in nobody's way: wherever she happens to be, whoever walks towards her gets on as if she were not there.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator Nerissa_MakesWay_InTheNarrowestPlaces()
        {
            yield return Down("r2_market", new Vector2(0f, -4f));
            foreach (var one in City.Everybody) one.Show(false);
            var makes = typeof(TownFolk).GetMethod("MakesWay", Any, null, new[] { typeof(Vector2), typeof(Vector2), typeof(float) }, null)!;
            var hero = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var feet = WorldBodies.HeroFeet;
            City.Nerissa.Follow(null);              // moved by this test, as she moves when the keys are held
            foreach (var (from, to, what) in new[]
            {
                (new Vector2(0f, -19.6f), new Vector2(0f, -10f), "up through the gate"), (new Vector2(0f, -10f), new Vector2(0f, -19.6f), "down through the gate"),
                (new Vector2(-30f, -25.6f), new Vector2(-20f, -25.6f), "along the old street"), (new Vector2(-8f, -9.4f), new Vector2(-8f, -14f), "between the board and the kelp house"),
                (new Vector2(15.2f, -8.4f), new Vector2(15.2f, -12.6f), "down to the noodles"), (new Vector2(-34f, -5.4f), new Vector2(-24f, -6.4f), "along the shell rows"),
                (new Vector2(28.4f, 5f), new Vector2(28.4f, 12f), "up to the urchin house"), (PearlMap.ThroneDoor + Vector2.up, new Vector2(0f, 68f), "through the hall"),
            })
                foreach (float before in new[] { .9f, 1.6f, 2.4f })
                    foreach (float aside in new[] { -.3f, 0f, .3f })
                    {
                        Vector2 way = (to - from).normalized, at = from, across = new Vector2(-way.y, way.x), she = from + feet + way * before + across * aside;
                        if (!PearlMap.Open(she, .3f)) continue;
                        City.Nerissa.Stand(she);
                        City.Nerissa.GetComponent<WorldBody>().enabled = true;
                        const float Dt = 1f / 30f;
                        float need = (to - from).magnitude / 4f, took = 0f;
                        while (Vector2.Dot(to - at, way) > .1f && took < need * 1.6f + 1f)
                        {
                            hero.position = at;
                            hero.transform.position = at;
                            makes.Invoke(City.Nerissa, new object[] { City.Nerissa.At - at - feet, way, Dt });
                            at = PlayerMovementBlockingBridge.ResolvePosition(hero, way * (4f * Dt));
                            took += Dt;
                            Assert.IsTrue(PearlMap.Open(City.Nerissa.At, .05f), $"{what}: she goes into a wall at {City.Nerissa.At}");
                        }
                        Assert.LessOrEqual(took, need * 1.25f + .4f, $"{what}: Nerissa holds the hero up at {at}, {before} before them and {aside} aside");
                    }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheSmallMap_ShowsWhereTheHeroIs_AndWhereTheStoryGoesOn()
        {
            yield return Down("r2_market", new Vector2(0f, -4f));
            var map = Object.FindFirstObjectByType<MiniMap>(FindObjectsInactive.Include);
            yield return Until(() => map.Shown && map.Marks.Contains("map_star"), "the small map", 10f);
            foreach (string mark in new[] { "map_hero", "map_air", "map_shell", "map_bowl" }) Assert.IsTrue(map.Marks.Contains(mark), $"no {mark} among {string.Join(", ", map.Marks.Distinct())}");
            Vector2 before = map.HeroOnMap;
            Stand(new Vector2(-PearlMap.Painted.width * .25f, -4f));
            yield return null;
            yield return null;
            Assert.AreEqual(before.x - .25f, map.HeroOnMap.x, .02f, "a quarter of the city is a quarter of the map");
            Assert.AreEqual(before.y, map.HeroOnMap.y, .02f);
            Stand(PearlMap.Throne + Vector2.down * 4f);
            yield return null;
            yield return null;
            Assert.IsTrue(map.Shown);
            Assert.Less(Vector2.Distance(map.HeroOnMap, MiniMapRules.OnMap(PearlMap.Painted, PearlMap.PalaceDoor)), .02f, "in the hall one stands, for the map, at the palace door");
        }

        // ---- the weather above -----------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator TheSkyAbove_ChangesTheLight_TheCrowd_TheWaterAndTheNoodles()
        {
            yield return Down("r2_market", new Vector2(0f, -4f));
            var seen = new Dictionary<WeatherType, (float Light, int Crowd, float Water)>();
            foreach (var weather in new[] { WeatherType.Sunny, WeatherType.SteadyRain, WeatherType.Storm })
            {
                WeatherSystem.DebugForceWeatherGlobally(weather);
                Hour(16);
                City.Tale.Cast();
                yield return Seconds(.3f);
                float from = PearlCity.Beat, went = 0f;         // by the second, not by the picture: some take longer than others
                for (int i = 0; i < 30; i++) { yield return null; went += PearlCity.Step; }
                seen[weather] = (Shader.GetGlobalVector("_PearlLight").w, City.Everybody.Count(one => one.Id is "c0" or "c1" or "c2" or "c3" or "c4" or "c5" && one.Picture.enabled), (PearlCity.Beat - from) / went);
            }
            var (sunny, rain, storm) = (seen[WeatherType.Sunny], seen[WeatherType.SteadyRain], seen[WeatherType.Storm]);
            Assert.Greater(sunny.Light, rain.Light);
            Assert.Greater(rain.Light, storm.Light);
            Assert.AreEqual((6, 6, 2), (sunny.Crowd, rain.Crowd, storm.Crowd));
            Assert.Greater(storm.Water, sunny.Water * 1.2f, "a storm above does not move the water below");
            var hero = PlayerStats.Instance;
            hero.SpendStamina(80f);
            float tired = hero.CurrentStamina;
            yield return Use("Noodles", PearlMap.Noodles + new Vector2(0f, -1.2f));
            PearlCard.Take();
            yield return Seconds(.2f);
            Assert.AreEqual(tired + PearlRules.RainNoodleStamina, hero.CurrentStamina, 1f, "rain feeds the kelp");
            Assert.AreEqual(Purse - PearlRules.NoodlePrice, Ledger.Gold);
            yield return Use("Noodles", PearlMap.Noodles + new Vector2(0f, -1.2f));
            PearlCard.Take();
            Assert.AreEqual(Purse - PearlRules.NoodlePrice, Ledger.Gold, "one bowl for each visit");
            Assert.IsTrue(PearlPanel.IsOpen);
        }

        // ---- the counter -------------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator Ottoline_BuysTheHarvest_AndSellsForTheHouse()
        {
            yield return Down("r3_door", new Vector2(18f, 6f));
            Bag("Tomato", 12);
            Bag("sea_kelp", 2);
            yield return Use("Counter", PearlMap.Shop + new Vector2(-1.4f, -1.2f));
            Assert.IsNotNull(PearlPanel.Now<PearlShop>());
            Assert.AreEqual(1, PearlMarket.InBag().Count, "she buys what grew in the sun, and nothing from the sea");
            int price = PearlRules.Pays(ItemDatabase.GetSuggestedSellPrice("Tomato")), gold = Ledger.Gold;
            for (int i = 0; i < 12; i++)
            {
                SellCommandIdCache.ResetForTests();         // twelve clicks, not one that trembles
                PearlMarket.TrySell("Tomato");
            }
            Assert.AreEqual(2, PearlMarket.Count("Tomato"), "ten of a kind");
            Assert.AreEqual(gold + 10 * price, Ledger.Gold);
            Assert.IsFalse(PearlMarket.TrySell("sea_kelp"));
            PearlPanel.Shut();
            // The same with the buttons of the window: all of a kind at once, ten of them at most, and no more than she can pay.
            Bag("Grass", 3);
            Bag("RedBean", 14);
            Bag("StarMelon", 2);
            PearlShop.Browse();
            Button Of(string row, string name) => PearlPanel.Now<PearlShop>().GetComponentsInChildren<Button>().Single(one => one.name == name && one.transform.parent.name == row);
            Assert.IsFalse(Of("Tomato", "Sell").interactable || Of("Tomato", "SellAll").interactable, "she takes an eleventh");
            foreach (var (what, most) in new[] { ("Grass", 3), ("RedBean", 10) })
            {
                int each = PearlRules.Pays(ItemDatabase.GetSuggestedSellPrice(what)), before = PearlMarket.Count(what), left = Log.Left(SeaSaveBridge.Day, SeaNow.Power), takes = Mathf.Min(most, left / each);
                gold = Ledger.Gold;
                Assert.AreEqual(takes, PearlMarket.Takes(what, each), what);
                Assert.Greater(takes, 1, what);
                Of(what, "SellAll").onClick.Invoke();
                yield return null;
                Assert.AreEqual((before - takes, gold + takes * each, left - takes * each), (PearlMarket.Count(what), Ledger.Gold, Log.Left(SeaSaveBridge.Day, SeaNow.Power)), what);
                Assert.IsFalse(Of(what, "Sell").interactable || Of(what, "SellAll").interactable, what + ": its row stays, so a second click does not meet another harvest");
            }
            Assert.IsFalse(Of("StarMelon", "Sell").interactable || PearlMarket.TrySell("StarMelon"), "more than she can pay");
            gold = Ledger.Gold - 10 * price;
            var (id, cost) = PearlMarket.Furniture[2];
            HouseDecorationSystem.Instance.CopyVirtualInventory().TryGetValue(id, out int had);
            Assert.IsTrue(PearlMarket.TryBuy(id, cost));
            Assert.AreEqual(gold + 10 * price - cost, Ledger.Gold);
            Assert.AreEqual(had + 1, HouseDecorationSystem.Instance.CopyVirtualInventory()[id]);
            Assert.IsFalse(PearlMarket.TryBuy(id, 99999));
            PearlPanel.Shut();
            // Whoever comes to an empty purse reads the day on which it is full again.
            bool Says(string words) => PearlPanel.Now<PearlShop>().GetComponentsInChildren<Text>().Any(text => text.text == words);
            string sorry = string.Format(PearlWords.Empty, PearlRules.Refilled(SeaSaveBridge.Day));
            Log.Sell("Grass", Log.Left(SeaSaveBridge.Day, SeaNow.Power), SeaSaveBridge.Day);
            PearlShop.Browse();
            Assert.IsTrue(Says(sorry) && !Says(PearlWords.Offer), sorry);
            PearlPanel.Shut();
            yield return Seconds(.3f);
            Assert.IsTrue(SeaNow.Free, "the keys stay with the counter");
        }

        // ---- what is missing, what is sung, and a king ------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator WhatIsMissing_HasItsSign_AndTheHousesOfThoseWhoHadIt_AreDark()
        {
            var debts = (PearlDebt[])Enum.GetValues(typeof(PearlDebt));
            yield return Down("r4_debts", PearlMap.Square, more: log => { foreach (var debt in debts) log.Take(debt); });
            Assert.AreEqual(12, City.Asleep);
            foreach (var debt in debts) Assert.IsTrue(City.Hud.Shows(debt), debt.ToString());
            // Side by side under the goal, none over the other.
            var plates = debts.Select(debt => City.Hud.GetComponentsInChildren<RectTransform>().Single(one => one.name == "Lost" + (int)debt)).OrderBy(one => one.position.x).ToArray();
            for (int i = 1; i < plates.Length; i++) Assert.Greater(plates[i].anchoredPosition.x, plates[i - 1].anchoredPosition.x + plates[i - 1].sizeDelta.x);
            Assert.AreEqual(-plates[0].anchoredPosition.x, plates[^1].anchoredPosition.x + plates[^1].sizeDelta.x, 4f, "not in the middle");
            int left = 12;
            foreach (var debt in debts)
            {
                Log.BuyBack(debt);
                yield return null;
                yield return null;
                Assert.IsFalse(City.Hud.Shows(debt), debt.ToString());
                left -= 4;
                yield return Until(() => City.Asleep == left, "the lights of four houses, for " + debt, 20f);
            }
            yield return Seconds(1f);
            Assert.AreEqual(0, City.Asleep);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheHallOfSongs_LetsOneHearThemAgain_AndPractise_AndLeaveInTheMiddle()
        {
            yield return Down("r3_page", PearlMap.Hall + new Vector2(0f, -3f), more: log => log.trips = 3);
            yield return Use("HallOfSongs", PearlMap.Hall + new Vector2(0f, -1f));
            PearlHall Hall() => PearlPanel.Now<PearlHall>();
            Button Of(int row) => Hall().GetComponentsInChildren<Button>().SingleOrDefault(one => one.name == "Play" && one.transform.parent.name == "Song" + row);
            Assert.IsNotNull(Hall());
            Assert.IsTrue(MenuPause.GameStandsStill);
            Assert.AreEqual(PearlWords.TouchOne, PearlHall.Says);
            CollectionAssert.AreEqual(new[] { true, true, true, true, true, false, true, false }, Enumerable.Range(0, 8).Select(i => (bool)Of(i)), "the blue was never gone and the end is not told yet");
            var songs = PearlSongs.Of(Log);

            // The tune of a place, and off again.
            Of(3).onClick.Invoke();
            yield return null;
            Assert.AreEqual(("old", "old", songs[3].About), (PearlHall.Choice, City.Part, PearlHall.Says));
            Of(3).onClick.Invoke();
            yield return null;
            Assert.IsNull(PearlHall.Choice);
            Assert.AreNotEqual("old", City.Part);
            // A piece, and another one over it.
            Of(0).onClick.Invoke();
            yield return null;
            Assert.AreSame(songs[0], PearlHall.Plays);
            Of(4).onClick.Invoke();
            yield return null;
            Assert.AreEqual("hall", City.Part);

            // Practice: to the end without a miss, with one, and left in the middle. The story does not notice.
            foreach (var (many, miss, leave) in new[] { (3, false, false), (4, true, false), (5, false, true) })
            {
                Hall().Practise(many);
                yield return null;
                yield return null;
                Assert.IsTrue(PearlSong.IsOpen && !PearlPanel.IsOpen && MenuPause.GameStandsStill);
                Assert.IsNull(PearlHall.Choice, "the tune of the hall goes on under the practice");
                float from = Time.realtimeSinceStartup;
                int hits = 0;
                bool missed = !miss;
                while (PearlSong.IsOpen)
                {
                    Assert.Less(Time.realtimeSinceStartup - from, 60f, "the practice never ends");
                    var (at, start, width) = PearlSong.Bar;
                    bool lit = at > start + .01f && at < start + width - .01f;
                    if (leave && hits == 2) PearlSong.Leave();
                    else if (!missed && !(at > start - .01f && at < start + width + .01f)) { PearlSong.Press(); missed = true; }
                    else if (missed && lit) { PearlSong.Press(); hits++; }
                    yield return null;
                }
                Assert.AreEqual(leave ? PearlWords.HalfSung : miss ? string.Format(PearlWords.SomeNotes, 1) : PearlWords.EveryNote, PearlHall.Says);
            }
            Assert.AreEqual("r3_page", Log.at);
            PearlPanel.Shut();
            yield return Seconds(.4f);
            Assert.IsTrue(SeaNow.Free && !MenuPause.GameStandsStill, "the hall keeps the keys");
            Assert.IsNull(PearlHall.Choice);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AKing_IsGivenToTheQueen_AndSitsOnHerSteps()
        {
            yield return Down("r4_brine", PearlMap.ThroneDoor + Vector2.up * 2f, more: log => log.trips = 4);
            Assert.IsFalse(Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Any(one => one.name == "King"));
            Bag(PearlRules.Oyster, 2);
            Assert.IsTrue(PearlTale.Kingly(Log));
            yield return TalkTo("maelis");
            Assert.IsNotNull(PearlPanel.Now<PearlCard>());
            PearlCard.Take();
            yield return Until(() => PearlTalk.IsOpen, "what is said about it", 10f);
            yield return PlayOn(() => !PearlTalk.IsOpen, "its end");
            Assert.IsTrue(Log.king);
            Assert.AreEqual(1, PearlMarket.Count(PearlRules.Oyster));
            var king = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Single(one => one.name == "King");
            Assert.IsTrue(Seen(king.transform.position), $"he sits at {king.transform.position}, {Camera.main.WorldToViewportPoint(king.transform.position)} of the picture");
            yield return Seconds(.3f);
            Assert.IsFalse(PearlTale.Kingly(Log), "she wants a second one");
            yield return TalkTo("maelis");
            Assert.IsFalse(PearlPanel.IsOpen);
            yield return PlayOn(() => !PearlTalk.IsOpen, "what she says every day");
            yield return Use("LookKing", PearlMap.King + new Vector2(.2f, -1f));
            yield return PlayOn(() => !PearlTalk.IsOpen, "what is seen of him");

            // Down again without a single shell.
            Assert.AreEqual(0, PearlMarket.Count(PearlRules.Shell));
            int trips = Log.trips;
            (Log.at, Log.restDay) = ("r5_waking", SeaSaveBridge.Day - 1);
            PearlTravel.Down(false);
            Assert.AreEqual(trips + 1, Log.trips, "the stair wants shells from whoever brought a king");
            yield return PlayOn(() => Here(PearlCity.Scene) && City && !PearlStage.IsOpen, "the way down");
            yield return Seconds(.3f);
        }

        // ---- the way home ------------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator WhoCameByBoat_GoesBackToIt_AsLongAsItIsOut()
        {
            yield return Begin(WeatherType.Sunny, 16);
            var sea = SeaSaveBridge.Now;
            Assert.IsTrue(sea.Board(SeaSaveBridge.Day, 10, fare => true));
            sea.Boat = new Vector2(18f, -14f);
            (sea.Pearl.at, sea.Pearl.trips, sea.Pearl.inside, sea.Pearl.byBoat) = ("r2_market", 2, true, true);
            ZoneSceneTeleport.LoadSceneWithSpawn(PearlCity.Scene, PearlMap.Landing);
            yield return Until(() => Here(PearlCity.Scene) && City && SeaNow.Free, "the city");
            yield return GoUp(SeaNow.Scene);
            Assert.That(SeaNow.Hour, Is.InRange(17f, 17.6f));
            Assert.IsTrue(sea.aboard && !sea.Pearl.inside);
            Assert.Less(Vector2.Distance(SeaVoyage.Live.At, new Vector2(18f, -14f)), .5f, "the boat has drifted away");
            var deck = SeaBoat.DeckBounds(SeaVoyage.Side);
            deck.Expand(.6f);
            Assert.IsTrue(deck.Contains(Hero), "the hero comes up beside the boat and stays in the water");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AtEleven_NerissaBringsHome_WithEverythingInTheBag()
        {
            yield return Down("r3_pool", new Vector2(-10f, -4f), hour: 22);
            Bag("Tomato", 9);
            Bag("sea_kelp", 3);
            Hour(22, 30);
            yield return Seconds(.5f);
            Assert.IsFalse(City.Telling);
            Hour(PearlRules.LastRide);
            yield return PlayOn(() => Here(CityNavContext.MainSceneName), "home");
            Assert.IsFalse(Log.inside || SeaSaveBridge.Now.aboard);
            Assert.AreEqual("r3_pool", PearlStory.Now(Log).Id, "the evening goes on where it stopped");
            Assert.AreEqual((9, 3, Purse), (PearlMarket.Count("Tomato"), PearlMarket.Count("sea_kelp"), Ledger.Gold), "being late cost something");
            Assert.AreEqual(Elapsed + 1, SeaSaveBridge.Day);
            Assert.Less(Vector2.Distance(Hero, new Vector2(-1.5f, -1.8f)), 1.5f, Hero.ToString());
            yield return Until(() => SeaTalk.Line == PearlWords.Well, "the well", 10f);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InThai_EvenAHalfWrittenLine_IsThai()
        {
            yield return Down("r2_market", new Vector2(0f, -5f));
            int english = Array.FindIndex(GameLanguage.All, one => one.Code == "en");
            Text Words(Type box) => (Text)box.GetField("words", Any)!.GetValue(Object.FindObjectsByType(box, FindObjectsInactive.Include, FindObjectsSortMode.None).Single());
            bool Half(Text label) => label.text.IndexOf("<color=#00000000>", StringComparison.Ordinal) > 6;
            void IsThai(Text label, string what)
            {
                string drawn = GameLanguage.Drawn(label.text), seen = drawn.Substring(0, drawn.IndexOf('<'));
                Assert.IsTrue(seen.Any(c => c is >= '\u0e01' and <= '\u0e5b'), $"{what} is not written in Thai: {drawn}");
                Assert.IsFalse(seen.Any(c => c is >= 'a' and <= 'z'), $"{what} is written in English first: {drawn}");
            }
            try
            {
                GameLanguage.Speak(Array.FindIndex(GameLanguage.All, one => one.Code == "th"));
                PearlTalk.Play(new List<PearlLine> { new() { Who = "nerissa", Words = "It has been shut for four hundred years. Mind the hinges." } }, null);
                yield return Until(() => Half(Words(typeof(PearlTalk))), "half a line in the talk box", 10f);
                IsThai(Words(typeof(PearlTalk)), "the talk box");
                PearlTalk.Close();
                yield return null;
                SeaTalk.Caption("", PearlWords.Well, 3f);
                yield return Until(() => Half(Words(typeof(SeaTalk))), "half a caption", 10f);
                IsThai(Words(typeof(SeaTalk)), "the caption");
                SeaTalk.Close();
                yield return null;
            }
            finally
            {
                GameLanguage.Speak(english);
            }
        }

        /// <summary>The last page comes when the story is told: cold after the gate, warm after the lullaby. Whoever closes the game on it has everything, once.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator TheFirstMorning_IsColdOrWarm_AndGivesNothingTwice([Values(1, 2)] int ending)
        {
            yield return Down("r5_waking", new Vector2(0f, -8f), hour: 17, more: log => (log.paid, log.back, log.clues) = (7, 7, 31));
            static int InTheHouse(string id) => HouseDecorationSystem.Instance.CopyVirtualInventory().TryGetValue(id, out int n) ? n : 0;
            // The house keeps its things outside of the save file: what an earlier test has given is still in it, and what this one gives is taken out again.
            var had = HouseDecorationSystem.Instance.CopyVirtualInventory();
            var (bells, shells) = (InTheHouse(PearlMarket.Bell), InTheHouse(PearlMarket.Shell));
            var presents = (ending == 1 ? 1 : 0, ending == 2 ? 1 : 0);
            (int, int) Given() => (InTheHouse(PearlMarket.Bell) - bells, InTheHouse(PearlMarket.Shell) - shells);
            Stand(PearlStory.Of("r5_waking").At);
            var heard = new List<string>();
            yield return PlayOn(() =>
            {
                if (PearlTalk.IsOpen && PearlTalk.Line is { } line && !heard.Contains(line)) heard.Add(line);
                return PearlPanel.Now<PearlChoose>();
            }, "the question of what becomes of the city", ending);
            CollectionAssert.IsSubsetOf(PearlWords.Talk(PearlSeat.Promise).Select(line => line.Words), heard, "the promise is given before the choice");
            Assert.AreEqual((0, 0), Given());
            yield return PlayOn(() => PearlStage.Scene is PearlSeat.Cold or PearlSeat.Warm, "the first morning", ending);
            Assert.AreEqual(PearlSeat.After(ending), PearlStage.Scene);
            Assert.AreEqual((ending, SeaSaveBridge.Day), (Log.ending, Log.toldDay));
            Assert.AreEqual(presents, Given());
            yield return PlayOn(() => PearlStage.Scene == PearlSeat.Rings, "the two rings", ending);
            Assert.AreEqual(presents, Given());
            var kept = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(save.CaptureCurrentState()));

            yield return PlayOn(() => !City.Tale.Busy && !SeaNow.Telling, "what is said afterwards", ending);
            Assert.AreEqual(presents, Given());
            Assert.AreEqual(Purse, Ledger.Gold);
            Assert.IsNull(City.Tale.Now, "the story begins again");

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 20; i++) yield return null;
            Quiet();
            save = Object.FindFirstObjectByType<SaveSystem>();
            EditorPrefs.DeleteKey(PlayModeTestRuntimeGuard.EditorPrefsKey);
            try
            {
                save.ApplySaveFile(kept);
                Quiet();
                yield return Until(() => Here(PearlCity.Scene) && City, "the city after loading");
            }
            finally { EditorPrefs.SetBool(PlayModeTestRuntimeGuard.EditorPrefsKey, true); }
            yield return Seconds(1f);
            Assert.AreEqual(ending, Log.ending);
            Assert.IsTrue(Log.Told);
            Assert.AreEqual(presents, Given(), "after loading");
            Assert.AreEqual(Purse, Ledger.Gold);
            Assert.IsNull(City.Tale.Now, "the story begins again after loading");
            Assert.IsFalse(PearlStage.IsOpen || City.Tale.Busy);
            HouseDecorationSystem.Instance.ReplaceVirtualInventoryFromSave(had);
        }

        /// <summary>When the city rises, Jun is on Amberlake's pier only if his road is open on that day: always after two of its endings, every tenth day after the third.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator Jun_HearsTheLakeRing_OnlyWhenHisRoadIsOpen()
        {
            yield return Begin(WeatherType.Sunny, 17);
            var road = DebtSaveBridge.Current(save).Road;
            var (ending, signed) = (typeof(PlumRoad).GetField("ending", Any), typeof(PlumRoad).GetField("signedOn", Any));
            int today = SeaSaveBridge.Day;
            foreach (var (way, since, comes) in new[] { (RoadEnding.None, 0, false), (RoadEnding.Pay, 0, true), (RoadEnding.Town, 0, true), (RoadEnding.Sign, 1, true), (RoadEnding.Sign, 2, false), (RoadEnding.Sign, 10, false), (RoadEnding.Sign, 11, true) })
            {
                ending.SetValue(road, way);
                signed.SetValue(road, today - since);
                Assert.IsTrue(PearlStage.Show("rise", null));
                yield return null;
                var stage = GameObject.Find("PearlStage");
                bool there = stage.GetComponentsInChildren<UnityEngine.UI.Image>().Any(image => image.name == "Jun");
                Assert.AreEqual(comes, there, $"{way}, day {since} after it was signed");
                // He says it between the first and the fifth second; the letters come one after the other.
                const string Rings = "Listen. The whole lake is ringing.";
                PearlStage.Jump(1f);
                bool said = false;
                while (!said && PearlStage.Age < 4.8f)
                {
                    yield return null;
                    said = stage.GetComponentsInChildren<UnityEngine.UI.Text>().Any(text => text.text == Rings);
                }
                Assert.AreEqual(comes, said, $"{way}, day {since}: what he says");
                PearlStage.Close();
                yield return null;
            }
            ending.SetValue(road, RoadEnding.None);
            signed.SetValue(road, 0);
        }

        /// <summary>On the way to the song the fish beside the boat turn away, once, and the song is where it was.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator BeforeTheSong_TheShoalTurns_Once()
        {
            yield return Begin(WeatherType.Sunny, 17);
            Assert.IsTrue(SeaSaveBridge.Now.Board(SeaSaveBridge.Day, 10, fare => true));
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt + new Vector2(1.6f, -.3f));
            yield return Until(() => Here(SeaNow.Scene), "the sea");
            var at = typeof(SeaVoyage).GetField("at", Any)!;
            yield return Seconds(.5f);
            Assert.IsFalse(PearlStage.IsOpen, "from the other end of the sea");
            string before = JsonUtility.ToJson(Log);
            // Halfway across the sea it would come between the captain and his way home, or before the sunset.
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 34f));
            yield return Seconds(1f);
            Assert.IsFalse(PearlStage.IsOpen, "too far from the song");
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 30f));
            yield return Until(() => PearlStage.Scene == PearlSeat.Shoal, "the shoal", 20f);
            Assert.AreEqual(before, JsonUtility.ToJson(Log));
            yield return PlayOn(() => !PearlStage.IsOpen, "the end of it");
            Assert.AreEqual(before, JsonUtility.ToJson(Log));
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 60f));
            yield return Seconds(.5f);
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 30f));
            yield return Seconds(1.5f);
            Assert.IsFalse(PearlStage.IsOpen, "it turns a second time");
            at.SetValue(SeaVoyage.Live, PearlShoal.Rock + new Vector2(-2f, 10f));
            var shoal = Object.FindFirstObjectByType<PearlShoal>();
            yield return Until(() => shoal.Sings && shoal.Spot && shoal.Spot.Near, "the song", 20f);
            Assert.AreEqual(PearlStory.Listen, PearlStory.Now(Log).Id);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator SavedInTheCity_TheGameGoesOnThere()
        {
            yield return Down("r2_silk1", new Vector2(0f, -5f), hour: 17, more: log =>
            {
                log.Take(PearlDebt.Laughter);
                log.Meet("pip");
                log.byBoat = true;
            });
            Vector2 at = Hero;
            Assert.IsFalse(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "the menu does not open in the city");
            var kept = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(save.CaptureCurrentState()));
            Assert.AreEqual(PearlCity.Scene, kept.playerSceneName);

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 20; i++) yield return null;
            Quiet();
            Assert.IsFalse(City, "the city is still there after leaving it");
            Assert.AreEqual(0f, Shader.GetGlobalVector("_PearlBlue").w);
            save = Object.FindFirstObjectByType<SaveSystem>();
            // While tests run the game does not go on to the scene that a save names. Here it has to.
            EditorPrefs.DeleteKey(PlayModeTestRuntimeGuard.EditorPrefsKey);
            try
            {
                save.ApplySaveFile(kept);
                Quiet();
                yield return Until(() => Here(PearlCity.Scene) && City, "the city after loading");
            }
            finally { EditorPrefs.SetBool(PlayModeTestRuntimeGuard.EditorPrefsKey, true); }
            yield return Seconds(.5f);
            Assert.Less(Vector2.Distance(at, Hero), .6f, "the hero is somewhere else");
            Assert.AreEqual("r2_silk1", PearlStory.Now(Log).Id);
            Assert.IsTrue(Log.Missing(PearlDebt.Laughter) && Log.Met("pip") && Log.byBoat && Log.inside);
            Assert.IsTrue(City.GateOpen);
            Assert.Less(Vector2.Distance(City.Nerissa.At, Hero), 4f, "Nerissa was left behind");
        }
    }
}
#endif
