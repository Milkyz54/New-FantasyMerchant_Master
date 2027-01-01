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
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Who is met on The Long Blue, as it is played: Samut and Ink, the Overdue Fleet, Tully at the beach, and the scenes that the game tells once.</summary>
    public sealed class LongBlueTalesPlayModeTests
    {
        private const int Elapsed = 13, Purse = 1000;
        private const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;

        private static readonly FieldInfo SecondsOfTheHour = typeof(GameBootstrapper).GetField("hourTickTimer", BindingFlags.Instance | BindingFlags.NonPublic);
        private static LedgerSystem Ledger => Object.FindFirstObjectByType<LedgerSystem>();
        private static HeroInventorySystem Bag => HeroInventorySystem.Instance;
        private static string Hero => NpcShopHeroBagSellBridge.ResolveActiveHeroId();
        private static SeaLog Log => SeaSaveBridge.Now;
        private static bool Here(string scene) => SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers && !SeaCrossing.Busy;

        // ---- the game, and hands to play it with --------------------------------------------------------------------------------------------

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
            while (!Log.Comes(SeaSaveBridge.Day) || !SeaRules.NoNameThere(Log.seed, SeaSaveBridge.Day)) Log.seed++;
            Log.metWake = true;
            Log.sunsetDay = SeaSaveBridge.Day;
            Log.guestDay = SeaSaveBridge.Day;
            Time.captureDeltaTime = 1f / 30f;
        }

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        /// <summary>Out at sea with rod, bait and shells, on a trip that is not the first one.</summary>
        private static IEnumerator AtSea(Vector2 boat)
        {
            Bag.TryAddItem(Hero, "FishingRod", 1);
            Bag.TryAddItem(Hero, FishingBaitUseBridge.BasicBaitId, 5);
            Bag.TryAddItem(Hero, SeaFavour.Shell, 7);
            ActiveFarmToolStore.SetEquipped("FishingRod");
            Assert.IsTrue(Log.Board(SeaSaveBridge.Day, 10, fare => Ledger.TryRecordExpense("Boat fare", fare)));
            Log.trips = 4;
            Log.Boat = boat;
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt);
            yield return Until(() => Here(SeaNow.Scene) && SeaVoyage.Live && !SeaVoyage.Live.Touring, "the sea");
            yield return Seconds(.5f);
        }

        private static void Hour(int hour, int minute = 0)
        {
            foreach (var game in Object.FindObjectsByType<GameBootstrapper>(FindObjectsInactive.Include, FindObjectsSortMode.None)) SecondsOfTheHour.SetValue(game, minute * 50f / 60f);
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, minute, clock.Day, clock.Month, clock.Year);
        }

        private static void Put(Vector2 at) => typeof(SeaVoyage).GetField("at", All)!.SetValue(SeaVoyage.Live, at);

        /// <summary>What the E key does here and now, and doing it. Null when there is nothing.</summary>
        private static string PressE()
        {
            var choice = typeof(InteractionManager).GetMethod("PickClosest", All)!.Invoke(InteractionManager.Instance, new object[] { PlayerStats.Instance.transform.position });
            if (choice == null) return null;
            var owner = (MonoBehaviour)choice.GetType().GetField("owner", All)!.GetValue(choice);
            ((Action)choice.GetType().GetField("onInteract", All)!.GetValue(choice))();
            return owner.name;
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
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}");
                yield return null;
            }
        }

        /// <summary>Through a talk to its last line.</summary>
        private static IEnumerator Listen(string to)
        {
            yield return Until(() => PearlTalk.IsOpen, to, 20f);
            Assert.IsFalse(SeaNow.Free, "the hero walks about during " + to);
            for (int i = 0; i < 80 && PearlTalk.IsOpen; i++)
            {
                PearlTalk.Press();
                yield return null;
            }
            Assert.IsFalse(PearlTalk.IsOpen, to + " never ends");
        }

        /// <summary>The scene the game shows now, to its end.</summary>
        private static IEnumerator Watch(string id)
        {
            yield return Until(() => PearlStage.IsOpen, "the scene \"" + id + "\"", 40f);
            Assert.AreEqual(id, PearlStage.Scene);
            Assert.IsTrue(MenuPause.GameStandsStill && !SeaNow.Free, "the game goes on behind " + id);
            yield return null;
            PearlStage.Jump(PearlStage.Length - .05f);
            yield return Until(() => !PearlStage.IsOpen, "the end of " + id, 10f);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            SeaInk.Called = SeaFleet.Called = SeaGuests.Called = SeaTully.Called = false;
            PearlStage.Close();
            PearlTalk.Close();
            SeaTalk.Close();
            ActiveFarmToolStore.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            if (Bag) Bag.ClearAllBags();
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            original = null;
            var scene = SceneManager.GetActiveScene();
            if (scene.name is not ("Main" or "LakeZone" or "OpenSea")) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheTales" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        // ---- the scenes ---------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator TheBoatsFirstMorning_AndTheFirstStorm_AreToldOnce()
        {
            yield return Begin(WeatherType.Sunny, 9);
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, new Vector2(12f, -5f));
            yield return Until(() => Here(LakeNavContext.LakeSceneName), "the lake");
            yield return Watch(SeaTales.Arrive);
            Assert.IsTrue(Log.boatSeen);
            Assert.IsTrue(Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(one => one.name is "Deck" or "Lamp" or "SeaBook").All(one => one.sprite), "the scene took the boat's pictures away");
            yield return Seconds(3f);
            Assert.IsFalse(PearlStage.IsOpen, "it comes a second time");
            Assert.IsTrue(SeaNow.Free);

            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Storm);
            yield return AtSea(new Vector2(10f, 12f));
            yield return Watch(SeaTales.Storm);
            Assert.IsTrue(Log.stormSeen && SeaNow.Free);
            var isle = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(one => one.transform.IsChildOf(SeaVoyage.Live.Map)).ToArray();
            Assert.Greater(isle.Length, 20);
            Assert.IsTrue(isle.Where(one => one.enabled && one.gameObject.activeInHierarchy).All(one => one.sprite), "the scene took the islands' pictures away");
        }

        // ---- Samut and Ink ------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator Ink_RoundsTheBoat_EatsThreeShells_AndHisHourRunsOnlyWithTheLineInTheWater()
        {
            yield return Begin(WeatherType.Sunny, 11);
            yield return AtSea(new Vector2(10f, 12f));
            var voyage = SeaVoyage.Live;
            var ink = voyage.Ink;
            SeaInk.Called = true;
            yield return Until(() => ink.Present, "the bells", 20f);
            for (float t = 0f; !PearlStage.IsOpen; t += Time.deltaTime)
            {
                Assert.Less(t, 40f, "Ink's scene");
                if (ink.Seen) Assert.IsTrue(SeaShores.Open(ink.At, .8f, 0f, voyage.NoNameThere), $"on land at {ink.At}");
                Assert.IsFalse(voyage.Fleet.Present, "the fleet comes at the same time");
                yield return null;
            }
            yield return Watch(SeaTales.Ink);
            yield return Listen("the first talk with Samut");
            Assert.IsTrue(Log.inkMet);
            yield return Until(() => SeaBoardingPanel.IsOpen, "the card", 10f);
            SeaBoardingPanel.Accept();
            yield return Listen("the deal");
            Assert.AreEqual(7 - SeaFavour.Shells, Bag.CountItem(Hero, SeaFavour.Shell));
            Assert.AreEqual(SeaFavour.Whole, Log.favour);
            Assert.IsFalse(Log.InkIsDue(SeaSaveBridge.Day), "he comes twice on one day");

            yield return Seconds(4f);
            Assert.AreEqual(SeaFavour.Whole, Log.favour, "the hour runs while nobody fishes");
            yield return Until(() => !ink.Present, "Ink on his way", 40f);
            var spot = voyage.Fishing.GetComponent<FishingSpot>();
            ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, HeroRoom.Near(voyage.Fishing.transform.position));
            yield return Until(() => spot.ShouldShowFishingPrompt, "F at the rail", 10f);
            Assert.IsTrue(FishingAction.TryStartLakeCast(spot, out string why), why);
            yield return Until(() => FishingLakePlaySession.LineInWater, "the line in the water", 10f);
            float before = Log.favour;
            yield return Seconds(2f);
            Assert.AreEqual(2f, before - Log.favour, .2f, "it runs at another speed than the game");
            Assert.AreEqual(FishingBaitUseBridge.BasicBaitId, FishingLakePlaySession.PutAway());
            before = Log.favour;
            yield return Seconds(2f);
            Assert.AreEqual(before, Log.favour, "it goes on without the line");

            // Without shells there is a talk and no favour.
            Log.inkDay = 0;
            Log.favour = 0f;
            Assert.IsTrue(Bag.TryRemoveItem(Hero, SeaFavour.Shell, 2));
            SeaInk.Called = true;
            yield return Until(() => ink.Beside, "Ink once more", 60f);
            Assert.IsFalse(PearlStage.IsOpen, "his scene comes a second time");
            yield return Seconds(1f);
            ink.Talk();
            yield return Listen("the second talk");
            yield return Until(() => SeaBoardingPanel.IsOpen, "the card", 10f);
            SeaBoardingPanel.Accept();
            yield return Seconds(.5f);
            Assert.AreEqual(0f, Log.favour, "two shells are enough for him");
            Assert.AreEqual(2, Bag.CountItem(Hero, SeaFavour.Shell));
        }

        // ---- the Overdue Fleet --------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator TheFleet_IsHeardFirst_SeenOnce_AndTurnsAwayInAnotherDistrict()
        {
            yield return Begin(WeatherType.Sunny, 13);
            yield return AtSea(new Vector2(40f, -12f));
            var voyage = SeaVoyage.Live;
            var fleet = voyage.Fleet;
            var spot = voyage.Fishing.GetComponent<FishingSpot>();
            ZoneSceneTeleport.ApplyToPlayer(PlayerStats.Instance.gameObject, HeroRoom.Near(voyage.Fishing.transform.position));
            yield return Until(() => spot.ShouldShowFishingPrompt, "F at the rail", 10f);
            Assert.IsTrue(FishingAction.TryStartLakeCast(spot, out string why), why);
            Assert.AreEqual(4, Bag.CountItem(Hero, FishingBaitUseBridge.BasicBaitId));
            SeaFleet.Called = true;
            yield return Until(() => fleet.Present, "the accordion", 20f);
            Assert.IsFalse(fleet.Hunting, "they shoot before anybody hears them");
            Assert.AreEqual(3, fleet.Ships.Count);

            // With a line in the water: their scene does not take the rod away, and E takes the wheel at once.
            yield return Watch(SeaTales.Fleet);
            Assert.IsTrue(fleet.Hunting && Log.fleetMet);
            Assert.IsTrue(FishingLakePlaySession.IsActive, "the scene ended the fishing");
            fleet.ToTheWheel();
            Assert.IsTrue(voyage.Steering && !FishingLakePlaySession.IsActive);
            Assert.AreEqual(5, Bag.CountItem(Hero, FishingBaitUseBridge.BasicBaitId), "the bait went overboard");
            voyage.LetGo();
            yield return Seconds(.4f);
            Assert.AreEqual("TakeWheelNow", PressE(), "E is for something else while they are near");
            Assert.IsTrue(voyage.Steering);

            // Every ring is seen for more than a second before its ball is there, and no hull ever stands on land.
            int rings = 0, before = 0;
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                voyage.Helm = new Vector2(0f, fleet.Ring is { } ring && ring.y < voyage.At.y - 1.35f ? 1f : -1f);
                if (fleet.Rings > before) rings++;
                before = fleet.Rings;
                foreach (var ship in fleet.Ships) Assert.IsTrue(SeaShores.Open(ship.At + Vector2.down * .3f, 2f, 0f, voyage.NoNameThere), $"{ship.name} on land at {ship.At}");
                yield return null;
            }
            Assert.Greater(rings, 0, "no ring on the water");
            Assert.IsFalse(fleet.Took, "whoever steers out of the ring is hit");

            voyage.Helm = null;
            Put(SeaMap.Isles[0].Middle + Vector2.down * (SeaMap.Isles[0].Half.y + 6f));
            yield return Seconds(.2f);
            Assert.IsFalse(fleet.Hunting || fleet.Near, "they follow into the light");
            Assert.AreEqual(0, fleet.Rings);
            Assert.AreEqual(SeaSaveBridge.Day, Log.fleetDay);
            yield return Until(() => !fleet.Present, "the empty sea", 30f);
            Assert.IsTrue(Log.aboard && !Log.homeDue);
            Assert.AreEqual(0, Log.fleetCaught);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator WhoeverIsHit_LosesTheRestOfTheDay_AndNothingElse()
        {
            yield return Begin(WeatherType.Sunny, 13);
            yield return AtSea(new Vector2(40f, -12f));
            var fleet = SeaVoyage.Live.Fleet;
            Assert.IsTrue(Bag.TryAddItem(Hero, "sea_squid", 2) && Bag.TryAddItem(Hero, "sea_betta", 1));
            var had = new[] { "sea_squid", "sea_betta", "FishingRod", FishingBaitUseBridge.BasicBaitId, SeaFavour.Shell }.ToDictionary(id => id, id => Bag.CountItem(Hero, id));
            int gold = Ledger.Gold, day = SeaSaveBridge.Day;
            Log.fleetMet = true;
            Log.Bless(day);
            SeaFleet.Called = true;
            yield return Until(() => fleet.Hunting, "the hunt", 40f);
            Assert.IsFalse(PearlStage.IsOpen, "their scene comes a second time");
            for (float t = 0f; !fleet.Took; t += Time.deltaTime)
            {
                Assert.Less(t, SeaFleetRules.Hunt, "a boat that lies still is not hit");
                if (t < SeaFleetRules.Shots[0] + SeaFleetRules.RingSeconds) Assert.IsFalse(fleet.Took, "the first ball hits");
                yield return null;
            }
            yield return Listen("the captain, who is very polite");
            Assert.AreEqual(1, Log.fleetCaught);

            Time.captureDeltaTime = 0f;
            yield return Until(() => Here("Main"), "home", 40f);
            DailySummaryPanel page = null;
            yield return Until(() => (page = Object.FindFirstObjectByType<DailySummaryPanel>()) && page.gameObject.activeInHierarchy, "the page of the day", 40f);
            Assert.IsFalse(PearlStage.IsOpen, "the morning is told before the night is over");
            for (int i = 0; i < 300 && !PearlStage.IsOpen; i++)
            {
                if (page && page.gameObject.activeInHierarchy) page.Hide();
                yield return new WaitForSecondsRealtime(.1f);
                page = Object.FindFirstObjectByType<DailySummaryPanel>();
            }
            yield return Watch(SeaTales.Waking);
            Assert.AreEqual(day + 1, SeaSaveBridge.Day);
            Assert.Less(SeaNow.Hour, 8f);
            foreach (var (id, count) in had) Assert.AreEqual(count, Bag.CountItem(Hero, id), id + " is gone");
            Assert.AreEqual(gold, Ledger.Gold, "it cost gold");
            Assert.IsFalse(Log.aboard || Log.homeDue);
            Assert.IsTrue(Log.homeKnown);
            Assert.AreEqual((day, 0f), (Log.fleetDay, Log.favour), "Ink's hour goes on at home");

            // The next time it is short.
            Log.homeDue = true;
            yield return Until(() => PearlStage.IsOpen, "the short morning", 20f);
            Assert.AreEqual(SeaTales.Again, PearlStage.Scene);
            yield return Watch(SeaTales.Again);
            Assert.IsFalse(Log.homeDue);
        }

        // ---- the beach ----------------------------------------------------------------------------------------------------------------------

        [UnityTest, Timeout(300000)]
        public IEnumerator Tully_HasNewsAndAStory_AndNolandPaysMoreForFive()
        {
            yield return Begin(WeatherType.Sunny, 10);
            Log.boatSeen = true;
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, SeaTully.Stands + new Vector2(1.4f, -.4f));
            yield return Until(() => Here(LakeNavContext.LakeSceneName) && SeaTully.Live && SeaTully.Live.Here, "Tully");
            foreach (var (what, told) in new (string, Func<bool>)[] { ("who he is", () => Log.tullyMet), ("the news", () => Log.newsHeard == SeaSaveBridge.Day), ("a story", () => Log.storyDay == SeaSaveBridge.Day), ("nothing more", () => true) })
            {
                yield return Until(() => SeaTully.Live.Spot.Near, "the way to Tully", 10f);
                Assert.AreEqual("TalkToTully", PressE());
                yield return Listen(what);
                Assert.IsTrue(told(), what);
            }

            var fish = SeaNews.Fish(Log, SeaSaveBridge.Day);
            Assert.IsTrue(Bag.TryAddItem(Hero, fish.Id, 7));
            Log.Fish.soldDay = 0;
            int gold = Ledger.Gold, dear = SeaNews.More(fish.Price);
            for (int i = 0; i < 6; i++)
            {
                Assert.IsTrue(SeaMarket.TrySell(fish.Id), "number " + (i + 1));
                yield return new WaitForSecondsRealtime(.45f);
            }
            Assert.AreEqual(gold + 5 * dear + fish.Price, Ledger.Gold);
            Assert.AreEqual(SeaMarket.Budget(SeaNow.Power) - 5 * dear - fish.Price, SeaMarket.Left(Log, SeaSaveBridge.Day, SeaNow.Power), "the purse is not the same one");
            Assert.AreEqual(1, Bag.CountItem(Hero, fish.Id));

            Hour(20);
            yield return Seconds(.5f);
            Assert.IsFalse(SeaTully.Live.Here, "he sits there at night");
        }

        // ---- what Noland builds -------------------------------------------------------------------------------------------------------------

        private static Button Barter(string id) => NpcShopPanel.Instance.GetComponentsInChildren<Transform>(true).FirstOrDefault(one => one.name == "TideRow_" + id + SeaWords.Trade)?.GetComponentInChildren<Button>(true);

        private static int Owned(string id) => HouseDecorationSystem.Instance.CopyVirtualInventory().TryGetValue(id, out int n) ? n : 0;

        [UnityTest, Timeout(300000)]
        public IEnumerator Noland_BuildsForTheHouse_OfFishThatWereKept_AndSewsNewSails()
        {
            yield return Begin(WeatherType.Sunny, 10);
            var had = HouseDecorationSystem.Instance.CopyVirtualInventory();
            try
            {
                foreach (var (id, count) in new[] { ("sea_jelly", 4), ("sea_seahorse", 2), ("sea_manta", 1), ("sea_squid", 1), ("sea_sailfish", 2) }) Assert.IsTrue(Bag.TryAddItem(Hero, id, count), id);
                OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
                LakeNolandShopOpenGuard.OpenNolandShop(null);
                yield return null;
                NpcShopPanel.Instance.GetComponentsInChildren<Button>(true).Single(one => one.name == "TabSell").onClick.Invoke();
                yield return null;
                yield return null;
                int gold = Ledger.Gold, lamp = Owned("TIDE_01"), map = Owned("TIDE_08");
                Assert.AreEqual(SeaWords.NolandIdea, SeaMarket.Remark());
                CollectionAssert.AreEquivalent(new[] { "TIDE_01", "TIDE_08", SeaMakings.Sails }, SeaMakings.All.Where(one => Barter(one.Id)).Select(one => one.Id), "he offers what he cannot build, or keeps quiet about what he can");
                // A right click tells about it: of a lamp as of furniture, of the sails as of the fish they are sewn from.
                bool Open(MonoBehaviour card) => card && (bool)card.GetType().GetField("panelOpen", All)!.GetValue(card);
                foreach (var (id, furniture) in new[] { ("TIDE_01", true), (SeaMakings.Sails, false) })
                {
                    Barter(id).transform.parent.GetComponentInChildren<NpcShopRowDetailClickTarget>().OnPointerClick(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Right });
                    yield return null;
                    Assert.AreEqual((furniture, !furniture), (Open(FurnitureDetailPanel.Instance), Open(ItemDetailPanel.Instance)), id);
                    FurnitureDetailPanelOpenBridge.Close();
                    ItemDetailPanelOpenBridge.Close();
                }
                foreach (string id in new[] { "TIDE_01", "TIDE_08", SeaMakings.Sails })
                {
                    Barter(id).onClick.Invoke();
                    yield return null;
                    yield return null;
                    Assert.IsFalse(Barter(id), id + " is offered again without a fish for it");
                }
                Assert.AreEqual((lamp + 1, map + 1), (Owned("TIDE_01"), Owned("TIDE_08")));
                CollectionAssert.AreEqual(new[] { 1, 2, 0, 0, 1 }, new[] { "sea_jelly", "sea_seahorse", "sea_manta", "sea_squid", "sea_sailfish" }.Select(id => Bag.CountItem(Hero, id)), "he took more than he said, or less");
                Assert.AreEqual(gold, Ledger.Gold, "he asks for no gold");
                Assert.IsTrue(Log.sunSails);
                foreach (var piece in SeaMakings.All) Assert.IsFalse(SeaMakings.TryBuild(piece), piece.Name + " of nothing, or a second set of sails");
                Assert.AreEqual((1, 2, 1), (Bag.CountItem(Hero, "sea_jelly"), Bag.CountItem(Hero, "sea_seahorse"), Bag.CountItem(Hero, "sea_sailfish")));
                NpcShopPanel.Instance.Close();

                // The evening hangs on the Maybe Tuesday from now on, set and furled.
                yield return AtSea(SeaMap.Start);
                bool Hangs(string cloth) => Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Any(one => one.enabled && one.sprite && one.sprite.name.StartsWith(cloth, StringComparison.Ordinal));
                Assert.IsTrue(Hangs("lb_sunsail") || Hangs("lb_sunrig"));
                Assert.IsFalse(Hangs("lb_sail") || Hangs("lb_rig"), "she has two sets of sails up");
            }
            finally { HouseDecorationSystem.Instance.ReplaceVirtualInventoryFromSave(had); }
        }

        // ---- after the story of the city ----------------------------------------------------------------------------------------------------

        private static PearlLog Told(int ending) => new() { at = "r5_waking", trips = 5, ending = ending, toldDay = SeaSaveBridge.Day - 1 };

        /// <summary>What stands in the bubble over somebody's head.</summary>
        private static bool Muttered(string words) => GameObject.Find("HeroSpeechBubble") is { } bubble && bubble && bubble.GetComponentsInChildren<Text>().Any(one => one.text == words);

        [UnityTest, Timeout(400000)]
        public IEnumerator OnTheWhaleRoad_SheWavesWithHerTail_IfTheGateWasOpened()
        {
            yield return Begin(WeatherType.Sunny, 11);
            Log.pearl = Told(1);
            yield return AtSea(SeaMap.WhaleRoad + new Vector2(0f, 3f));
            var life = Object.FindFirstObjectByType<SeaLife>();
            yield return Until(() => life.WhalePasses, "something large under the water");
            yield return Until(() => life.Waving, "her tail", 90f);
            Assert.IsFalse(life.WhalePasses, "she is under the water and over it");
            Assert.AreEqual(SeaWords.HerTail, SeaTalk.Line);
            var tail = GameObject.Find("Tail").GetComponent<SpriteRenderer>();
            Assert.Less(tail.transform.position.x, -3f, "beside the boat, on the side where the screen is free");
            var seen = new List<string>();
            while (life.Waving)
            {
                float left = Camera.main.WorldToViewportPoint(tail.bounds.min).x, right = Camera.main.WorldToViewportPoint(tail.bounds.max).x;
                Assert.IsTrue(left > -.01f && right < 1.01f, $"cut off by the edge of the picture: {left} to {right}");
                if (seen.Count == 0 || seen[^1] != tail.sprite.name) seen.Add(tail.sprite.name);
                yield return null;
            }
            CollectionAssert.AreEqual(Enumerable.Range(0, 14).Select(i => "lb_tail-" + i), seen);
            yield return null;
            Assert.IsTrue(Muttered(SeaWords.BigSeal), "the captain has not noticed her");
            Assert.IsFalse(tail.enabled);

            // Before that, and after the other ending, there is only the shadow.
            var next = typeof(SeaLife).GetField("nextWhale", All)!;
            Log.pearl = Told(2);
            next.SetValue(life, 0f);
            yield return Until(() => life.WhalePasses, "the shadow", 30f);
            while (life.WhalePasses)
            {
                Assert.IsFalse(life.Waving);
                yield return null;
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AMinuteBeforeNine_AWholeTownIsHeard_IfItSang()
        {
            yield return Begin(WeatherType.Sunny, 19);
            Log.pearl = Told(1);
            yield return AtSea(SeaMap.Start);
            Hour(20, 58);
            yield return Until(() => SeaNow.Hour > 20.995f, "nine o'clock", 30f);
            Assert.AreNotEqual(SeaWords.SongBelow, SeaTalk.Line, "nobody sings to an open gate");
            yield return Until(() => Muttered(SeaWords.Late), "the captain's warning");
            yield return Until(() => !Muttered(SeaWords.Late), "its end");
            typeof(SeaVoyage).GetField("late", All)!.SetValue(SeaVoyage.Live, false);
            Hour(20, 57);
            Log.pearl = Told(2);
            yield return Until(() => SeaTalk.Shown && SeaTalk.Line == SeaWords.SongBelow, "the song", 30f);
            Assert.That(SeaNow.Hour, Is.InRange(20.98f, 21.11f));
            Assert.IsTrue(SeaNow.Free, "whoever steers has to stand still for it");
            // The captain lets them finish, and only then says how late it is. Once an evening is enough.
            Assert.IsFalse(Muttered(SeaWords.Late));
            yield return Until(() => Muttered(SeaWords.Late), "the captain's warning", 30f);
            Assert.Greater(SeaNow.Hour, 21.1f);
            Hour(20, 57);
            for (float t = 0f; t < 9f; t += Time.deltaTime)
            {
                Assert.AreNotEqual(SeaWords.SongBelow, SeaTalk.Shown ? SeaTalk.Line : null, "twice on one evening");
                yield return null;
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheEarOfTheIsland_MovesOnlyWhenNobodyLooks()
        {
            yield return Begin(WeatherType.Sunny, 10);
            var cat = SeaMap.Isles.First(isle => isle.Id == "cat");
            yield return AtSea(cat.Middle + new Vector2(cat.Half.x + 9f, -7f));
            var ship = SeaVoyage.Live.Ship;
            var ear = GameObject.Find("Ear").GetComponent<SpriteRenderer>();
            foreach (var (side, looks) in new[] { (-1, true), (1, false), (-1, true) })
            {
                ship.Face(side, true);
                yield return null;
                yield return null;
                var seen = new HashSet<string>();
                for (float t = 0f; t < 9f && (looks || seen.Count < 3); t += Time.deltaTime)
                {
                    seen.Add(ear.sprite.name);
                    yield return null;
                }
                Assert.AreEqual(looks ? 1 : 3, seen.Count, looks ? "it moved while the bow looked at it" : "it never moves");
                if (looks) Assert.AreEqual("lb_ear-0", seen.Single());
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ASpecialFish_CanBeHeldUnderTheCaptainsNose_EveryTime()
        {
            yield return Begin(WeatherType.Sunny, 10);
            yield return AtSea(SeaMap.Start);
            var fish = SeaFish.Of("sea_sailfish");
            foreach (var (first, show) in new[] { (true, true), (false, true), (false, false) })
            {
                SeaCatchScene.Show(fish, 240, first, false);
                yield return Until(() => SeaCatchScene.IsOpen && Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Any(one => one.isActiveAndEnabled && one.text.EndsWith(SeaWords.ShowWake, StringComparison.Ordinal)), "the key for it", 20f);
                for (int i = 0; i < 200 && SeaCatchScene.IsOpen && !SeaTalk.IsOpen; i++)
                {
                    if (show) SeaCatchScene.Show();
                    else SeaCatchScene.Turn();
                    yield return null;
                }
                var heard = new List<string>();
                for (int i = 0; i < 60; i++)
                {
                    if (SeaTalk.IsOpen && (heard.Count == 0 || heard[^1] != SeaTalk.Line)) heard.Add(SeaTalk.Line);
                    if (SeaTalk.IsOpen) SeaTalk.Press();
                    yield return null;
                }
                var expected = !show ? Array.Empty<string>() : first ? new[] { SeaWords.HoldUp, SeaWords.WellDone, SeaWords.Shown("sailfish") } : new[] { SeaWords.HoldUp, SeaWords.Shown("sailfish") };
                CollectionAssert.AreEqual(expected, heard);
                yield return Until(() => SeaNow.Free, "the hands free again", 10f);
            }
        }
    }
}
#endif
