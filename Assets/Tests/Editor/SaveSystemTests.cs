using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class SaveSystemTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAllRootsWithComponent<FarmPlotWorldInteract>();
            DestroyAllRootsWithComponent<LivestockPenWorldSlotsController>();
            DestroyAllRootsWithComponent<BuildingSystem>();
            DestroyAllRootsWithComponent<AnimalFarmSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
            ResetStaticSingletonProperty(typeof(AnimalFarmSystem), "Instance");
            WateringCanChargeRuntime.RefillToMax();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAllRootsWithComponent<FarmPlotWorldInteract>();
            DestroyAllRootsWithComponent<LivestockPenWorldSlotsController>();
            DestroyAllRootsWithComponent<BuildingSystem>();
            DestroyAllRootsWithComponent<AnimalFarmSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
            ResetStaticSingletonProperty(typeof(AnimalFarmSystem), "Instance");
            WateringCanChargeRuntime.RefillToMax();
        }

        [Test]
        public void CaptureCurrentState_IncludesPlayerHeroId_AndGold()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("test", 250);
            roster.Initialize();
            roster.SetActiveDungeonHero("HERO_A");
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            GameSaveFile file = save.CaptureCurrentState();
            Assert.AreEqual("HERO_A", file.playerHeroId);
            Assert.AreEqual(250, file.gold);
            Assert.Greater(file.savedAtUnixSeconds, 0);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void LoadGame_IgnoresTamperedPayloadSignature()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);
            save.SaveGame();

            string saved = PlayerPrefs.GetString("FantasyMerchant.SaveFile", string.Empty);
            Assert.IsNotEmpty(saved);
            string tampered = saved.Replace("\"signature\":\"", "\"signature\":\"tampered_");
            PlayerPrefs.SetString("FantasyMerchant.SaveFile", tampered);
            PlayerPrefs.Save();

            ledger.RecordIncome("test", 500);
            save.LoadGame();

            Assert.AreEqual(500, ledger.Gold);

            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void ApplySaveFile_WithInjectedSystems_RestoresGoldAndHero()
        {
            var saveGo = new GameObject("save");
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");

            var save = saveGo.AddComponent<SaveSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();

            ledger.Initialize();
            var heroA = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(heroA, "heroId", "HERO_A");
            SetFieldValue(heroA, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { heroA });
            roster.Initialize();
            save.Initialize(ledger, roster, playerStats);

            var file = new GameSaveFile
            {
                gold = 321,
                playerHeroId = "HERO_A"
            };

            save.ApplySaveFile(file);

            Assert.AreEqual(321, ledger.Gold);
            Assert.AreEqual("HERO_A", playerStats.PlayerHeroId);

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(saveGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
        }

        [Test]
        public void SaveSystem_SavesAndRestores_InventoryItems()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var invGo = new GameObject("inventory");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("test", 100);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            inventory.Initialize();
            inventory.AddItem("Cucumber", 5);
            save.Initialize(ledger, roster, playerStats);

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(1, captured.saveDataVersion);
            Assert.IsNotNull(captured.inventoryItems);
            Assert.GreaterOrEqual(captured.inventoryItems.Length, 1);
            bool foundCucumber = false;
            for (int i = 0; i < captured.inventoryItems.Length; i++)
            {
                InventoryItemSnapshot row = captured.inventoryItems[i];
                if (row != null && string.Equals(row.itemId, "Cucumber", System.StringComparison.Ordinal))
                {
                    Assert.AreEqual(5, row.quantity);
                    foundCucumber = true;
                    break;
                }
            }

            Assert.IsTrue(foundCucumber, "Capture should include Cucumber x5.");

            inventory.RestoreInventoryFromSave(new InventoryItemSnapshot[0]);
            Assert.AreEqual(0, inventory.GetCount("Cucumber"));

            save.ApplySaveFile(captured);
            Assert.AreEqual(5, inventory.GetCount("Cucumber"));

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void SaveSystem_SavesAndRestores_WateringCanCharge()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            WateringCanChargeRuntime.SetCharge(1);
            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(1, captured.saveDataVersion);
            Assert.AreEqual(1, captured.wateringCanCharge);

            WateringCanChargeRuntime.SetCharge(WateringCanChargeRuntime.MaxCharge);
            Assert.AreEqual(WateringCanChargeRuntime.MaxCharge, WateringCanChargeRuntime.CurrentCharge);

            save.ApplySaveFile(captured);
            Assert.AreEqual(1, WateringCanChargeRuntime.CurrentCharge);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void SaveSystem_SavesAndRestores_FarmPlots()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var invGo = new GameObject("inventory");
            var animalGo = new GameObject("animalFarm");
            var buildingGo = new GameObject("building");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var animalFarm = animalGo.AddComponent<AnimalFarmSystem>();
            var building = buildingGo.AddComponent<BuildingSystem>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("test", 500);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            inventory.Initialize();
            save.Initialize(ledger, roster, playerStats);

            inventory.AddItem(FarmPlotWorldInteract.FarmPlotBuildingId, 1);
            Assert.IsTrue(building.TryPlaceFromInventory(FarmPlotWorldInteract.FarmPlotBuildingId, Vector3.zero));

            string guid = building.GetPlacedBuildings()[0].instanceGuid;
            FarmPlotWorldInteract plot = Object.FindFirstObjectByType<FarmPlotWorldInteract>();
            Assert.IsNotNull(plot);

            CropCatalog.EnsureLoaded();
            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 2,
                worldX = 3f,
                worldY = 4f
            });

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(1, captured.saveDataVersion);
            Assert.IsNotNull(captured.farmPlots);
            Assert.AreEqual(1, captured.farmPlots.Length);
            Assert.AreEqual("Growing", captured.farmPlots[0].state);
            Assert.AreEqual("TomatoSeed", captured.farmPlots[0].cropId);

            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Empty.ToString(),
                cropId = string.Empty,
                daysGrown = 0,
                totalGrowDays = 1,
                worldX = 3f,
                worldY = 4f
            });

            GameSaveFile emptySnap = save.CaptureCurrentState();
            Assert.AreEqual("Empty", emptySnap.farmPlots[0].state);

            save.ApplySaveFile(captured);
            GameSaveFile after = save.CaptureCurrentState();
            Assert.IsNotNull(after.farmPlots);
            Assert.AreEqual(1, after.farmPlots.Length);
            Assert.AreEqual("Growing", after.farmPlots[0].state);
            Assert.AreEqual("TomatoSeed", after.farmPlots[0].cropId);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(animalGo);
            Object.DestroyImmediate(buildingGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void SaveSystem_SavesAndRestores_AnimalFarmPens()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var invGo = new GameObject("inventory");
            var animalGo = new GameObject("animalFarm");
            var buildingGo = new GameObject("building");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var animalFarm = animalGo.AddComponent<AnimalFarmSystem>();
            var building = buildingGo.AddComponent<BuildingSystem>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("test", 500);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            inventory.Initialize();
            save.Initialize(ledger, roster, playerStats);

            inventory.AddItem(AnimalFarmSystem.LivestockPenBuildingId, 1);
            Assert.IsTrue(building.TryPlaceFromInventory(AnimalFarmSystem.LivestockPenBuildingId, new Vector3(1f, 2f, 0f)));

            string penGuid = building.GetPlacedBuildings()[0].instanceGuid;
            Assert.IsTrue(animalFarm.TryGetPen(penGuid, out AnimalPenState pen));
            pen.slots[0].animalDefId = "AN002";
            pen.slots[0].phase = AnimalFarmSlotPhase.Producing;
            pen.slots[0].productionDaysAccumulated = 1;
            pen.slots[0].lastFedDayIndex = 0;

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(1, captured.saveDataVersion);
            Assert.IsNotNull(captured.animalFarmPens);
            Assert.AreEqual(1, captured.animalFarmPens.Length);
            Assert.IsNotNull(captured.animalFarmPens[0].slots);
            Assert.GreaterOrEqual(captured.animalFarmPens[0].slots.Length, 1);
            Assert.AreEqual("AN002", captured.animalFarmPens[0].slots[0].animalDefId);
            Assert.AreEqual((int)AnimalFarmSlotPhase.Producing, captured.animalFarmPens[0].slots[0].phase);

            animalFarm.ApplySaveSnapshots(System.Array.Empty<AnimalFarmPenSnapshot>());
            Assert.IsTrue(animalFarm.TryGetPen(penGuid, out AnimalPenState stillThere));
            Assert.AreEqual("AN002", stillThere.slots[0].animalDefId);

            save.ApplySaveFile(captured);
            Assert.IsTrue(animalFarm.TryGetPen(penGuid, out AnimalPenState restored));
            Assert.AreEqual("AN002", restored.slots[0].animalDefId);
            Assert.AreEqual(AnimalFarmSlotPhase.Producing, restored.slots[0].phase);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(animalGo);
            Object.DestroyImmediate(buildingGo);
            Object.DestroyImmediate(saveGo);
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void SetFieldValue(UnityEngine.Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
