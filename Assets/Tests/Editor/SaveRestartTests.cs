using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The game is really closed and really started again: Play mode ends and begins anew, scripts and all, and what the next start shows is looked at.
    /// Everything stored is wiped first, so these run only in a copy of the project with a company name of its own, never beside a player's save.
    /// </summary>
    public sealed class SaveRestartTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Main = "Assets/Scenes/Main.unity", Merchant = "HR000", Ring = "RG-MC01", Bench = "MER_01";

        private static SaveSystem Save => Object.FindFirstObjectByType<SaveSystem>();

        private static void Blank()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene(Main);
        }

        /// <summary>A test that failed in the middle of the game leaves the game, or the next one begins inside it.</summary>
        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && Save && LedgerSystem.Instance && HouseDecorationSystem.Instance && HeroInventorySystem.Instance &&
            HeroProgressionSystem.Instance && MerchantProgressionSystem.Instance && NPCRelationshipSystem.Instance && SkillProgressionSystem.Instance;

        private static void Title(string button)
        {
            var title = Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include);
            Assert.IsNotNull(title, "no title screen");
            typeof(OnboardingTitleScreenModal).GetMethod(button, Any).Invoke(title, null);
        }

        /// <summary>The real button of the Esc menu. In the editor the game stays open after it.</summary>
        private static void SaveAndQuit()
        {
            var menu = Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include);
            Assert.IsNotNull(menu, "no Esc menu");
            typeof(PauseMenuSetup).GetMethod("HandleSaveQuitPressed", Any).Invoke(menu, null);
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _), "nothing was saved");
        }

        private static int Exp => HeroProgressionSystem.Instance.GetTotalExp(Merchant);

        private static int Worn => new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight }.Count(slot => HeroFiveSlotEquipmentStore.GetEquipped(Merchant, slot) == Ring);

        private static int Rings => HeroInventorySystem.Instance.CountItem(Merchant, Ring);

        private static int Benches => HouseDecorationSystem.Instance.GetVirtualCount(Bench) + HouseDecorationSystem.Instance.GetPlacedItems().Count(one => one.itemId == Bench);

        private static void Told(string when) => Debug.Log($"RESTART {when}: gold {LedgerSystem.Instance.Gold}, benches {Benches}, rings in the bag {Rings}, worn {Worn}, hero experience {Exp}, merchant experience {MerchantProgressionSystem.Instance.GetTotalExp()}");

        [UnityTest, Timeout(600000)]
        public IEnumerator SaveAndQuit_KeepsWhatTheHeroLearned()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            HeroProgressionSystem.Instance.AddExp(Merchant, 500);
            Assert.AreEqual(500, Exp);
            SaveAndQuit();
            Told("saved");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(500, Exp, "what the hero learned in the dungeon is gone after Save & Quit");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator WindowClosedWithoutSaving_EverythingGoesBackToTheSameSave()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            SaveAndQuit();
            Told("saved");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            MerchantProgressionSystem.Instance.AddExp(40);
            Told("played on");
            Assert.AreEqual((4520, 1, 0, 1), (LedgerSystem.Instance.Gold, Benches, Rings, Worn));
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(5000, LedgerSystem.Instance.Gold);
            Assert.AreEqual(1, Rings);
            Assert.AreEqual(0, Worn, "the ring is in the bag and on the hand");
            Assert.AreEqual(0, Benches, "the gold came back and the furniture stayed");
            Assert.AreEqual(0, MerchantProgressionSystem.Instance.GetTotalExp(), "the sale is undone, what was learned from it is not");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator RingTakenOffAfterTheSave_IsNotLost()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            SaveAndQuit();
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryUnequip(Array.Find(new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight },
                slot => HeroFiveSlotEquipmentStore.GetEquipped(Merchant, slot) == Ring), out said), said);
            Told("played on");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(1, Rings + Worn, "the ring is gone");
            yield return new ExitPlayMode();
        }

        /// <summary>The town ending of The Forgotten Debt gives four neighbours a heart each without telling anyone, and saves. Nobody but the end of the game
        /// wrote such a heart down, and what is written after the save goes back to the save.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator HeartsGivenQuietlyBeforeTheSave_AreStillThere()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(NPCRelationshipSystem.Instance.RegisterDailyTalk("niko"));
            Assert.IsTrue(NPCRelationshipSystem.Instance.TryGetRelationshipState("niko", out var niko));
            niko.redHearts = 9;
            Assert.IsTrue(new MikChangShop(null).TryPurchaseBlueprint("UT001", out string said), said);
            SaveAndQuit();
            yield return new ExitPlayMode();
            NothingCameAfterTheSave();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Debug.Log($"RESTART opened again: niko has {NPCRelationshipSystem.Instance.GetRedHearts("niko")} hearts");
            Assert.AreEqual(9, NPCRelationshipSystem.Instance.GetRedHearts("niko"), "the hearts of the ending are gone after Save & Quit");
            yield return new ExitPlayMode();
        }

        [Serializable]
        private sealed class Kept
        {
            public string[] keys, values;
            public bool[] present;
        }

        /// <summary>Several systems write their record once more while the game closes. After Save and Quit that has to be what the save holds already: the next start takes back whatever is newer.</summary>
        private static void NothingCameAfterTheSave()
        {
            var kept = JsonUtility.FromJson<Kept>(PlayerPrefs.GetString("FantasyMerchant.SaveFile.Profile.v1"));
            Assert.Greater(kept.keys.Length, 30);
            CollectionAssert.IsEmpty(kept.keys.Where((key, i) => kept.present[i] && PlayerPrefs.GetString(key, string.Empty) != kept.values[i]), "written while the game closed, and unknown to the save");
        }

        private static readonly Vector3 Plot = new(3f, -2f, 0f);

        private static (bool owned, bool built, int tier) Station => (UtilityBlueprintRegistry.IsUnlocked("UT001"), UtilityBlueprintRegistry.IsBuilt("UT001"), UtilitiesManager.Instance.Electricity.Tier);

        private static Vector3[] Stations => Object.FindObjectsByType<UtilityPlacedBuildingMarkerTag>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(one => one.BuildingCode == "UT001").Select(one => one.transform.position).ToArray();

        private static string City => FantasyMerchant.Map.CityNavContext.CityIndoorSceneName;

        /// <summary>The way every door goes, for it takes the tilled ground along. 45 frames after a game was opened the hero is put back to the place of its save;
        /// a player is still choosing the hero then, and the test waits before it leaves.</summary>
        private static IEnumerator Go(string scene)
        {
            for (int i = 0; i < 90; i++) yield return null;
            FantasyMerchant.Map.ZoneSceneTeleport.LoadSceneWithSpawn(scene, Vector3.zero);
            yield return Awake(scene);
        }

        private static IEnumerator Awake(string scene)
        {
            for (int i = 0; i < 1200 && (SceneManager.GetActiveScene().name != scene || FantasyMerchant.Map.SceneCurtain.Covers); i++) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, "the hero is somewhere else");
            for (int i = 0; i < 60; i++) yield return null;
        }

        private static void StationTold(string when) => Debug.Log($"RESTART {when}: power station (owned, built, level) {Station}, gold {LedgerSystem.Instance.Gold}, record {PlayerPrefs.GetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey, "none")}");

        /// <summary>What the city owns is read from its record when the city is entered. A day spent at home before that must not write an empty record over it.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator PowerStation_StandsAfterADayAtHome()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            yield return Go(City);
            Assert.IsTrue(new MikChangShop(null).TryPurchaseBlueprint("UT001", out string said), said);
            Assert.IsTrue(UtilityBlueprintPlacementGateBridge.TryPlaceUtilityBuilding("UT001", Plot));
            Assert.AreEqual(1, Stations.Length);
            yield return Go("Main");
            SaveAndQuit();
            StationTold("saved at home");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            StationTold("opened again at home");
            SaveAndQuit();
            StationTold("saved again without a visit to the city");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            yield return Go(City);
            StationTold("in the city");
            Assert.AreEqual((true, true, 1), Station, "the power station is gone after a day at home");
            CollectionAssert.AreEqual(new[] { Plot }, Stations, "it does not stand where it was built");
            yield return new ExitPlayMode();
        }

        private static (bool power, bool waste, int levels, GamePhase phase, bool upkeep) Works => (UtilityBlueprintRegistry.IsBuilt("UT001"), UtilityBlueprintRegistry.IsBuilt("UT002"),
            UtilitiesManager.Instance.Electricity.Tier + UtilitiesManager.Instance.Sanitation.Tier, GamePhaseManager.Current, MaintenanceSystem.EnsureInstance().GetTotalUtilityDailyCost() > 0);

        /// <summary>The works of the last game are read before anyone has chosen a game. A new one begins without them and without their upkeep; if it is closed unsaved, the old one still has them.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator NewGame_BeginsWithoutTheOldWorks_AndTheOldGameKeepsThem()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            foreach (string code in new[] { "UT001", "UT002" })
            {
                Assert.IsTrue(new MikChangShop(null).TryPurchaseBlueprint(code, out string said), said);
                Assert.IsTrue(UtilitiesManager.Instance.TryBuildUtilityStructure(code, null));
                UtilityPlacedBuildingPlacementPersistBridge.NotifyPlaced(code);
            }
            SaveAndQuit();
            Debug.Log($"RESTART saved: works {Works}");
            Assert.AreEqual((true, true, 2, GamePhase.Phase2, true), Works);
            yield return new ExitPlayMode();
            NothingCameAfterTheSave();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Debug.Log($"RESTART title of the next start: works {Works}");
            Title("OnNewGameClicked");
            Debug.Log($"RESTART new game: works {Works}, gold {LedgerSystem.Instance.Gold}");
            Assert.AreEqual((false, false, 0, GamePhase.Phase1, false, 5000), (Works.power, Works.waste, Works.levels, Works.phase, Works.upkeep, LedgerSystem.Instance.Gold), "the new game inherits the old works");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Debug.Log($"RESTART old game after an unsaved new one: works {Works}, gold {LedgerSystem.Instance.Gold}");
            Assert.AreEqual((true, true, 2, GamePhase.Phase2, true), Works, "a new game that was never saved took the old works along");
            yield return new ExitPlayMode();
        }

        /// <summary>Every part of the stored save but the hour it was made and the spot where the hero stood, one line each.</summary>
        private static string Belongings()
        {
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out GameSaveFile file));
            string[] moving = { "savedAtUnixSeconds", "playerSceneName", "playerWorldX", "playerWorldY", "playerInsideProceduralHouse", "playerMainReturnX", "playerMainReturnY", "raidTimeRemaining" };
            return string.Join("\n", typeof(GameSaveFile).GetFields(BindingFlags.Instance | BindingFlags.Public).Where(part => !moving.Contains(part.Name)).Select(part =>
            {
                var only = new GameSaveFile();
                part.SetValue(only, part.GetValue(file));
                return part.Name + " " + JsonUtility.ToJson(only);
            }));
        }

        private static void HoldsTheWholeFarm(string when)
        {
            string[] was = SessionState.GetString("farm", string.Empty).Split('\n'), now = Belongings().Split('\n');
            string[] other = was.Except(now).Concat(now.Except(was)).ToArray();
            Debug.Log($"RESTART {when}, in {SceneManager.GetActiveScene().name}: {now.Length} parts of the save, {other.Length} of them not as before");
            foreach (string part in other) Debug.Log("RESTART not as before: " + part);
            CollectionAssert.IsEmpty(other.Select(part => part.Split(' ')[0]).Distinct(), when + ": the save holds something else");
        }

        /// <summary>Two evenings in a row the game is closed in the city. The farm belongs to another scene, and nobody has been there in between.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator SavedInTheCityTwice_TheFarmAtHomeIsStillWhole()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            int day = FantasyMerchant.Environment.DailyCycleSystem.Instance.TotalDaysElapsed;
            Vector2 cell = WorldFarmTileRules.CentreOf(WorldFarmTileRules.CellOf(new Vector2(12f, -6f)));
            string pen = AnimalFarmSystem.LivestockPenBuildingId;
            GameSaveFile file = Save.CaptureCurrentState();
            file.placedBuildings = new[]
            {
                new PlacedBuildingSnapshot { instanceGuid = "far-pen", buildingId = pen, worldX = 16f, worldY = -9f, placementSceneName = "Main" },
                new PlacedBuildingSnapshot { instanceGuid = "far-field", buildingId = FarmPlotWorldInteract.FarmPlotBuildingId, worldX = -9f, worldY = -9f, placementSceneName = "Main" },
                new PlacedBuildingSnapshot { instanceGuid = "near-home", buildingId = "RS001", worldX = 4f, worldY = 4f, placementSceneName = "CityIndoor", cumulativeInvestGold = 900 }
            };
            file.animalFarmPens = new[] { new AnimalFarmPenSnapshot { instanceGuid = "far-pen", buildingId = pen, slots = new[]
                { new AnimalFarmSlotSnapshot { animalDefId = "AN002", phase = (int)AnimalFarmSlotPhase.Producing, productionDaysAccumulated = 1, lastFedDayIndex = day, affection = 40 } } } };
            file.farmPlots = new[] { new FarmPlotSnapshot { instanceGuid = "far-field", state = "Growing", cropId = "Tomato", daysGrown = 1, totalGrowDays = 4, worldX = -9f, worldY = -9f, growthProgress = 1f, lastGrowthDayIndex = day } };
            file.worldFarmTiles = new[] { new WorldFarmTileSnapshot { worldX = cell.x, worldY = cell.y, state = "Growing", plantedSeedItemId = "TomatoSeed", plantedCropId = "Tomato", harvestItemId = "Tomato",
                harvestYieldCount = 3, requiredGrowthDays = 4, elapsedGrowthDays = 1, plotGrowthProgress = 1f, lastGrowthDayIndex = day } };
            file.farmDecorations = new[] { new FarmDecorationPlacedEntry { instanceGuid = "far-lamp", itemId = "FarmDecoLt01", cellX = 3, cellY = -2, rotation = 90 } };
            file.farmDecorationTabInventory = new[] { new InventoryItemSnapshot { itemId = "FarmDecoWp01", quantity = 2 } };
            file.inventoryItems = new[] { new InventoryItemSnapshot { itemId = "Wood", quantity = 12 } };
            Save.ApplySaveFile(file);
            yield return Go(City);
            SaveAndQuit();
            SessionState.SetString("farm", Belongings());
            foreach (string one in new[] { "far-pen", "far-field", "near-home", "AN002", "TomatoSeed", "far-lamp", "FarmDecoWp01", "Wood" }) StringAssert.Contains(one, Belongings(), "nothing to compare");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            yield return Awake(City);
            SaveAndQuit();
            HoldsTheWholeFarm("second evening in the city");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            yield return Awake(City);
            yield return Go("Main");
            SaveAndQuit();
            HoldsTheWholeFarm("home at last");
            yield return new ExitPlayMode();
        }

        private static string Room => string.Join(" | ", HouseDecorationSystem.Instance.GetPlacedItems().OrderBy(one => one.instanceGuid)
            .Select(one => $"{one.itemId} {one.posX:0.00} {one.posY:0.00} {one.rotation}")) + " + " + HouseDecorationSystem.Instance.GetVirtualCount(Bench) + " stored";

        /// <summary>Put down at the first free spot from this side of the room, as a click would.</summary>
        private static void PutDown(bool fromTheRight)
        {
            var house = HouseDecorationSystem.Instance;
            Rect floor = HouseLayoutResolver.GetPlacementBoundsWorld(HouseTierSystem.Instance.CurrentTier);
            for (float y = floor.yMin; y < floor.yMax; y += .5f)
                for (float x = 0f; x < floor.width; x += .5f)
                    if (house.TryPlaceAt(new Vector2(fromTheRight ? floor.xMax - x : floor.xMin + x, y))) return;
            Assert.Fail("no free spot in the room");
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator Furniture_PutDownMovedTurnedAndTakenBack_StandsWhereItWasLeft()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            for (int i = 0; i < 4; i++) Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(FantasyMerchant.Map.HomeYardLayoutRules.Spots["House"].Use), "the door is shut");
            yield return null;
            var house = HouseDecorationSystem.Instance;
            house.EnterDecorationMode();
            for (int i = 0; i < 3; i++) { house.PickUpFromInventory(Bench); PutDown(false); }
            Assert.IsTrue(house.TryBeginMove(house.GetPlacedItems()[0].instanceGuid));
            house.RotatePending(90);
            PutDown(true);
            Assert.IsTrue(house.TryRemovePlaced(house.GetPlacedItems()[1].instanceGuid));
            house.ExitDecorationMode();
            Assert.AreEqual((2, 2), (house.GetPlacedItems().Count, house.GetVirtualCount(Bench)));
            SaveAndQuit();
            SessionState.SetString("room", Room);
            Told("saved, the room is " + Room);
            // Changed once more after the save, and the window is closed.
            house.EnterDecorationMode();
            house.PickUpFromInventory(Bench);
            PutDown(true);
            house.ExitDecorationMode();
            Assert.AreNotEqual(SessionState.GetString("room", null), Room);
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            AsItWasLeft();
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            AsItWasLeft();
            yield return new ExitPlayMode();
        }

        private static void AsItWasLeft()
        {
            Title("OnPlayOldClicked");
            Told("opened again, the room is " + Room);
            Assert.AreEqual(SessionState.GetString("room", null), Room);
            Assert.AreEqual(4, Benches);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator CarriedToAnotherMachine_TheWholeGameGoesAlong()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            HeroProgressionSystem.Instance.AddExp(Merchant, 500);
            Assert.IsTrue(WardrobeSystem.Instance.TryDeposit(Ring));
            SaveAndQuit();
            Told("saved");
            yield return new ExitPlayMode();
            Carry();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened on the other machine");
            Assert.AreEqual((4520, 1, 1, 500), (LedgerSystem.Instance.Gold, Benches, Worn, Exp));
            // A machine that never saw this game empties wardrobes of very old saves at its first start. What the save itself holds has to come after that.
            Assert.AreEqual(1, WardrobeSystem.Instance.GetSlotsReadOnly().Where(slot => slot.itemId == Ring).Sum(slot => slot.quantity), "the wardrobe is empty on the other machine");
            Debug.Log("RESTART the wardrobe came along");
            yield return new ExitPlayMode();
        }

        // What the cloud would have to take along: the save, its second copy and everything that is kept beside it. Nothing else is there afterwards.
        private static void Carry()
        {
            var keys = (System.Collections.Generic.List<string>)typeof(OnboardingEntrySaveSlotBridge).GetMethod("ProfileKeys", Any).Invoke(null, null);
            const string save = "FantasyMerchant.SaveFile";
            keys.AddRange(new[] { save, save + ".OldSlot", save + ".ActiveSlot", save + ".Profile.v1" });
            var taken = keys.Where(PlayerPrefs.HasKey).ToDictionary(key => key, key => PlayerPrefs.GetString(key));
            PlayerPrefs.DeleteAll();
            foreach (var one in taken) PlayerPrefs.SetString(one.Key, one.Value);
            PlayerPrefs.Save();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator DamagedHouse_ComesBackFromTheSave()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            SaveAndQuit();
            yield return new ExitPlayMode();
            string whole = PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey);
            PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, whole.Substring(0, whole.Length / 2));
            PlayerPrefs.Save();
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(1, Benches, "the furniture is gone with the damaged record");
            yield return new ExitPlayMode();
        }
    }
}
