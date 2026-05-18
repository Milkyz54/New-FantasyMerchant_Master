using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityBuildingSystemTests
    {
        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [TearDown]
        public void TearDown()
        {
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [Test]
        public void Unlock_ConsumesRequiredHeartFromInventory()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);

            bool ok = city.Unlock("BUILDING_A", "HEART_T1", sinkValue: 10);

            Assert.IsTrue(ok);
            Assert.AreEqual(0, inventory.GetCount("HEART_T1"));
            Assert.AreEqual(10, ledger.Gold);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void Unlock_AmusementPark_ImprovesPassiveIncomeMultiplier()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T2", 1);
            city.Initialize(ledger, inventory);

            float before = city.GetPassiveIncomeMultiplier();
            bool ok = city.Unlock("AMUSEMENT_PARK", "HEART_T2");
            float after = city.GetPassiveIncomeMultiplier();

            Assert.IsTrue(ok);
            Assert.Greater(after, before);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void BuildingBuffsCsv_WatchTower_ImprovesDefenseMultiplier()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T2", 1);
            city.Initialize(ledger, inventory);

            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.30\n"));
            city.Initialize(ledger, inventory);

            float before = city.GetDefenseMultiplier();
            bool ok = city.Unlock("WATCH_TOWER", "HEART_T2");
            float tier1 = city.GetDefenseMultiplier();
            bool tierUpdated = city.SetBuildingTier("WATCH_TOWER", 2);
            float tier2 = city.GetDefenseMultiplier();

            Assert.IsTrue(ok);
            Assert.Greater(tier1, before);
            Assert.IsTrue(tierUpdated);
            Assert.Greater(tier2, tier1);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void UpgradeBuildingTier_ConsumesHeart_AndIncreasesTier()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            inventory.AddItem("HEART_T2", 1);
            inventory.AddItem("HEART_T3", 1);
            city.Initialize(ledger, inventory);
            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "AMUSEMENT_PARK,1,1.10,1.00\n" +
                "AMUSEMENT_PARK,2,1.20,1.00\n"));
            SetField(city, "buildingUpgradeCostCsv", new TextAsset(
                "BuildingId,TargetTier,RequiredHeartId,RequiredHeartAmount,SinkValue\n" +
                "AMUSEMENT_PARK,2,HEART_T2,1,50\n" +
                "AMUSEMENT_PARK,3,HEART_T3,1,100\n"));
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            int beforeTier = city.GetBuildingTier("AMUSEMENT_PARK");
            bool upgraded = city.UpgradeBuildingTier("AMUSEMENT_PARK");
            int afterTier = city.GetBuildingTier("AMUSEMENT_PARK");

            Assert.AreEqual(1, beforeTier);
            Assert.IsTrue(upgraded);
            Assert.AreEqual(2, afterTier);
            Assert.AreEqual(0, inventory.GetCount("HEART_T2"));
            Assert.AreEqual(1, inventory.GetCount("HEART_T3"));

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void UpgradeBuildingTier_FailsAtMaxTier_WithoutConsumingHeart()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            inventory.AddItem("HEART_T2", 1);
            city.Initialize(ledger, inventory);
            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.20\n"));
            SetField(city, "buildingUpgradeCostCsv", new TextAsset(
                "BuildingId,TargetTier,RequiredHeartId,RequiredHeartAmount,SinkValue\n" +
                "WATCH_TOWER,2,HEART_T2,1,50\n"));
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.UpgradeBuildingTier("WATCH_TOWER"));
            int beforeHeart = inventory.GetCount("HEART_T2");
            bool upgradedAgain = city.UpgradeBuildingTier("WATCH_TOWER");

            Assert.IsFalse(upgradedAgain);
            Assert.AreEqual(beforeHeart, inventory.GetCount("HEART_T2"));

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void UpgradeBuildingTier_FailsWhenRequiredHeartMissing()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);
            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.20\n"));
            SetField(city, "buildingUpgradeCostCsv", new TextAsset(
                "BuildingId,TargetTier,RequiredHeartId,RequiredHeartAmount,SinkValue\n" +
                "WATCH_TOWER,2,HEART_T2,1,50\n"));
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            bool upgraded = city.UpgradeBuildingTier("WATCH_TOWER");

            Assert.IsFalse(upgraded);
            Assert.AreEqual(1, city.GetBuildingTier("WATCH_TOWER"));

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void TryRepairDamagedBuilding_ConsumesConfiguredCosts_AndClearsDamage()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            ledger.RecordIncome("seed", 500);
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.MarkBuildingDamaged("WATCH_TOWER"));
            SetField(city, "buildingRepairCostCsv", new TextAsset(
                "BuildingId,Tier,GoldCost,HeartId,HeartAmount\n" +
                "WATCH_TOWER,1,100,HEART_T1,1\n"));
            city.Initialize(ledger, inventory);
            Assert.IsTrue(city.MarkBuildingDamaged("WATCH_TOWER"));
            inventory.AddItem("HEART_T1", 1);

            int goldBefore = ledger.Gold;
            bool repaired = city.TryRepairDamagedBuilding("WATCH_TOWER");

            Assert.IsTrue(repaired);
            Assert.IsFalse(city.IsBuildingDamaged("WATCH_TOWER"));
            Assert.AreEqual(goldBefore - 100, ledger.Gold);
            Assert.AreEqual(0, inventory.GetCount("HEART_T1"));

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void TryGetNextUpgradeCost_ReturnsConfiguredRequirement()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);
            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.20\n"));
            SetField(city, "buildingUpgradeCostCsv", new TextAsset(
                "BuildingId,TargetTier,RequiredHeartId,RequiredHeartAmount,SinkValue\n" +
                "WATCH_TOWER,2,HEART_T2,2,50\n"));
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            bool hasCost = city.TryGetNextUpgradeCost("WATCH_TOWER", out int targetTier, out string heartId, out int heartAmount);

            Assert.IsTrue(hasCost);
            Assert.AreEqual(2, targetTier);
            Assert.AreEqual("HEART_T2", heartId);
            Assert.AreEqual(2, heartAmount);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void TryGetRepairCost_ReturnsConfiguredRequirement_ForDamagedBuilding()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);
            SetField(city, "buildingRepairCostCsv", new TextAsset(
                "BuildingId,Tier,GoldCost,HeartId,HeartAmount\n" +
                "WATCH_TOWER,1,80,HEART_T1,1\n"));
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.MarkBuildingDamaged("WATCH_TOWER"));
            bool hasCost = city.TryGetRepairCost("WATCH_TOWER", out int goldCost, out string heartId, out int heartAmount);

            Assert.IsTrue(hasCost);
            Assert.AreEqual(80, goldCost);
            Assert.AreEqual("HEART_T1", heartId);
            Assert.AreEqual(1, heartAmount);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void ApplyApeSabotage_OnlyTargetsCommercialShopEntertainmentOrParkCategories()
        {
            BuildingDataCatalog.EnsureLoaded();

            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 10);
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("RS001", "HEART_T1"));
            Assert.IsTrue(city.Unlock("FP001", "HEART_T1"));
            Assert.IsTrue(city.Unlock("AF001", "HEART_T1"));
            Assert.IsTrue(city.Unlock("EC001", "HEART_T1"));
            Assert.IsTrue(city.Unlock("SV001", "HEART_T1"));

            for (int i = 0; i < 80; i++)
            {
                string hit = city.ApplyApeSabotage();
                Assert.IsFalse(string.IsNullOrEmpty(hit), "Expected at least one eligible sabotage target.");
                Assert.AreNotEqual("RS001", hit);
                Assert.AreNotEqual("FP001", hit);
                Assert.AreNotEqual("AF001", hit);
                Assert.IsTrue(hit == "EC001" || hit == "SV001", $"Unexpected sabotage target: {hit}");
                city.RepairDamagedBuilding(hit);
            }

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void ApplyApeSabotage_ReturnsEmptyWhenNoEligibleCommercialBuildings()
        {
            BuildingDataCatalog.EnsureLoaded();

            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 2);
            city.Initialize(ledger, inventory);

            Assert.IsTrue(city.Unlock("RS001", "HEART_T1"));
            Assert.IsTrue(city.Unlock("FP001", "HEART_T1"));

            Assert.AreEqual(string.Empty, city.ApplyApeSabotage());

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        private static void SetField(UnityEngine.Object target, string fieldName, object value)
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
