using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class RaidBossSiegeIntegrationTests
    {
        private const string TestBuildingId = "RAID_SIEGE_TARGET";

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
        }

        [TearDown]
        public void TearDown()
        {
            SetUp();
        }

        [Test]
        public void BossReachesBuilding_TriggersSiege()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 50);
            int before = harness.City.GetRaidDurability(TestBuildingId, out _);

            PositionBossAtBuilding(harness);
            float distance = Vector2.Distance(
                harness.Boss.transform.position,
                harness.Building.transform.position);
            Assert.LessOrEqual(distance, 2f);
            InvokeTrySiege(harness.Boss, harness.Building);

            int after = harness.City.GetRaidDurability(TestBuildingId, out _);
            Assert.Less(after, before);
            harness.Destroy();
        }

        [Test]
        public void SiegeBuilding_ReducesCityDurability()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 50);
            int before = harness.City.GetRaidDurability(TestBuildingId, out _);

            InvokeTrySiege(harness.Boss, harness.Building);

            int after = harness.City.GetRaidDurability(TestBuildingId, out _);
            Assert.Less(after, before);
            harness.Destroy();
        }

        [Test]
        public void BuildingDestroyed_TriggersRuinEvent()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 10);
            bool ruinFired = false;
            harness.Boss.OnCityStructureDestroyed += _ => ruinFired = true;

            InvokeTrySiege(harness.Boss, harness.Building);

            Assert.IsTrue(ruinFired);
            Assert.IsTrue(harness.City.IsBuildingDamaged(TestBuildingId));
            harness.Destroy();
        }

        [Test]
        public void RuinEvent_SetsRaidToFailed()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 10);
            var raidGo = new GameObject("raid");
            var raid = raidGo.AddComponent<BossRaidManager>();
            raid.Initialize(harness.Ledger, harness.City);
            raid.EditModeTests_SetActiveRaidCountdown(600f);
            SetField(raid, "activeBoss", harness.Boss);

            MethodInfo onRuined = typeof(BossRaidManager).GetMethod(
                "OnCityStructureRuined",
                BindingFlags.Instance | BindingFlags.NonPublic);
            harness.Boss.OnCityStructureDestroyed += building =>
            {
                SetField(raid, "activeBoss", null);
                onRuined.Invoke(raid, new object[] { building });
            };

            InvokeTrySiege(harness.Boss, harness.Building);

            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
            UnityEngine.Object.DestroyImmediate(raidGo);
            harness.Destroy();
        }

        private sealed class SiegeHarness
        {
            public GameObject RootGo { get; }
            public CityBuildingSystem City { get; }
            public CityDefenseSystem Defense { get; }
            public CityBuilding Building { get; }
            public RaidBossEnemy Boss { get; }
            public LedgerSystem Ledger { get; }

            public SiegeHarness(
                GameObject rootGo,
                CityBuildingSystem city,
                CityDefenseSystem defense,
                CityBuilding building,
                RaidBossEnemy boss,
                LedgerSystem ledger)
            {
                RootGo = rootGo;
                City = city;
                Defense = defense;
                Building = building;
                Boss = boss;
                Ledger = ledger;
            }

            public void Destroy()
            {
                UnityEngine.Object.DestroyImmediate(RootGo);
            }
        }

        private static SiegeHarness CreateSiegeHarness(int maxDurability)
        {
            var rootGo = new GameObject("raid_siege_test_root");
            var cityGo = new GameObject("city");
            var defenseGo = new GameObject("defense");
            var buildingGo = new GameObject("building");
            var bossGo = new GameObject("boss");
            var ledgerGo = new GameObject("ledger");

            cityGo.transform.SetParent(rootGo.transform, false);
            defenseGo.transform.SetParent(rootGo.transform, false);
            buildingGo.transform.SetParent(rootGo.transform, false);
            bossGo.transform.SetParent(rootGo.transform, false);
            ledgerGo.transform.SetParent(rootGo.transform, false);

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var defense = defenseGo.AddComponent<CityDefenseSystem>();
            var building = buildingGo.AddComponent<CityBuilding>();
            var boss = bossGo.AddComponent<RaidBossEnemy>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            SetField(city, "defaultRaidDurabilityMax", maxDurability);
            SetField(building, "buildingId", TestBuildingId);
            SetField(defense, "cityBuildingSystem", city);
            SetField(boss, "targetBuildings", new[] { building });
            SetField(boss, "cityReachDistance", 2f);

            CombatEditModeTestUtil.EnsureInActiveLoadedScene(rootGo);

            return new SiegeHarness(rootGo, city, defense, building, boss, ledger);
        }

        private static void PositionBossAtBuilding(SiegeHarness harness)
        {
            harness.Boss.transform.position = harness.Building.transform.position;
        }

        private static void InvokeTrySiege(RaidBossEnemy boss, CityBuilding target)
        {
            MethodInfo siege = typeof(RaidBossEnemy).GetMethod(
                "TrySiegeCityBuilding",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(siege);
            siege.Invoke(boss, new object[] { target });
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
