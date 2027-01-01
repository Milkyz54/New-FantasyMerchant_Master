using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Plan 11.5: what is written the moment it changes (furniture, rings, experience) and what is written with the main save (gold, the bag) must come
    /// back from the same moment. One rule for each way in which that can go wrong.
    /// </summary>
    public sealed class SaveRecordsTests
    {
        private const BindingFlags Hidden = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private const string MainSave = "FantasyMerchant.SaveFile", Old = MainSave + ".OldSlot", Kept = MainSave + ".Profile.v1", Broken = ".Unreadable";
        private static readonly Type Slots = typeof(OnboardingEntrySaveSlotBridge);

        private readonly List<GameObject> made = new();
        private Dictionary<string, string> before;

        private static List<string> Records => (List<string>)Slots.GetMethod("ProfileKeys", Hidden).Invoke(null, null);

        private static IEnumerable<string> Everything => Records.Concat(Records.Select(key => key + Broken))
            .Concat(new[] { MainSave, Old, Kept, MainSave + ".ActiveSlot", MainSave + Broken, "FantasyMerchant.PendingNewProfile.v1" });

        [SetUp]
        public void Remember()
        {
            before = Everything.Distinct().ToDictionary(key => key, key => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null);
            foreach (string key in before.Keys) PlayerPrefs.DeleteKey(key);
        }

        [TearDown]
        public void PutBack()
        {
            foreach (GameObject one in made) Object.DestroyImmediate(one);
            made.Clear();
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            SkillProgressionSystem.ClearInstanceForTests();
            foreach (var one in before)
                if (one.Value == null) PlayerPrefs.DeleteKey(one.Key);
                else PlayerPrefs.SetString(one.Key, one.Value);
            PlayerPrefs.Save();
        }

        private T Make<T>() where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            made.Add(go);
            T one = go.AddComponent<T>();
            typeof(T).GetMethod("Awake", Hidden)?.Invoke(one, null);
            return one;
        }

        private static void Starts()
        {
            Slots.GetMethod("PutProfileBackBesideItsSave", Hidden).Invoke(null, null);
            Slots.GetMethod("RecoverInterruptedNewGame", Hidden).Invoke(null, null);
            Slots.GetMethod("RestoreActiveSlotIntoMainBeforeBootstrap", Hidden).Invoke(null, null);
        }

        private static string House => PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey);

        private static void Furnish(string what) => PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, what);

        private SaveSystem Saved(string furniture)
        {
            SaveSystem save = Make<SaveSystem>();
            Furnish(furniture);
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            return save;
        }

        [Test]
        public void ClosedWithoutSaving_TheRecordsGoBackToTheSave()
        {
            Saved("one bed");
            Furnish("two beds");
            PlayerPrefs.SetString("fm.hero5slot.HR000", "|||RG-MC01|");
            Starts();
            Assert.AreEqual("one bed", House);
            Assert.IsFalse(PlayerPrefs.HasKey("fm.hero5slot.HR000"), "what was not there at the save stays");
        }

        [Test]
        public void ASaveFromBeforeThis_IsLeftAsItIs()
        {
            Saved("one bed");
            PlayerPrefs.DeleteKey(Kept);
            Furnish("two beds");
            Starts();
            Assert.AreEqual("two beds", House);
        }

        [Test]
        public void TheCopyOfAnotherSave_IsPassedOver()
        {
            SaveSystem save = Saved("one bed");
            string kept = PlayerPrefs.GetString(Kept);
            Furnish("two beds");
            PlayerPrefs.SetString(MainSave, PlayerPrefs.GetString(MainSave) + " ");        // as good as another save
            PlayerPrefs.SetString(Old, PlayerPrefs.GetString(MainSave));
            Starts();
            Assert.AreEqual("two beds", House);
            Assert.AreEqual(kept, PlayerPrefs.GetString(Kept));
            Assert.IsNotNull(save);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ADamagedCopy_IsPassedOver(int how)
        {
            Saved("one bed");
            string kept = PlayerPrefs.GetString(Kept);
            PlayerPrefs.SetString(Kept, how == 0 ? kept.Substring(0, kept.Length / 2) : kept.Replace("one bed", "no beds"));
            Furnish("two beds");
            Assert.DoesNotThrow(Starts);
            Assert.AreEqual("two beds", House);
        }

        [Test]
        public void MainSaveDamaged_TheOldSlotAndItsRecordsComeTogether()
        {
            Saved("one bed");
            string whole = PlayerPrefs.GetString(MainSave);
            Furnish("two beds");
            PlayerPrefs.SetString(MainSave, whole.Substring(0, 40));
            Starts();
            Assert.AreEqual(whole, PlayerPrefs.GetString(MainSave));
            Assert.AreEqual("one bed", House);
        }

        [Test]
        public void ASaveThatFails_LeavesTheLastOneWhole()
        {
            SaveSystem save = Saved("one bed");
            string main = PlayerPrefs.GetString(MainSave), kept = PlayerPrefs.GetString(Kept);
            Furnish("two beds");
            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
            Assert.IsFalse(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            ErrorModalController.Hide();
            Assert.AreEqual((main, kept), (PlayerPrefs.GetString(MainSave), PlayerPrefs.GetString(Kept)));
            Starts();
            Assert.AreEqual("one bed", House);
        }

        [Test]
        public void ANewGameLeftBeforeItsFirstSave_GivesTheOldOneBackWhole()
        {
            SaveSystem save = Saved("one bed");
            string main = PlayerPrefs.GetString(MainSave);
            PlayerPrefs.SetString("fm.activeSeed", "TomatoSeed");
            OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
            Assert.AreEqual(string.Empty, House);
            Furnish("the new hero's stool");
            Starts();
            Assert.AreEqual(main, PlayerPrefs.GetString(MainSave));
            Assert.AreEqual("one bed", House);
        }

        [Test]
        public void ANewGameSaved_KnowsNothingOfTheOldOne()
        {
            SaveSystem save = Saved("one bed");
            ActiveSeedStore.SetEquipped("TomatoSeed");
            ActiveFarmToolStore.SetEquipped("Axe");
            OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
            Assert.IsTrue(string.IsNullOrEmpty(ActiveSeedStore.EquippedSeedId), "the first lesson thinks that a seed was chosen");
            Assert.IsTrue(string.IsNullOrEmpty(ActiveFarmToolStore.EquippedToolId));
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            Starts();
            Assert.AreEqual(string.Empty, House);
        }

        [Test]
        public void EverySave_WritesWhatHeroesLearned()
        {
            Make<HeroUnlockStateSystem>().ApplyDefaultNewGameState();
            Make<HeroProgressionSystem>().AddExp("HR000", 321);
            var skills = Make<SkillProgressionSystem>();
            skills.ApplyFishingRows(new[] { new SkillProgressionSystem.SkillExpSaveRow { heroId = "HR000", totalExp = 55 } });
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(Make<SaveSystem>()));
            StringAssert.Contains("321", PlayerPrefs.GetString(HeroProgressionSaveBridge.PlayerPrefsKey));
            StringAssert.Contains("55", PlayerPrefs.GetString(SkillProgressionSaveBridge.PlayerPrefsKey));
        }

        [Test]
        public void TheSaveAfterTheLich_TakesTheHourAndTheSecondCopyAlong()
        {
            SaveSystem save = Make<SaveSystem>();
            var days = new GameObject("Days");
            made.Add(days);
            typeof(DailyCycleSystem).GetProperty("Instance").SetValue(null, days.AddComponent<DailyCycleSystem>());
            days.AddComponent<GameClock>().SetTime(15, 20, 1, 1, 1);
            Assert.IsTrue(DebtSaveBridge.Current(save).RecordPage(1));
            typeof(FourthPage).GetMethod("Fallen", Hidden).Invoke(null, new object[] { 7, "LICH" });
            string main = PlayerPrefs.GetString(MainSave);
            Assert.IsNotEmpty(main, "nothing was saved");
            Assert.AreEqual(main, PlayerPrefs.GetString(Old));
            StringAssert.Contains("\"hour\":15", PlayerPrefs.GetString(GameClockSaveBridge.PlayerPrefsKey));
            typeof(DailyCycleSystem).GetProperty("Instance").SetValue(null, null);
        }

        [Test]
        public void ADamagedHouse_IsPutAside_AndNeverWrittenOverUnread()
        {
            const string torn = "{\"schemaVersion\":1,\"virtualInventory\":[{\"id\":\"BED_01\",\"cou";
            var house = Make<HouseDecorationSystem>();
            var bridge = Make<HouseDecorationSaveBridge>();
            Furnish(torn);
            typeof(HouseDecorationSaveBridge).GetMethod("OnApplicationQuit", Hidden).Invoke(bridge, null);
            Assert.AreEqual(torn, House, "the game was closed before the house was read, and an empty one was written over it");
            Assert.DoesNotThrow(() => typeof(HouseDecorationSaveBridge).GetMethod("TryLoad", Hidden).Invoke(bridge, new object[] { house }));
            Assert.AreEqual(torn, PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey + Broken));
        }

        [Test]
        public void ADamagedHouseLevelClockOrSkill_DoesNotStopTheGame()
        {
            foreach (string key in new[] { HouseTierSaveBridge.PlayerPrefsKey, GameClockSaveBridge.PlayerPrefsKey, SkillProgressionSaveBridge.PlayerPrefsKey })
                PlayerPrefs.SetString(key, "{\"torn");
            var tier = Make<HouseTierSystem>();
            Assert.DoesNotThrow(() => typeof(HouseTierSaveBridge).GetMethod("TryLoad", Hidden).Invoke(Make<HouseTierSaveBridge>(), new object[] { tier }));
            Assert.IsFalse(GameClockSaveBridge.TryLoad(out _, out _, out _, out _, out _));
            Assert.IsFalse(SkillProgressionSaveBridge.TryApplySaved(Make<SkillProgressionSystem>()));
            foreach (string key in new[] { HouseTierSaveBridge.PlayerPrefsKey, GameClockSaveBridge.PlayerPrefsKey, SkillProgressionSaveBridge.PlayerPrefsKey })
                Assert.AreEqual("{\"torn", PlayerPrefs.GetString(key + Broken), key);
        }

        /// <summary>Every story gift for the bag goes through this: with a full bag nothing is given, and what was already handed over comes back.</summary>
        [Test]
        public void AFullBag_GivesNothing_AndTakesNothing()
        {
            var bag = Make<HeroInventorySystem>();
            string[] things = CropCatalog.All.SelectMany(crop => new[] { crop.HarvestItemId, crop.SeedItemId }).Distinct().Where(id => id != "Tomato" && id != "Moonseed").Take(HeroInventoryRules.SlotsPerHero - 1).Prepend("Tomato").ToArray();
            foreach (string id in things) Assert.IsTrue(bag.TryAddItem("HR000", id, 2), id);
            Type stock = typeof(SaveSystem).Assembly.GetType("FantasyMerchant.Story.WagonStock");
            object trade = Activator.CreateInstance(stock);
            Assert.IsTrue((bool)stock.GetMethod("Remove", Hidden).Invoke(trade, new object[] { "Tomato", 1 }));
            Assert.AreEqual(1, bag.CountItem("HR000", "Tomato"));
            Assert.IsFalse((bool)stock.GetMethod("Give", Hidden).Invoke(trade, new object[] { "Moonseed" }), "there is a free place after all");
            ((IDisposable)trade).Dispose();
            Assert.AreEqual((2, 0), (bag.CountItem("HR000", "Tomato"), bag.CountItem("HR000", "Moonseed")));
            HeroInventorySystem.ClearInstanceForTests();
        }

        [Test]
        public void FurnitureOfAnotherVersion_IsKept()
        {
            var house = Make<HouseDecorationSystem>();
            house.ReplaceVirtualInventoryFromSave(new Dictionary<string, int> { ["BED_01"] = 1, ["FROM_LATER_99"] = 2 });
            Assert.AreEqual((1, 2), (house.GetVirtualCount("BED_01"), house.GetVirtualCount("FROM_LATER_99")));
            house.ReplaceVirtualInventoryFromSave(null);
            Assert.AreEqual(0, house.CopyVirtualInventory().Count, "a new game still has it");
        }
    }
}
