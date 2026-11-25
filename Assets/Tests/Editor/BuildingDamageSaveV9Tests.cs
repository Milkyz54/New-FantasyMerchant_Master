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
    /// <summary>
    /// V9 H (P0) — damaged state + tier survive save → load, legacy saves still load,
    /// and loading never pays income / repair / heart sinks a second time.
    /// </summary>
    public class BuildingDamageSaveV9Tests
    {
        private GameObject ledgerGo, rosterGo, playerGo, invGo, animalGo, buildingGo, cityGo, saveGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
        private BuildingSystem building;
        private CityBuildingSystem city;
        private SaveSystem save;
        private HeroData hero;

        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAll<BuildingSystem>();
            DestroyAll<CityBuildingSystem>();
            DestroyAll<InventorySystem>();
            ResetSingleton(typeof(LedgerSystem));
            ResetSingleton(typeof(PlayerStats));
            ResetSingleton(typeof(InventorySystem));
            ResetSingleton(typeof(BuildingSystem));
            ResetSingleton(typeof(AnimalFarmSystem));
            LoanApeSabotageDayGuard.ResetForTests();

            ledgerGo = new GameObject("ledger");
            rosterGo = new GameObject("roster");
            playerGo = new GameObject("player");
            invGo = new GameObject("inventory");
            animalGo = new GameObject("animalFarm");
            buildingGo = new GameObject("building");
            cityGo = new GameObject("city");
            saveGo = new GameObject("save");

            ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            inventory = invGo.AddComponent<InventorySystem>();
            animalGo.AddComponent<AnimalFarmSystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            city = cityGo.AddComponent<CityBuildingSystem>();
            save = saveGo.AddComponent<SaveSystem>();

            hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("test", 1000);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            inventory.Initialize();
            city.Initialize(ledger, inventory);
            save.Initialize(ledger, roster, playerStats);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(hero);
            foreach (GameObject go in new[] { ledgerGo, rosterGo, playerGo, invGo, animalGo, buildingGo, cityGo, saveGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DestroyAll<BuildingSystem>();
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            LoanApeSabotageDayGuard.ResetForTests();
        }

        [Test]
        public void CityBuildingSystem_DamagedAndTier_SurviveSaveLoad_WithoutPayingAgain()
        {
            inventory.AddItem("HEART_T1", 2);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.SetBuildingTier("WATCH_TOWER", 2));
            Assert.IsTrue(city.MarkBuildingDamaged("AMUSEMENT_PARK"));

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.IsTrue(captured.hasCityBuildingState);
            Assert.AreEqual(2, captured.cityBuildingStates.Length);
            int goldAtSave = ledger.Gold;
            int heartsAtSave = inventory.GetCount("HEART_T1");

            // Mutate runtime state after the save.
            Assert.IsTrue(city.RepairDamagedBuilding("AMUSEMENT_PARK"));
            Assert.IsTrue(city.SetBuildingTier("WATCH_TOWER", 1));

            save.ApplySaveFile(captured);

            Assert.IsTrue(city.IsBuildingDamaged("AMUSEMENT_PARK"), "damaged must still be damaged after load");
            Assert.IsFalse(city.IsBuildingDamaged("WATCH_TOWER"));
            Assert.AreEqual(1, city.GetBuildingTier("AMUSEMENT_PARK"));
            Assert.AreEqual(2, city.GetBuildingTier("WATCH_TOWER"));
            Assert.AreEqual(2, city.UnlockedBuildingCount);
            Assert.AreEqual(goldAtSave, ledger.Gold, "load must not pay income or repair cost");
            Assert.AreEqual(heartsAtSave, inventory.GetCount("HEART_T1"), "load must not consume hearts");

            // Loading twice is idempotent.
            save.ApplySaveFile(captured);
            Assert.IsTrue(city.IsBuildingDamaged("AMUSEMENT_PARK"));
            Assert.AreEqual(goldAtSave, ledger.Gold);
        }

        [Test]
        public void PlacedBuildingDbBuilding_Damaged_SurvivesSaveLoad()
        {
            inventory.AddItem("RS001", 2);
            Assert.IsTrue(building.TryPlaceFromInventory("RS001", new Vector3(1f, 1f, 0f)));
            Assert.IsTrue(building.TryPlaceFromInventory("RS001", new Vector3(5f, 1f, 0f)));
            string damagedGuid = building.GetPlacedBuildings()[0].instanceGuid;
            string intactGuid = building.GetPlacedBuildings()[1].instanceGuid;
            Assert.IsTrue(building.SetPlacedDamaged(damagedGuid, true));
            Assert.IsFalse(building.SetPlacedDamaged(damagedGuid, true), "already damaged → no change");

            GameSaveFile captured = save.CaptureCurrentState();
            int goldAtSave = ledger.Gold;
            Assert.IsTrue(building.SetPlacedDamaged(damagedGuid, false));

            save.ApplySaveFile(captured);

            Assert.IsTrue(building.IsPlacedDamaged(damagedGuid));
            Assert.IsFalse(building.IsPlacedDamaged(intactGuid));
            Assert.AreEqual(1, building.CountDamagedForBuildingId("RS001"));
            Assert.AreEqual(goldAtSave, ledger.Gold);

            // JSON round trip (what PlayerPrefs actually stores).
            GameSaveFile reparsed = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(save.CaptureCurrentState()));
            int damagedRows = 0;
            foreach (PlacedBuildingSnapshot s in reparsed.placedBuildings)
            {
                if (s.isDamaged)
                {
                    damagedRows++;
                }
            }

            Assert.AreEqual(1, damagedRows);
        }

        [Test]
        public void ApeSabotageDayGuard_SurvivesSaveLoad()
        {
            LoanApeSabotageDayGuard.MarkRunOnDay(7);
            GameSaveFile captured = save.CaptureCurrentState();
            LoanApeSabotageDayGuard.ResetForTests();

            save.ApplySaveFile(captured);

            Assert.AreEqual(7, LoanApeSabotageDayGuard.LastExecutedDayIndex);
            Assert.IsTrue(LoanApeSabotageDayGuard.HasRunOnDay(7));
        }

        [Test]
        public void LegacySave_WithoutNewFields_LoadsAndLeavesCityStateUnchanged()
        {
            inventory.AddItem("HEART_T1", 1);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));

            // Pre-V9 payload: none of the new fields exist.
            GameSaveFile legacy = JsonUtility.FromJson<GameSaveFile>(
                "{\"saveDataVersion\":1,\"gold\":1000,\"placedBuildings\":[{\"instanceGuid\":\"abc\",\"buildingId\":\"RS001\",\"worldX\":1,\"worldY\":2,\"worldZ\":0}]}");
            Assert.IsFalse(legacy.hasCityBuildingState);
            Assert.AreEqual(-1, legacy.apeSabotageLastDayIndex);
            Assert.IsFalse(legacy.placedBuildings[0].isDamaged);
            Assert.AreEqual(0, legacy.placedBuildings[0].cumulativeInvestGold);

            save.ApplySaveFile(legacy);

            Assert.AreEqual(1, city.UnlockedBuildingCount, "legacy save must not wipe city state");
            Assert.AreEqual(1, building.GetPlacedBuildings().Count);
            Assert.IsFalse(building.IsPlacedDamaged("abc"));
            Assert.AreEqual(-1, LoanApeSabotageDayGuard.LastExecutedDayIndex);
        }

        private static void DestroyAll<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, fieldName);
            field.SetValue(target, value);
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
