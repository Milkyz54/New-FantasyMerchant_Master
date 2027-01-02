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
