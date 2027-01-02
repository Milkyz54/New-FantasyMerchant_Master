using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Story;
using FantasyMerchant.City;
using FantasyMerchant.Utilities;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The window is closed in the middle of the game. The editor does not close with the game, so what the game is asked at that moment is asked here; then Play
    /// mode ends, and the next start shows what was kept. Everything stored is wiped first, so these run only in a copy of the project with a company name of its own.
    /// </summary>
    public sealed class SaveOnCloseTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Merchant = "HR000", Bench = "MER_01";
        private static readonly string[] Stores = { "FantasyMerchant.SaveFile", "FantasyMerchant.SaveFile.OldSlot", "FantasyMerchant.SaveFile.ActiveSlot", "FantasyMerchant.SaveFile.Profile.v1" };

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && !StudioLogoScene.IsVisible && Object.FindFirstObjectByType<SaveSystem>() && LedgerSystem.Instance &&
            DailyCycleSystem.Instance && HouseDecorationSystem.Instance && HeroInventorySystem.Instance && HeroProgressionSystem.Instance && MerchantProgressionSystem.Instance;

        private static (int gold, int day) Now => (LedgerSystem.Instance.Gold, DailyCycleSystem.Instance.TotalDaysElapsed + 1);

        private static int Benches => HouseDecorationSystem.Instance.GetVirtualCount(Bench) + HouseDecorationSystem.Instance.GetPlacedItems().Count(one => one.itemId == Bench);

        private static int Hour => Object.FindFirstObjectByType<GameClock>().Hour;

        private static string Stored() => string.Join("\n", Stores.Select(key => key + "=" + (PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : "-")));

        private static void Told(string when) => Debug.Log($"CLOSING {when}: {SceneManager.GetActiveScene().name}, day {Now.day}, {Hour}:00, gold {Now.gold}, benches {Benches}");

        [UnityTest, Timeout(600000)]
        public IEnumerator PhaseTwo_PlacedCitySurvivesRemovalAndRestart()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var lots = BuildingSystem.Instance;
            void Place(string code)
            {
                InventorySystem.Instance.AddItem(code, 1);
                Assert.IsTrue(lots.TryPlaceFromInventory(code), code);
            }
            Place("FP001");
            Place("AF001");
            yield return SceneManager.LoadSceneAsync("CityIndoor");
            yield return Seconds(.6f);
            Place("RS001");
            Place("RS001");
            Place("EC001");
            var shop = new MikChangShop(null);
            foreach (string id in new[] { "UT001", "UT002" })
            {
                Assert.IsTrue(shop.TryPurchaseBlueprint(id, out string why), why);
                Assert.IsTrue(lots.TryPlaceFromInventory(id));
            }
            Assert.AreEqual(GamePhase.Phase2, GamePhaseManager.Current);
            Place("RS002");
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current);
            var save = Object.FindFirstObjectByType<SaveSystem>();
            var old = save.CaptureCurrentState();
            old.cityPhase = 0;
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            save.ApplySaveFile(old);
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current, "old slot with all requirements");
            var last = lots.GetPlacedBuildings().Single(p => p.buildingId == "RS002");
            Assert.IsTrue(lots.TryReturnPlacedToInventory(last.instanceGuid));
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current);
            yield return Seconds(SaveOnClose.SettleSeconds + 1f);
            Assert.IsTrue(SaveOnClose.MayClose());
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current);
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            Assert.AreEqual(GamePhase.Phase1, GamePhaseManager.Current);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator PhaseTwo_UtilitiesLastAdvanceTheCity()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            yield return SceneManager.LoadSceneAsync("CityIndoor");
            yield return Seconds(.6f);
            var lots = BuildingSystem.Instance;
            foreach (string id in new[] { "EC001", "EC002", "EC003" })
            {
                InventorySystem.Instance.AddItem(id, 1);
                Assert.IsTrue(lots.TryPlaceFromInventory(id));
            }
            Assert.AreEqual(GamePhase.Phase1, GamePhaseManager.Current);
            var shop = new MikChangShop(null);
            foreach (string id in new[] { "UT002", "UT001" })
            {
                Assert.IsTrue(shop.TryPurchaseBlueprint(id, out string why), why);
                Assert.IsTrue(lots.TryPlaceFromInventory(id));
            }
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator PhaseTwo_HeartsAloneNoLongerAdvanceTheCity()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            Assert.AreEqual(GamePhase.Phase1, GamePhaseManager.Current);
            yield return SceneManager.LoadSceneAsync("CityIndoor");
            yield return Seconds(.6f);
            var shop = new MikChangShop(Resources.Load<UtilityBlueprintData>("Data/UtilityBlueprintData"));
            foreach (var code in new[] { "UT001", "UT002" })
            {
                Assert.IsTrue(shop.TryPurchaseBlueprint(code, out string why), why);
                Assert.IsTrue(BuildingSystem.Instance.TryPlaceFromInventory(code), code);
            }
            Assert.AreEqual(GamePhase.Phase2, GamePhaseManager.Current);
            var city = Object.FindFirstObjectByType<CityBuildingSystem>();
            Assert.Zero(city.UnlockedBuildingCount);
            Assert.IsFalse(city.Unlock("EC001", BossHeartItemRules.HeartT1));
            InventorySystem.Instance.AddItem(BossHeartItemRules.HeartT1, 3);
            for (int i = 1; i <= 3; i++)
            {
                string code = "EC00" + i;
                Assert.IsTrue(city.Unlock(code, BossHeartItemRules.HeartT1), code);
                Assert.IsTrue(city.Unlock(code, BossHeartItemRules.HeartT1));
                Assert.AreEqual(i, city.UnlockedBuildingCount);
                Assert.AreEqual(3 - i, BossHeartItemRules.CountTier(InventorySystem.Instance, BossHeartItemRules.HeartT1));
                Assert.AreEqual(GamePhase.Phase2, GamePhaseManager.Current);
            }
            var save = Object.FindFirstObjectByType<SaveSystem>();
            var slot = save.CaptureCurrentState();
            save.ApplySaveFile(slot);
            Assert.AreEqual(GamePhase.Phase2, GamePhaseManager.Current, "new saves need actual construction");
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            UtilityBlueprintRegistry.ResetForTests();
            slot.cityPhase = 0;
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            save.ApplySaveFile(slot);
            Assert.AreEqual(GamePhase.Phase3, GamePhaseManager.Current, "legacy heart unlock before utility restore");
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator PhaseTwo_BlueprintPricesFromShopToPlacement()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            yield return SceneManager.LoadSceneAsync("CityIndoor");
            yield return Seconds(.6f);
            var ledger = LedgerSystem.Instance;
            ledger.SetStartingGold(50000);
            ledger.Initialize();
            var shop = new MikChangShop(Resources.Load<UtilityBlueprintData>("Data/UtilityBlueprintData"));
            var panel = MikChangShopPanel.EnsureInstance();
            int i = 0;
            foreach (int price in new[] { 3000, 2000, 2500, 2800 })
            {
                string id = "UT00" + (++i);
                panel.Open(shop);
                var buy = GameObject.Find("Buy_" + id).GetComponent<Button>();
                Assert.IsTrue(buy.interactable, id);
                StringAssert.Contains(price + "G", buy.GetComponentInChildren<TMPro.TextMeshProUGUI>().text);
                int start = ledger.Gold;
                buy.onClick.Invoke();
                Assert.IsFalse(buy.interactable);
                Assert.IsFalse(shop.TryPurchaseBlueprint(id, out _));
                Assert.AreEqual(start - price, ledger.Gold, id);
                Assert.AreEqual(1, UtilityBlueprintHeroBagCountBridge.CountInActiveHero(id));
                panel.Close();
                Assert.IsTrue(BuildingSystem.Instance.TryPlaceFromInventory(id), id);
                Assert.IsFalse(BuildingSystem.Instance.TryPlaceFromInventory(id));
                Assert.AreEqual(0, UtilityBlueprintHeroBagCountBridge.CountInActiveHero(id));
                Assert.AreEqual(start - price, ledger.Gold, id);
                StringAssert.Contains($"Build: 0G \u00b7 Total: {price}G", UtilityBlueprintInfoCatalog.BuildInfoPanelBody(id));
                Assert.AreEqual(i < 2 ? GamePhase.Phase1 : GamePhase.Phase2, GamePhaseManager.Current);
            }
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator DemolishUtilities_RefundNoFreeTokenAndRestart()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var shop = new MikChangShop(null);
            var ledger = LedgerSystem.Instance;
            typeof(LedgerSystem).GetProperty("Gold").SetValue(ledger, 50000);
            foreach (var entry in shop.Data.entries)
            {
                string code = entry.buildingCode;
                UtilityBlueprintRegistry.UnlockBlueprint(code);
                UtilityBlueprintRegistry.MarkBuilt(code);
                var marker = new GameObject("Test_" + code);
                marker.AddComponent<UtilityPlacedBuildingMarkerTag>().Configure(code);
                Assert.IsTrue(UtilityPlacedBuildingUpgradeBridge.TryOpenUpgradePanel(code, marker));
                UtilityServicePanel.EnsureInstance().Close();
            }

            var events = new System.Collections.Generic.List<string>();
            PlacedBuildingDemolishBridge.TornDown += events.Add;
            foreach (var entry in shop.Data.entries)
            {
                string code = entry.buildingCode;
                int gold = ledger.Gold;
                var marker = GameObject.Find("Test_" + code);
                Assert.IsTrue(UtilityPlacedBuildingUpgradeBridge.TryOpenUpgradePanel(code, marker));
                var hammer = GameObject.Find("UtilityPanelRoot").transform.Find("DemolishButton").GetComponent<Button>();
                Assert.IsTrue(hammer.interactable);
                hammer.onClick.Invoke();
                var yes = GameObject.Find("DemolishConfirm").transform.Find("Confirm").GetComponent<Button>();
                yes.onClick.Invoke();
                yes.onClick.Invoke();
                Assert.AreEqual(gold + entry.blueprintPriceGold / 2, ledger.Gold, code);
                Assert.IsFalse(UtilityBlueprintRegistry.IsUnlocked(code));
                Assert.IsFalse(UtilityBlueprintRegistry.IsBuilt(code));
                var manager = UtilitiesManager.GetOrCreateForTests();
                UtilityService Service(string id) => manager.GetServiceByBuildingCode(id) ?? UtilityUbServicesRuntimeBridge.GetService(id);
                Assert.AreEqual(0, Service(code).Tier);
                if (code == "UT001" || code == "UT002")
                {
                    Assert.Greater(Service("UT003").Tier, 0);
                    Assert.Greater(Service("UT004").Tier, 0);
                }
                UtilityBlueprintInventorySyncBridge.SyncMissingTokens(shop.Data);
                Assert.IsFalse(UtilityBlueprintHeroBagCountBridge.HasTokenInActiveHero(code), code);
                gold = ledger.Gold;
                Assert.IsTrue(shop.TryPurchaseBlueprint(code, out var reason), reason);
                Assert.AreEqual(gold - entry.blueprintPriceGold, ledger.Gold);
                Assert.IsTrue(UtilityBlueprintHeroBagCountBridge.HasTokenInActiveHero(code));
                // Replace the first pair before purchasing water and transit.
                if (code == "UT001" || code == "UT002")
                {
                    Assert.IsTrue(MikChangShopInventoryBridge.TryConsumeBlueprintToken(code));
                    UtilityBlueprintRegistry.MarkBuilt(code);
                    Service(code).SetTierForTesting(1);
                }
                yield return null;
                Assert.IsFalse(marker);
            }
            PlacedBuildingDemolishBridge.TornDown -= events.Add;
            CollectionAssert.AreEqual(new[] { "UT001", "UT002", "UT003", "UT004" }, events);
            Assert.AreEqual(44850, ledger.Gold);
            Assert.IsTrue(SaveOnClose.MayClose());
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual(44850, LedgerSystem.Instance.Gold);
            Assert.IsFalse(UtilityBlueprintRegistry.IsBuilt("UT003"));
            Assert.IsFalse(UtilityBlueprintRegistry.IsBuilt("UT004"));
            Assert.IsTrue(UtilityBlueprintHeroBagCountBridge.HasTokenInActiveHero("UT004"));
            yield return new ExitPlayMode();
        }

        private static void Blank()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            SaveFileOnDiskTests.Wipe();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        private static void Title(string answer) => typeof(OnboardingTitleScreenModal).GetMethod(answer, Any).Invoke(Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include), null);

        private static bool Press(string label)
        {
            var button = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(one => one.isActiveAndEnabled && one.interactable && one.GetComponentInChildren<Text>() is { } text && text.text == label);
            if (button) button.onClick.Invoke();
            return button;
        }

        /// <summary>From the title page through every page on the way, and on until the hero stands where they belong.</summary>
        private static IEnumerator Into(string answer)
        {
            while (!Up) yield return null;
            Title(answer);
            yield return null;
            for (int i = 0; i < 3000 && (OnboardingHeroCreateModal.IsVisible || OnboardingCharacterCreateModal.IsVisible || IntroStoryModal.IsVisible); i++)
            {
                _ = Press(OnboardingEntryCopyRules.HeroCreateConfirmLabel) || Press(OnboardingEntryCopyRules.CharacterCreateConfirmLabel) || Press(IntroStoryRules.SkipLabel);
                for (int frame = 0; frame < 5; frame++) yield return null;
            }
            Assert.IsFalse(OnboardingHeroCreateModal.IsVisible || OnboardingCharacterCreateModal.IsVisible || IntroStoryModal.IsVisible, "the game does not begin");
            yield return Seconds(SaveOnClose.SettleSeconds + 1f);
            Told("in the game");
        }

        private static IEnumerator Seconds(float much)
        {
            float until = Time.unscaledTime + much;
            for (int frame = 0; frame < 90 || Time.unscaledTime < until; frame++) yield return null;
        }

        private static IEnumerator Arrive(string scene)
        {
            for (int i = 0; i < 2400 && (SceneManager.GetActiveScene().name != scene || SceneCurtain.Covers); i++) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, "the hero is somewhere else");
            for (int i = 0; i < 30; i++) yield return null;
        }

        // What the game does when it ends itself after having waited: in the built game Application.Quit asks once more.
        private static int asked;
        private static bool may;

        private static void Listen()
        {
            (asked, may) = (0, false);
            typeof(SaveOnClose).GetField("leave", Any).SetValue(null, (Action)(() =>
            {
                asked++;
                may = SaveOnClose.MayClose();
            }));
        }

        private static IEnumerator Waited(string where)
        {
            for (float until = Time.unscaledTime + SaveOnClose.LongestWait + 8f; asked == 0 && Time.unscaledTime < until;) yield return null;
            Assert.AreEqual((1, true), (asked, may), "the window does not close after the wait " + where);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_MarketAndSea()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            var save = Object.FindFirstObjectByType<SaveSystem>();
            var b = DebtSaveBridge.Current(save);
            Assert.IsTrue(b.RecordPage(1));
            foreach (DebtClue clue in Enum.GetValues(typeof(DebtClue))) b.Collect(clue, 40);
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Tea));
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Loop));
            for (int i = 0; i < 7; i++) Assert.IsTrue(b.Road.Observe(i));
            for (int page = 2; page <= 4; page++) Assert.IsTrue(b.RecordPage(page));
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Lantern));
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Seal));
            Assert.AreEqual(DebtAnswer.Solved, b.Road.Answer(1, 2, 1, 2, 12));
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Map));
            for (int i = 0; i < 50; i++)
            {
                var visit = b.Visit;
                Assert.IsTrue((bool)visit.GetType().GetMethod("Board", Any).Invoke(visit, new object[] { 11 + 10 * i, 2 }));
                foreach (int id in new[] { 3, 4, 7 }) visit.GetType().GetMethod("Greet", Any).Invoke(visit, new object[] { id });
                visit.GetType().GetMethod("Back", Any).Invoke(visit, null);
            }
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Jun));
            Assert.IsTrue(b.Road.Finish(b, PlumBeat.Receipt));
            Assert.AreEqual(DebtAnswer.Solved, b.Road.Answer(2, 5, 3, 0, 12));
            Assert.AreEqual(DebtAnswer.Solved, b.Road.Answer(3, 2, 4, 1, 12));
            Assert.AreEqual(DebtAnswer.Solved, b.Answer(4, DebtClue.Postmark, DebtClue.Lantern, 4, 40));
            Assert.AreEqual(DebtAnswer.Solved, b.Answer(5, DebtClue.Letter, DebtClue.Note, 2, 40));
            Assert.AreEqual(DebtAnswer.Solved, b.Answer(6, DebtClue.Clerk, DebtClue.Signature, 3, 40));
            for (int day = 71; day <= 75; day++) b.Final.Observe(day, 80);
            Assert.IsTrue(b.Final.Mix(b));
            Assert.IsTrue(b.Final.Decide(b, 75, 2, 0, 25000, Settlement.Pay, null));
            var log = SeaSaveBridge.Of(save);
            for (int day = 1; day <= 120 && !log.aboard; day++)
                for (int hour = 6; hour < 23 && !log.aboard; hour++) log.Board(day, hour, _ => true);
            Assert.IsTrue(log.aboard);
            log.Pearl.Find(PearlClue.Receipt);
            log.Pearl.Find(PearlClue.Page);
            log.Pearl.BuyBack(PearlDebt.Blue);
            log.Pearl.trips = 1;
            log.Pearl.ending = 1;
            var paw = log.Paw;
            paw.crossing = CrossingState.Bells;
            paw.Arrive();
            foreach (int mark in new[] { PawSeen.Printed, PawSeen.SatDown, PawSeen.Same, PawSeen.WalkA, PawSeen.WalkB }) paw.Set(mark);
            paw.dreamDone = paw.afterCloth = true;
            paw.End(PawEnding.Choose, 75);
            yield return Seconds(.6f);
            for (int n = 41; n <= 69; n++) Assert.AreEqual(n != 56, book.Has(n), "award " + n);
            Assert.IsFalse(book.Has(70) || book.Has(71) || book.Has(72));
            log.Pearl.ending = 2;
            yield return Seconds(.6f);
            Assert.IsTrue(book.Has(56));
            foreach (var path in new[] { Settlement.Town, Settlement.Sign })
            {
                var other = DebtJournal.Start(1);
                for (int page = 1; page <= 4; page++) other.RecordPage(page);
                for (int day = 71; day <= 75; day++) other.Final.Observe(day, 80);
                Assert.IsTrue(other.Final.Mix(other));
                Assert.IsTrue(other.Final.Decide(other, 75, 2, 0, 25000, path, new[] { "niko", "marisa", "set", "astra" }));
                typeof(DebtSaveBridge).GetMethod("Restore", Any).Invoke(null, new object[] { save,
                    new GameSaveFile { forgottenDebt = new DebtSaveSnapshot { version = 1, journal = other } } });
                yield return Seconds(.6f);
                Assert.IsTrue(book.Has(68 + (int)path));
            }
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_EndingsCountOnce()
        {
            Blank();
            // A returning player has every ending but still lacks the first sale.
            PlayerPrefs.SetString("FantasyMerchant.Trophies.v1", string.Join(",", Enumerable.Range(2, 78)));
            PlayerPrefs.Save();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            Assert.AreEqual(75, book.Count(80));
            Assert.IsFalse(book.Has(80));
            MerchantExpSaleBridge.OnSaleGoldEarned(1);
            Assert.IsTrue(book.Has(1) && book.Has(80));
            Assert.AreEqual(76, book.Count(80));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_NeighboursAndFarm()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            var bag = InventorySystem.Instance;
            var farm = Farm.AnimalFarmSystem.Instance;
            Assert.IsTrue(farm.TryRegisterPen("award-pen", "AF001"));
            int at = 0;
            foreach (var def in ItemDatabase.GetAnimalDefinitions())
            {
                bag.AddItem(def.id, 1);
                Assert.IsTrue(farm.TryAssignAnimalToSlot("award-pen", at++, def.id), def.id);
            }
            Assert.IsTrue(book.Has(13) && book.Has(14));
            var people = NPC.NPCRelationshipSystem.Instance;
            foreach (var id in new[] { "niko", "puri", "marisa", "marin", "namisa", "ayumi", "astra", "rawin", "set", "mawinie" })
                Assert.IsTrue(people.RegisterDailyTalk(id), id);
            for (int i = 0; i < 50; i++)
            {
                people.ResetDailyFlags();
                Assert.IsTrue(people.RegisterGiftGiven("puri", "Apple"));
            }
            yield return Seconds(.6f);
            for (int n = 33; n <= 36; n++) Assert.IsTrue(book.Has(n), "award " + n);
            Assert.IsTrue(people.TryGetRelationshipState("puri", out var state));
            state.redHearts = state.pinkHearts = 10;
            bag.AddItem(NPC.MarriageSystem.WeddingRingItemId, 1);
            Assert.IsTrue(NPC.MarriageSystem.Instance.TryPropose("puri"));
            Assert.IsTrue(book.Has(37) && !book.Has(39));
            Assert.IsFalse(book.Has(38));
            yield return Seconds(WeddingSceneHost.AnswerSeconds + .6f);
            var wedding = Object.FindFirstObjectByType<WeddingScene>();
            Assert.NotNull(wedding);
            wedding.Skip();
            yield return Seconds(1.5f);
            Assert.IsTrue(book.Has(38));
            NPC.MarriageSystem.Instance.TryGrantDailyGiftFromSpouse();
            Assert.IsTrue(book.Has(40));
            ErrorToastBridge.ShowBagFull();
            Assert.IsTrue(book.Has(74));
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(160);
            yield return Seconds(.6f);
            Assert.IsTrue(book.Has(79));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_ProductionAndSea()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            MerchantExpSaleBridge.OnSaleGoldEarned(2999999);
            Assert.IsFalse(book.Has(6));
            MerchantExpSaleBridge.OnSaleGoldEarned(1);
            for (int n = 3; n <= 6; n++) Assert.IsTrue(book.Has(n));
            LedgerSystem.Instance.RecordTodayItemCollected(999);
            Assert.IsFalse(book.Has(11));
            LedgerSystem.Instance.RecordTodayItemCollected(1);
            Assert.IsTrue(book.Has(11));
            var fishing = new GameObject("Rod", typeof(BoxCollider2D)).AddComponent<SeaFishing>();
            fishing.enabled = false;
            var hook = typeof(SeaFishing).GetField("hooked", Any);
            var fish = SeaFish.All.First(one => one.Tier == SeaTier.Common);
            hook.SetValue(fishing, fish);
            for (int i = 0; i < 99; i++) Assert.AreEqual(fish.Id, fishing.Caught());
            Assert.IsFalse(book.Has(15) || book.Has(16));
            fish = SeaFish.All.First(one => one.Tier == SeaTier.Special);
            hook.SetValue(fishing, fish);
            Assert.AreEqual(fish.Id, fishing.Caught());
            Assert.IsTrue(book.Has(15) && book.Has(16));
            Object.Destroy(fishing.gameObject);
            Assert.IsTrue(PearlStage.Show(PearlSeat.Rings, null));
            PearlStage.Turn();
            yield return Seconds(1f);
            Assert.IsFalse(book.Has(72));
            Assert.IsTrue(PearlStage.Show(PearlSeat.Rings, null));
            yield return Seconds(PearlStage.Length + 2f);
            Assert.IsTrue(book.Has(72));
            var manager = Object.FindFirstObjectByType<BossRaidManager>();
            var boss = new GameObject("Raid").AddComponent<RaidBossEnemy>();
            typeof(BossRaidManager).GetMethod("CompleteDeferredSpawn", Any).Invoke(manager, new object[] { boss });
            boss.Defeat();
            Assert.IsTrue(book.Has(31));
            var midnight = StaminaDepletionHandler.Instance;
            typeof(StaminaDepletionHandler).GetMethod("HandleHourChanged", Any).Invoke(midnight, new object[] { 0 });
            Assert.IsTrue(book.Has(73));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyCatalog_AllThirtyEightCanBePlaced()
        {
            if (!Application.companyName.StartsWith("MilkyzStudioQA")) Assert.Ignore("Isolated QA profile only");
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var main = SceneManager.GetActiveScene();
            var bag = InventorySystem.Instance;
            var lots = BuildingSystem.Instance;
            Assert.NotNull(lots);
            BuildingDataCatalog.EnsureLoaded();
            var entries = BuildingDataCatalog.Database.buildings;
            Assert.AreEqual(38, entries.Select(e => e.id).Distinct().Count());
            UtilityBlueprintRegistry.ResetForTests();
            lots.RestorePlacementsFromSave(System.Array.Empty<PlacedBuildingSnapshot>());
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Additive));
            var town = SceneManager.GetSceneByName("CityIndoor");
            yield return null;
            foreach (var entry in entries)
            {
                string id = entry.id;
                SceneManager.SetActiveScene(BuildingPlacementSceneRules.IsFarmPlacementBuilding(id) ? main : town);
                bool utility = UtilityBlueprintRegistry.IsUtilityBuildingCode(id);
                if (utility)
                {
                    UtilityBlueprintRegistry.UnlockBlueprint(id);
                    MikChangShopInventoryBridge.GrantBlueprintToken(id);
                }
                else bag.AddItem(id, 1);
                Assert.IsTrue(lots.TryPlaceFromInventory(id), id);
                Assert.IsTrue(utility ? UtilityBlueprintRegistry.IsBuilt(id) :
                    lots.GetPlacedBuildings().Any(b => b.buildingId == id), id);
            }
            yield return new WaitForSecondsRealtime(.6f);
            foreach (int n in new[] { 2, 17, 18, 23 }) Assert.IsTrue(TrophyBook.Current.Has(n), "award " + n);
            SceneManager.SetActiveScene(main);
            lots.RestorePlacementsFromSave(System.Array.Empty<PlacedBuildingSnapshot>());
            UtilityBlueprintRegistry.ResetForTests();
            yield return SceneManager.UnloadSceneAsync(town);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_City()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            yield return SceneManager.LoadSceneAsync("CityIndoor");
            yield return Seconds(.6f);
            var lots = BuildingSystem.Instance;
            var bag = InventorySystem.Instance;
            lots.RestorePlacementsFromSave(Array.Empty<PlacedBuildingSnapshot>());
            var bridge = typeof(PlacedBuildingDemolishBridge);
            for (int i = 0; i < 10; i++)
            {
                var id = i == 0 ? "PR002" : "WT003";
                bag.AddItem(id, 1);
                Assert.IsTrue(lots.TryPlaceFromInventory(id), id);
                var guid = lots.GetPlacedBuildings().Last().instanceGuid;
                if (i < 2) yield return Seconds(.6f);
                if (i == 0) Assert.GreaterOrEqual(CityScoreManager.Instance.GetLastNetCarbon(), 51);
                if (i == 1) Assert.IsTrue(book.Has(20) && book.Has(21));
                object[] quote = { id, guid, 0 };
                Assert.IsTrue((bool)bridge.GetMethod("Quote", Any).Invoke(null, quote), id);
                Assert.IsTrue((bool)bridge.GetMethod("TryDemolish", Any).Invoke(null, new object[] { id, guid, null, quote[2] }));
                Assert.IsTrue(book.Has(24));
                Assert.AreEqual(i + 1, book.Count(75));
            }
            Assert.IsTrue(book.Has(75));
            bag.AddItem("RS001", 1);
            Assert.IsTrue(lots.TryPlaceFromInventory("RS001"));
            string house = lots.GetPlacedBuildings().Last().instanceGuid;
            typeof(PlayerStats).GetField("level", Any).SetValue(PlayerStats.Instance, 6);
            LedgerSystem.Instance.SetStartingGold(53000);
            LedgerSystem.Instance.Initialize();
            Assert.IsTrue(lots.TryUpgradePlaced(house));
            Assert.IsFalse(book.Has(19));
            Assert.IsTrue(lots.TryUpgradePlaced(house));
            Assert.IsTrue(book.Has(19));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_Dungeon()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            yield return SceneManager.LoadSceneAsync("Dungeon");
            yield return Seconds(.5f);
            var dungeon = Combat.Dungeon.DungeonSystem.Instance;
            Assert.IsTrue(book.Has(25));
            PlayerStats.Instance.ApplyRuntimeVitals(9, 100, 100, 100);
            dungeon.RequestExitFromDungeon();
            Assert.IsTrue(book.Has(77) && book.Has(78));
            yield return Seconds(2f);
            yield return SceneManager.LoadSceneAsync("Dungeon");
            yield return Seconds(.5f);
            foreach (int floor in new[] { 5, 10 })
            {
                dungeon = Combat.Dungeon.DungeonSystem.Instance;
                PlayerStats.Instance.ApplyRuntimeVitals(100, 100, 100, 100);
                dungeon.SetFloor(floor);
                dungeon.RefreshSpawnForCurrentFloor();
                yield return null;
                foreach (var enemy in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None))
                    if (enemy && enemy.FloorBoss == null) enemy.TakeHit(999999);
                // The last minion spawns the boss synchronously. Do not give it a free attack.
                var boss = Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None).First(e => e.FloorBoss != null);
                if (floor == 5) PlayerStats.Instance.ApplyRuntimeVitals(1, 100, 100, 100);
                Assert.AreEqual(floor == 5 ? 1 : 100, PlayerStats.Instance.CurrentHp);
                boss.TakeHit(999999);
                yield return null;
                Assert.IsTrue(book.Has(26));
                Assert.IsTrue(book.Has(floor == 5 ? 28 : 30), "floor " + floor);
                Assert.AreEqual(floor == 10, book.Has(32), "unhurt " + floor);
            }
            Assert.IsTrue(book.Has(29));
            int remaining = 500 - (int)book.Count(27);
            Assert.Greater(remaining, 0);
            for (int i = 0; i < remaining; i++)
            {
                var enemy = new GameObject("Minion", typeof(SpriteRenderer), typeof(CircleCollider2D)).AddComponent<SimpleEnemy>();
                enemy.TakeHit(999999);
                Assert.AreEqual(i + 1 == remaining, book.Has(27));
                if (i % 20 == 19) yield return null;
            }
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TrophyProof_RestartAndNewGame()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var book = TrophyBook.Current;
            Assert.IsFalse(book.Has(7));
            var finance = Object.FindFirstObjectByType<CityFinanceSystem>();
            Assert.NotNull(finance);
            finance.SetLoansEnabled(true);
            Assert.IsTrue(finance.TryTakeLoan(finance.GetAvailablePlanIds().First()));
            LedgerSystem.Instance.SetStartingGold(100000);
            LedgerSystem.Instance.Initialize();
            Assert.IsTrue(finance.TryRepayOutstandingDebt(finance.OutstandingLoanDebt));
            Assert.IsTrue(book.Has(7));
            var city = Object.FindFirstObjectByType<CityBuildingSystem>();
            city.RestoreStateFromSave(new[] { new CityBuildingStateSnapshot { buildingId = "EC001", tier = 1 } });
            Assert.IsTrue(city.MarkBuildingDamaged("EC001"));
            Assert.IsTrue(city.RepairDamagedBuilding("EC001"));
            Assert.IsFalse(book.Has(22));
            Assert.IsTrue(city.ApplyRaidDamage("EC001", 100000, out bool wrecked) && wrecked);
            Assert.IsTrue(city.RepairDamagedBuilding("EC001"));
            Assert.IsTrue(book.Has(22));
            var season = Farm.DailyCycleEnvironmentResolver.ResolveSeasonSystem(DailyCycleSystem.Instance);
            var tile = new GameObject("Sowing").AddComponent<Farm.FarmTile>();
            var crop = ScriptableObject.CreateInstance<Farm.CropData>();
            for (int i = 0; i < 3; i++)
            {
                season.RefreshSeason(1 + i * 40);
                tile.Plant(crop);
                for (int day = 0; day < 90 && !tile.IsReady; day++) { tile.Water(); tile.AdvanceDay(); }
                int harvest = tile.Harvest();
                Assert.Greater(harvest, 0);
                LedgerSystem.Instance.RecordTodayItemCollected(harvest);
                Assert.AreEqual(i + 1, book.Count(12));
            }
            Object.Destroy(tile.gameObject);
            Object.Destroy(crop);
            Assert.IsTrue(book.Has(9) && book.Has(10) && book.Has(12));
            var ledger = LedgerSystem.Instance;
            ledger.SetStartingGold(11);
            ledger.Initialize();
            Assert.IsFalse(ledger.TryRecordExpense("NpcShop_test", 12));
            Assert.IsTrue(ledger.TryRecordExpense("NpcShop_test", 1));
            Assert.IsFalse(book.Has(76));
            Assert.IsTrue(ledger.TryRecordExpense("NpcShop_test", 1));
            Assert.IsTrue(book.Has(76));
            MerchantExpSaleBridge.OnSaleGoldEarned(2000);
            Assert.IsTrue(book.Has(1) && book.Has(3) && book.Has(8));
            Assert.AreEqual(9, ledger.Gold);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out var file));
            Assert.AreEqual(2000, file.trophyProgress.counts[4]);
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.IsTrue(TrophyBook.Current.Has(1) && TrophyBook.Current.Has(12));
            Assert.AreEqual(2000, TrophyBook.Current.Count(4));
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            Assert.IsTrue(TrophyBook.Current.Has(1));
            Assert.AreEqual(0, TrophyBook.Current.Count(4));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator ConditionAfterRestart_UsesLiveLimitsAndRemainingTime()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            var stats = PlayerStats.Instance;
            const string warrior = "HR001";
            HeroUnlockStateSystem.Instance.UnlockHero(warrior);
            Assert.IsTrue(HeroUnlockStateSystem.Instance.SetActiveHero(warrior));
            yield return Seconds(.5f);
            float plain = stats.MaxHp;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(warrior, "RG-WR01", 1));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag("RG-WR01", 0, out string reason), reason);
            yield return Seconds(.5f);
            Assert.AreEqual(plain + 15, stats.MaxHp);
            FoodBuffRuntimeBridge.ApplyFoodBuffs("Whetstone");
            FoodBuffRuntimeBridge.Give(FoodBuffStatKind.Stamina, 20, 125f);
            stats.StretchStamina();
            stats.ApplyRuntimeVitals(43, 32.5f, stats.MaxHp, stats.PlainMaxStamina);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out var file));
            Assert.AreEqual(43, file.heroCondition.hp);
            Assert.AreEqual(32.5f, file.heroCondition.stamina);
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            stats = PlayerStats.Instance;
            Assert.AreEqual(43, stats.CurrentHp);
            Assert.AreEqual(32.5f, stats.CurrentStamina, .01f);
            Assert.AreEqual(Mathf.Round(stats.PlainMaxStamina * 1.2f), stats.MaxStamina);
            Assert.AreEqual(6, FoodBuffRuntimeBridge.PercentOf(FoodBuffStatKind.ATK));
            var active = FoodBuffRuntimeBridge.GetActiveSnapshot();
            Assert.IsFalse(active.Single(e => e.Stat == FoodBuffStatKind.ATK).OfAHouse);
            var spa = active.Single(e => e.Stat == FoodBuffStatKind.Stamina);
            Assert.IsTrue(spa.OfAHouse);
            Assert.That(spa.ExpiresAt - Time.time, Is.InRange(105f, 125f));
            Assert.IsTrue(HeroUnlockStateSystem.Instance.SetActiveHero(warrior));
            yield return Seconds(.5f);
            float withRing = stats.MaxHp;
            var ring = new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight }
                .Single(slot => HeroFiveSlotEquipmentStore.GetEquipped(warrior, slot) == "RG-WR01");
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryUnequip(ring, out string why), why);
            yield return Seconds(.5f);
            Assert.AreEqual(withRing - 15, stats.MaxHp);
            Assert.AreEqual(43, stats.CurrentHp);
            stats.RestoreHpPercent(1);
            stats.RestoreStaminaPercent(1);
            Assert.IsTrue(SaveOnClose.MayClose());
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            stats = PlayerStats.Instance;
            Assert.AreEqual(stats.MaxHp, stats.CurrentHp);
            Assert.AreEqual(stats.MaxStamina, stats.CurrentStamina);
            foreach (var hand in new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight })
                Assert.AreNotEqual("RG-WR01", HeroFiveSlotEquipmentStore.GetEquipped(warrior, hand));
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            Assert.AreEqual(0, FoodBuffRuntimeBridge.GetActiveSnapshot().Count);
            Assert.AreEqual(PlayerStats.Instance.MaxHp, PlayerStats.Instance.CurrentHp);
            Assert.AreEqual(PlayerStats.Instance.MaxStamina, PlayerStats.Instance.CurrentStamina);
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator BeforeTheGameIsPlayed_TheOldGameStaysAsItIs()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(13);
            LedgerSystem.Instance.SetStartingGold(1250);
            LedgerSystem.Instance.Initialize();
            Assert.AreEqual((1250, 14), Now);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _), "the first game of all was closed, and nothing was written");
            yield return new ExitPlayMode();

            // On the title page, and while a new hero is being made.
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            yield return Seconds(SaveOnClose.SettleSeconds + 1f);
            string before = Stored();
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.AreEqual(before, Stored(), "closing the title page writes something");
            Title("OnNewGameClicked");
            yield return Seconds(SaveOnClose.SettleSeconds + 1f);
            Assert.IsTrue(OnboardingHeroCreateModal.IsVisible);
            before = Stored();
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.AreEqual(before, Stored(), "a game that has not begun is written over the old one");
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual((1250, 14), Now, "the old game is gone");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator InTheMiddleOfTheGame_EverythingIsKept_ButNotInAFight()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            Assert.IsTrue(SaveOnClose.MayClose());

            // Played on, and the Esc menu is open when the window is closed.
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            MerchantProgressionSystem.Instance.AddExp(40);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsSortMode.None)) clock.SetTime(15, 0, clock.Day, clock.Month, clock.Year);
            PauseMenuSetup.Open();
            yield return null;
            Assert.IsTrue(PauseMenuSetup.IsOpen);
            int gold = Now.gold;
            Vector3 stood = PlayerStats.Instance.transform.position;
            Assert.IsTrue(SaveOnClose.MayClose());
            Told("closed in the menu");
            SessionState.SetInt("gold", gold);
            SessionState.SetVector3("stood", stood);
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            gold = SessionState.GetInt("gold", 0);
            Assert.AreEqual((gold, 1), Now, "what was bought last is undone, for closing the window does not save");
            Assert.AreEqual(1, Benches);
            Assert.AreEqual(40, MerchantProgressionSystem.Instance.GetTotalExp());
            Assert.AreEqual(15, Hour);
            Assert.Less(Vector2.Distance(SessionState.GetVector3("stood", Vector3.zero), PlayerStats.Instance.transform.position), .6f, "the hero stands somewhere else");

            // Plan §11.5: never in the middle of a raid or a dungeon.
            LedgerSystem.Instance.RecordIncome("Test", 7);
            string before = Stored();
            var raid = Object.FindFirstObjectByType<BossRaidManager>();
            raid.ForceStartRaid();
            yield return null;
            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.AreEqual(before, Stored(), "a raid is saved in the middle");
            raid.AbortRaidStateForPersistence();
            PlayerStats.Instance.TakeDamage(100000);
            Assert.IsTrue(DeathPenaltyHandler.IsDeathFlowActive);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.AreEqual(before, Stored(), "a beaten hero is saved before they have paid for the way home");
            DeathPenaltyHandler.ResetFlowForTests();
            PlayerStats.Instance.RestoreHpPercent(1f);
            ZoneSceneTeleport.LoadSceneWithSpawn("Dungeon", Vector3.zero);
            yield return Arrive("Dungeon");
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.AreEqual(before, Stored(), "a dungeon is saved in the middle");
            Told("closed in the dungeon");
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual((SessionState.GetInt("gold", 0), 1), Now);
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator BetweenTwoPlacesAndAtNight_TheWindowWaitsForTheHero()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");

            // On the way to the lake.
            Listen();
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, new Vector3(0f, -2f, 0f));
            for (int i = 0; i < 60 && !SceneCurtain.Covers; i++) yield return null;
            Assert.IsTrue(SceneCurtain.Covers);
            string before = Stored();
            Assert.IsFalse(SaveOnClose.MayClose(), "closed between two places");
            Assert.IsFalse(SaveOnClose.MayClose(), "the second click does not wait");
            Assert.AreEqual(before, Stored(), "the hero stands nowhere, and is written down there");
            yield return Waited("on the way");
            Assert.IsFalse(SceneCurtain.Covers);
            Assert.IsTrue(PlayerPositionSaveBridge.TryLoad(out string scene, out Vector3 place, out _, out _));
            Assert.AreEqual(LakeNavContext.LakeSceneName, scene);
            Assert.Less(Vector2.Distance(place, PlayerStats.Instance.transform.position), .1f);
            Told("closed after the arrival");

            // Midnight: somebody brings the hero home. The night passes, and its summary waits for the player.
            Listen();
            yield return null;
            Assert.IsTrue(StaminaDepletionHandler.Instance.TakeHome("Time to go home"));
            yield return null;
            Assert.IsFalse(SaveOnClose.MayClose(), "closed on the way to bed");
            yield return Waited("for the night");
            Assert.IsTrue(DailySummaryPanelVisibilityBridge.IsOpen, "closed before the night was over");
            Assert.AreEqual(2, Now.day);
            Told("closed over the summary");
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual(2, Now.day, "the night is undone");
            Assert.AreEqual(6, Hour);
            Assert.AreEqual("Main", SceneManager.GetActiveScene().name);
            Assert.IsTrue(HouseInteriorManager.Instance.IsInsideHouse, "the hero does not wake at home");

            // In the own bed: over the summary it is the next morning already.
            var bed = Object.FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
            var tired = PlayerStats.Instance;
            tired.ApplyRuntimeVitals(31, 22, tired.MaxHp, tired.PlainMaxStamina);
            bed.Show();
            yield return Seconds(1f);
            bed.transform.Find("SleepButton").GetComponent<Button>().onClick.Invoke();
            for (int i = 0; i < 600 && !DailySummaryPanelVisibilityBridge.IsOpen; i++) yield return null;
            Assert.IsTrue(DailySummaryPanelVisibilityBridge.IsOpen);
            Assert.IsTrue(SaveOnClose.MayClose());
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            Assert.AreEqual(3, Now.day, "the night in bed is undone");
            Assert.AreEqual(PlayerStats.Instance.MaxHp, PlayerStats.Instance.CurrentHp);
            Assert.AreEqual(PlayerStats.Instance.MaxStamina, PlayerStats.Instance.CurrentStamina);
            Assert.AreEqual(6, Hour);

            // A curtain that never opens does not hold the window for ever, and nothing is written down behind it.
            Listen();
            before = Stored();
            typeof(SceneCurtain).GetProperty("Covers", Any).SetValue(null, true);
            Assert.IsFalse(SaveOnClose.MayClose());
            var host = Object.FindFirstObjectByType<SaveOnClose>();
            typeof(SaveOnClose).GetField("waited", Any).SetValue(host, SaveOnClose.LongestWait - .5f);
            yield return Waited("behind a curtain that hangs");
            Assert.AreEqual(before, Stored());
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator WhatHasBeenPaidFor_IsNotAskedForAgain()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");

            // The mermaid has the oyster in her hand and still speaks of it.
            var log = SeaSaveBridge.Now.Pearl;
            log.at = PearlStory.Pearl;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, PearlRules.Oyster, 1));
            typeof(PearlShoal).GetMethod("Pearl", Any).Invoke(null, new object[] { log });
            yield return null;
            Assert.IsTrue(PearlTalk.IsOpen);
            Assert.AreEqual(0, PearlMarket.Count(PearlRules.Oyster));
            Assert.IsTrue(SaveOnClose.MayClose());
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            log = SeaSaveBridge.Now.Pearl;
            Assert.AreEqual(0, PearlMarket.Count(PearlRules.Oyster));
            Assert.AreEqual(PearlStory.Dive, log.at, "she has taken the oyster, and wants another one");

            // She has her shells for the way down, and the window is closed before they have arrived.
            log.trips = 1;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, PearlRules.Shell, PearlRules.Fare));
            // Advance both clocks together. Otherwise the crossing replays the 10:00 raid on the way to 17:00.
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(16);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(16, 0, clock.Day, clock.Month, clock.Year);
            Listen();
            PearlTravel.Down(false);
            yield return null;
            Assert.AreEqual("down", PearlStage.Scene);
            Assert.AreEqual(0, PearlMarket.Count(PearlRules.Shell));
            Assert.IsFalse(SaveOnClose.MayClose(), "closed on the way down");
            yield return Waited("on the way down");
            Assert.AreEqual(PearlCity.Scene, SceneManager.GetActiveScene().name);
            Assert.IsFalse(SeaNow.Danger, "the afternoon trip replayed the morning raid");
            Assert.AreEqual(17, Hour);
            Told("closed in Pearlmere");
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            yield return Into("OnPlayOldClicked");
            yield return Arrive(PearlCity.Scene);
            Assert.AreEqual((2, 0), (SeaSaveBridge.Now.Pearl.trips, PearlMarket.Count(PearlRules.Shell)), "the way down was paid for, and the hero stands above");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator WhenNothingCanBeWritten_TheWindowStaysOnce()
        {
            Blank();
            yield return new EnterPlayMode();
            yield return Into("OnNewGameClicked");
            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
            Assert.IsFalse(SaveOnClose.MayClose(), "the window closes, and the day is lost without a word");
            Assert.IsTrue(ErrorModalController.IsVisible, "nobody says that the game was not saved");
            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
            Assert.IsFalse(SaveOnClose.MayClose(), "a double click is no answer");
            yield return Seconds(1.2f);
            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
            Assert.IsTrue(SaveOnClose.MayClose(), "the game can never be closed again");
            Assert.IsFalse(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _));

            // The disk has room again: saved at once.
            yield return Seconds(1.2f);
            Assert.IsTrue(SaveOnClose.MayClose());
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _));
            yield return new ExitPlayMode();
        }
    }
}
