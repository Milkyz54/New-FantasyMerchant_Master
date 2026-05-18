using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityDefenseSystemTests
    {
        private const string TestBuildingId = "SIEGE_TARGET";

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [TearDown]
        public void TearDown()
        {
            SetUp();
        }

        [Test]
        public void DamageBuilding_ReducesDurability()
        {
            CityDefenseHarness harness = CreateHarness(defenseMultiplierCsv: null);
            int before = harness.City.GetRaidDurability(TestBuildingId, out _);

            harness.Defense.DamageBuilding(harness.BuildingGo, out bool ruined);

            int after = harness.City.GetRaidDurability(TestBuildingId, out _);
            Assert.IsFalse(ruined);
            Assert.Less(after, before);
            harness.Destroy();
        }

        [Test]
        public void DamageBuilding_WithHighMultiplier_ReducesDamage()
        {
            const string csv =
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.00\n" +
                "WATCH_TOWER,2,1.00,2.00\n";

            CityDefenseHarness low = CreateHarness(csv, unlockWatchTowerTier: 1);
            low.Defense.DamageBuilding(low.BuildingGo, out _);
            int lowDrop = low.MaxDurability - low.City.GetRaidDurability(TestBuildingId, out _);
            low.Destroy();

            CityDefenseHarness high = CreateHarness(csv, unlockWatchTowerTier: 2);
            high.Defense.DamageBuilding(high.BuildingGo, out _);
            int highDrop = high.MaxDurability - high.City.GetRaidDurability(TestBuildingId, out _);
            high.Destroy();

            Assert.Greater(lowDrop, highDrop);
        }

        [Test]
        public void DamageBuilding_ToZero_SetsRuinedFlag()
        {
            CityDefenseHarness harness = CreateHarness(defenseMultiplierCsv: null, maxDurability: 12);
            bool ruined = false;
            for (int i = 0; i < 5 && !ruined; i++)
            {
                harness.Defense.DamageBuilding(harness.BuildingGo, out ruined);
            }

            Assert.IsTrue(ruined);
            Assert.IsTrue(harness.City.IsBuildingDamaged(TestBuildingId));
            harness.Destroy();
        }

        [Test]
        public void RepairBuilding_RestoresDurability()
        {
            CityDefenseHarness harness = CreateHarness(defenseMultiplierCsv: null, maxDurability: 10);
            while (!harness.City.IsBuildingDamaged(TestBuildingId))
            {
                harness.Defense.DamageBuilding(harness.BuildingGo, out _);
            }

            harness.Defense.RepairBuilding(harness.BuildingGo);

            Assert.IsFalse(harness.City.IsBuildingDamaged(TestBuildingId));
            int current = harness.City.GetRaidDurability(TestBuildingId, out int max);
            Assert.AreEqual(max, current);
            harness.Destroy();
        }

        [Test]
        public void DefenseMultiplier_IncreasesWithBuildingTier()
        {
            const string csv =
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.30\n";

            CityDefenseHarness harness = CreateHarness(csv, unlockWatchTowerTier: 1);
            float tier1 = harness.City.GetDefenseMultiplier();
            Assert.IsTrue(harness.City.SetBuildingTier("WATCH_TOWER", 2));
            float tier2 = harness.City.GetDefenseMultiplier();

            Assert.Greater(tier2, tier1);
            harness.Destroy();
        }

        private sealed class CityDefenseHarness
        {
            public GameObject RootGo { get; }
            public CityBuildingSystem City { get; }
            public CityDefenseSystem Defense { get; }
            public GameObject BuildingGo { get; }
            public int MaxDurability { get; }

            public CityDefenseHarness(
                GameObject rootGo,
                CityBuildingSystem city,
                CityDefenseSystem defense,
                GameObject buildingGo,
                int maxDurability)
            {
                RootGo = rootGo;
                City = city;
                Defense = defense;
                BuildingGo = buildingGo;
                MaxDurability = maxDurability;
            }

            public void Destroy()
            {
                Object.DestroyImmediate(RootGo);
            }
        }

        private static CityDefenseHarness CreateHarness(
            string defenseMultiplierCsv,
            int unlockWatchTowerTier = 0,
            int maxDurability = 0)
        {
            var rootGo = new GameObject("city_defense_test_root");
            var cityGo = new GameObject("city");
            var defenseGo = new GameObject("defense");
            var buildingGo = new GameObject("building");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            cityGo.transform.SetParent(rootGo.transform, false);
            defenseGo.transform.SetParent(rootGo.transform, false);
            buildingGo.transform.SetParent(rootGo.transform, false);
            ledgerGo.transform.SetParent(rootGo.transform, false);
            invGo.transform.SetParent(rootGo.transform, false);

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var defense = defenseGo.AddComponent<CityDefenseSystem>();
            var building = buildingGo.AddComponent<CityBuilding>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);

            if (!string.IsNullOrEmpty(defenseMultiplierCsv))
            {
                SetField(city, "buildingBonusCsv", new TextAsset(defenseMultiplierCsv));
                city.Initialize(ledger, inventory);
            }

            if (maxDurability > 0)
            {
                SetField(city, "defaultRaidDurabilityMax", maxDurability);
            }

            SetField(building, "buildingId", TestBuildingId);
            SetField(defense, "cityBuildingSystem", city);

            if (unlockWatchTowerTier > 0)
            {
                inventory.AddItem("HEART_T2", 1);
                Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T2"));
                if (unlockWatchTowerTier > 1)
                {
                    Assert.IsTrue(city.SetBuildingTier("WATCH_TOWER", unlockWatchTowerTier));
                }
            }

            int max = city.GetRaidDurability(TestBuildingId, out _);
            return new CityDefenseHarness(rootGo, city, defense, buildingGo, max);
        }

        private static void SetField(Object target, string fieldName, object value)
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
