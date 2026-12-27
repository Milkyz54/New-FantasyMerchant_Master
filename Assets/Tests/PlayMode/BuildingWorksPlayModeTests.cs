#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Whoever clicks a Tavern can eat there, and the wood of a Sawmill is told in the morning, not behind the curtain of the night (owner, 2026-12-27).</summary>
    public sealed class BuildingWorksPlayModeTests
    {
        private readonly List<string> toasts = new();
        private PlacedBuildingSnapshot[] before;
        private int gold;

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        [UnitySetUp]
        public IEnumerator Go()
        {
            LogAssert.ignoreFailingMessages = true;
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            yield return Frames(30);
            before = BuildingSystem.Instance.CapturePlacementsForSave();
            gold = LedgerSystem.Instance.Gold;
            FoodBuffRuntimeBridge.ClearForTests();
            BuildingProduction.Forget();
            ToastQueueManager.OnShowRequested += Hear;
            toasts.Clear();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            ToastQueueManager.OnShowRequested -= Hear;
            if (CommercialPadPlacedBuildingPanel.IsPanelOpen) CommercialPadPlacedBuildingPanel.EnsureInstance().Close();
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            foreach (GameObject news in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.name == "__WorkshopNews").Select(t => t.gameObject).ToArray()) Object.Destroy(news);
            FoodBuffRuntimeBridge.ClearForTests();
            BuildingProduction.Forget();
            BuildingSystem.Instance.RestorePlacementsFromSave(before);
            int more = LedgerSystem.Instance.Gold - gold;
            if (more > 0) LedgerSystem.Instance.TryRecordExpense("test", more);
            else if (more < 0) LedgerSystem.Instance.RecordIncome("test", -more);
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWorkshops"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private void Hear(ToastQueueEntry entry) => toasts.Add(entry.Message);

        private static BuildingSystem.PlacedBuilding Stands(string id)
        {
            BuildingSystem.Instance.RestorePlacementsFromSave(new[] { new PlacedBuildingSnapshot { instanceGuid = "works-" + id, buildingId = id, worldX = 200f, worldY = 200f, cumulativeInvestGold = 100, placementSceneName = "Main" } });
            return BuildingSystem.Instance.GetPlacedBuildings().Single();
        }

        private static Button Service => GameObject.Find("CommercialPadPanelRoot").transform.Find("ServiceButton").GetComponent<Button>();

        // These words are drawn by TextMesh, which the tests do not know by name.
        private static string Says(Button button)
        {
            Graphic words = button.GetComponentsInChildren<Graphic>().First(g => g.GetType().GetProperty("text") != null);
            return (string)words.GetType().GetProperty("text").GetValue(words);
        }

        [UnityTest]
        public IEnumerator BrokenMainRestoresLastCommittedGold()
        {
            const string key = "FantasyMerchant.SaveFile";
            string[] keys = { key, key + ".OldSlot", key + ".ActiveSlot", key + ".Unreadable", "FantasyMerchant.PendingNewProfile.v1" };
            var prior = keys.Select(k => PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k) : null).ToArray();
            try
            {
                var save = Object.FindFirstObjectByType<SaveSystem>();
                LedgerSystem.Instance.RecordIncome("test", 71);
                int expected = LedgerSystem.Instance.Gold;
                Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
                OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
                LedgerSystem.Instance.RecordIncome("test", 12);
                PlayerPrefs.SetString(key, "{");
                typeof(OnboardingEntrySaveSlotBridge).GetMethod("RestoreActiveSlotIntoMainBeforeBootstrap",
                    BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
                Assert.IsTrue(SaveSystemErrorNotifyBridge.TryLoadGame(save));
                Assert.AreEqual(expected, LedgerSystem.Instance.Gold);
                yield return null;
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                    if (prior[i] == null) PlayerPrefs.DeleteKey(keys[i]);
                    else PlayerPrefs.SetString(keys[i], prior[i]);
                PlayerPrefs.Save();
            }
        }

        [UnityTest]
        public IEnumerator FailedCraftKeepsBothStores()
        {
            var hero = HeroInventorySystem.Instance;
            string who = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var stock = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            var clothes = WardrobeSystem.Instance;
            var oldBag = hero.CaptureBagSnapshot(who);
            var oldStock = stock.CaptureInventoryForSave();
            var oldClothes = clothes.CaptureSnapshot();
            try
            {
                var bag = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
                for (int i = 0; i < bag.Length; i++) bag[i] = new HeroItemSlot { itemId = "Apple", quantity = 1 };
                bag[0] = new HeroItemSlot { itemId = "SteelBar", quantity = 3 };
                hero.ApplyBagSnapshot(who, bag);
                var full = new HeroItemSlot[WardrobeRules.SlotCount];
                for (int i = 0; i < full.Length; i++) full[i] = new HeroItemSlot { itemId = "AR-MC01", quantity = 1 };
                clothes.ApplySnapshot(full);
                stock.AddItem("WoodLog", 1);
                int logs = stock.GetCount("WoodLog");
                Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.CanCraftRecipe("W01_SteelSword"));
                Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out _));
                Assert.AreEqual(logs, stock.GetCount("WoodLog"));
                Assert.AreEqual(3, hero.CountItem(who, "SteelBar"));
                clothes.ApplySnapshot(new HeroItemSlot[WardrobeRules.SlotCount]);
                Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out _));
                Assert.AreEqual(logs - 1, stock.GetCount("WoodLog"));
                yield return null;
            }
            finally
            {
                hero.ApplyBagSnapshot(who, oldBag);
                stock.RestoreInventoryFromSave(oldStock);
                clothes.ApplySnapshot(oldClothes);
            }
        }

        [UnityTest]
        public IEnumerator StormReducesOnlyTodaysBuildingPayout()
        {
            Stands("RS003");
            var payer = Object.FindFirstObjectByType<PassiveIncomeSystem>();
            var sky = Environment.FungusWeatherDayTracker.PreviousDayEndWeather;
            try
            {
                int normal = payer.TickBuildingDbDailyIncome(BuildingSystem.Instance);
                Assert.Greater(normal, 159);
                Environment.FungusWeatherDayTracker.CaptureBeforeWeatherRoll(Environment.WeatherType.Storm);
                int paid = payer.TickBuildingDbDailyIncome(BuildingSystem.Instance, 3);
                Assert.AreEqual(normal - StormFlood.LostRevenue(normal, Environment.SkyKind.Storm), paid);
                Assert.IsNotEmpty(StormFlood.LineForDay(3));
                Assert.IsEmpty(StormFlood.LineForDay(4));
                yield return null;
            }
            finally { Environment.FungusWeatherDayTracker.CaptureBeforeWeatherRoll(sky); }
        }

        [UnityTest]
        public IEnumerator ATiredHero_EatsAndRests_AtTheButtonOfTheTavern()
        {
            PlayerStats hero = PlayerStats.Instance;
            hero.ApplyRuntimeVitals(hero.MaxHp, 20f, hero.MaxHp, hero.PlainMaxStamina);
            LedgerSystem.Instance.RecordIncome("test", 100);
            int purse = LedgerSystem.Instance.Gold;
            BuildingSystem.PlacedBuilding tavern = Stands("SV001");
            CommercialPadPlacedBuildingPanel window = CommercialPadPlacedBuildingPanel.EnsureInstance();
            window.Open(CommercialPadPlacedBuildingPick.Commercial("SV001", tavern.instanceGuid, null));
            yield return Frames(2);
            var title = GameObject.Find("CommercialPadPanelRoot").transform.Find("Title").GetComponent<Graphic>();
            StringAssert.Contains("Lv 1", (string)title.GetType().GetProperty("text").GetValue(title));
            Assert.IsTrue(Service.gameObject.activeInHierarchy && Service.interactable);
            Assert.AreEqual("Eat and rest (10G)", Says(Service));

            float had = hero.CurrentStamina;
            Service.onClick.Invoke();
            Assert.AreEqual(purse - 10, LedgerSystem.Instance.Gold);
            Assert.AreEqual(had + 30f, hero.CurrentStamina, .5f);
            Assert.AreEqual("+30 stamina", Says(Service), "it says at the same place what it did");
            Assert.IsFalse(Service.interactable, "a second click in the same moment would pay again");
            float until = Time.realtimeSinceStartup + 5f;
            while (!Service.interactable && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual("Eat and rest (10G)", Says(Service));

            // Somebody else fills the bar while the window is open: the button notices.
            hero.RestoreStamina(1000f);
            until = Time.realtimeSinceStartup + 5f;
            while (Service.interactable && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual("Eat and rest: stamina is full", Says(Service));

            window.Open(CommercialPadPlacedBuildingPick.Commercial("RS001", null, null));
            Assert.IsFalse(Service.gameObject.activeInHierarchy, "a house has nothing to sell to the hero");
        }

        [UnityTest]
        public IEnumerator TheGoodsOfTheNight_AreToldWhenTheDayBegins()
        {
            Stands("PR001");
            HeroInventorySystem bag = HeroInventorySystem.Instance;
            string who = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroItemSlot[] full = bag.CaptureBagSnapshot(who);
            try
            {
                bag.ClearAllBags();
                DailySummaryPanelVisibilityBridge.SetOpen(true);                                            // the page of the day lies over everything
                Assert.AreEqual(3, BuildingProduction.WorkADay(BuildingSystem.Instance, 1));
                Assert.AreEqual(3, InventoryGateway.CountIn(InventoryOwner.HeroBag, "WoodLog"));
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.That(toasts.Where(t => t.Contains("workshops")), Is.Empty, "nobody can read it there");
                DailySummaryPanelVisibilityBridge.SetOpen(false);
                float until = Time.realtimeSinceStartup + 12f;
                while (!toasts.Any(t => t.Contains("workshops")) && Time.realtimeSinceStartup < until) yield return null;
                Assert.That(toasts, Does.Contain("Your workshops are done. In your bag: Wood Log x3"));
                yield return Frames(3);
                Assert.IsNull(GameObject.Find("__WorkshopNews"), "it told its news and is gone");
            }
            finally
            {
                bag.ApplyBagSnapshot(who, full);
            }
        }

        /// <summary>The effects of food and of services used to stop running when the first door was opened: the one who counts them stayed behind.</summary>
        [UnityTest]
        public IEnumerator Coffee_GoesOnWorking_BehindTheNextDoor()
        {
            PlayerStats hero = PlayerStats.Instance;
            hero.ApplyRuntimeVitals(hero.MaxHp, 10f, hero.MaxHp, hero.PlainMaxStamina);
            FoodBuffRuntimeBridge.Give(FoodBuffStatKind.Refresh, 6000, 60f);                                   // a hundred a second, so that nobody waits
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/LakeZone.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return Frames(5);
            hero = PlayerStats.Instance;
            Assert.IsTrue(hero, "no hero behind the door");
            hero.ApplyRuntimeVitals(hero.MaxHp, 10f, hero.MaxHp, hero.PlainMaxStamina);
            float until = Time.realtimeSinceStartup + 3f;
            while (hero.CurrentStamina < 60f && Time.realtimeSinceStartup < until) yield return null;
            Assert.GreaterOrEqual(hero.CurrentStamina, 60f, "the coffee was left in the other room");
        }
    }
}
#endif
