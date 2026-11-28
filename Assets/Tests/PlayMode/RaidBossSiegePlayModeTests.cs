using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// PlayMode siege coverage ported from wip <c>RaidBossSiegeIntegrationTests</c> (EditMode).
    /// Isolated harness — no Main scene / full raid loop.
    /// </summary>
    public class RaidBossSiegePlayModeTests
    {
        private const string TestBuildingId = "RAID_SIEGE_TARGET";

        private readonly List<GameObject> _created = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
        }

        // UnityTearDown, not TearDown: in play mode Object.Destroy is deferred to the end of the
        // frame, so objects from one test were still alive — and still subscribed to raid events —
        // when the next test began, which made event counts accumulate across the suite.
        [UnityTearDown]
        public IEnumerator UnityTearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    UnityEngine.Object.Destroy(_created[i]);
                }
            }

            _created.Clear();
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");

            yield return null;
        }

        [UnityTest]
        public IEnumerator BossReachesBuilding_TriggersSiege()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 50);
            int before = harness.City.GetRaidDurability(TestBuildingId, out _);

            yield return null;
            PositionBossAtBuilding(harness);
            float distance = Vector2.Distance(
                harness.Boss.transform.position,
                harness.Building.transform.position);
            Assert.LessOrEqual(distance, 2f);
            InvokeTrySiege(harness.Boss, harness.Building);

            int after = harness.City.GetRaidDurability(TestBuildingId, out _);
            Assert.Less(after, before);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SiegeBuilding_ReducesCityDurability()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 50);
            int before = harness.City.GetRaidDurability(TestBuildingId, out _);

            yield return null;
            InvokeTrySiege(harness.Boss, harness.Building);

            int after = harness.City.GetRaidDurability(TestBuildingId, out _);
            Assert.Less(after, before);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BuildingDestroyed_TriggersRuinEvent()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 10);
            bool ruinFired = false;
            harness.Boss.OnCityStructureDestroyed += _ => ruinFired = true;

            yield return null;
            InvokeTrySiege(harness.Boss, harness.Building);

            Assert.IsTrue(ruinFired);
            Assert.IsTrue(harness.City.IsBuildingDamaged(TestBuildingId));
            yield return null;
        }

        [UnityTest]
        public IEnumerator RuinEvent_LeavesRaidRunning_Q30()
        {
            SiegeHarness harness = CreateSiegeHarness(maxDurability: 10);
            var raidGo = new GameObject("raid");
            Track(raidGo);
            var raid = raidGo.AddComponent<BossRaidManager>();
            raid.Initialize(harness.Ledger, harness.City);
            raid.EditModeTests_SetActiveRaidCountdown(600f);
            SetField(raid, "activeBoss", harness.Boss);

            MethodInfo onRuined = typeof(BossRaidManager).GetMethod(
                "OnCityStructureRuined",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(onRuined);
            // Q30: a ruin no longer removes the boss. The raid runs until the boss dies or time is up.
            harness.Boss.OnCityStructureDestroyed += building =>
            {
                onRuined.Invoke(raid, new object[] { building });
            };

            yield return null;
            InvokeTrySiege(harness.Boss, harness.Building);

            // Q30 — losing a building costs the raid-clear bonus, not the raid itself.
            Assert.AreEqual(
                BossRaidManager.RaidState.Active,
                raid.State,
                "A destroyed building must not end the raid; only boss death or the timeout does.");
            yield return null;
        }

        private sealed class SiegeHarness
        {
            public CityBuildingSystem City { get; }
            public CityDefenseSystem Defense { get; }
            public CityBuilding Building { get; }
            public RaidBossEnemy Boss { get; }
            public LedgerSystem Ledger { get; }

            public SiegeHarness(
                CityBuildingSystem city,
                CityDefenseSystem defense,
                CityBuilding building,
                RaidBossEnemy boss,
                LedgerSystem ledger)
            {
                City = city;
                Defense = defense;
                Building = building;
                Boss = boss;
                Ledger = ledger;
            }
        }

        private SiegeHarness CreateSiegeHarness(int maxDurability)
        {
            var rootGo = new GameObject("raid_siege_playmode_root");
            Track(rootGo);
            var cityGo = new GameObject("city");
            Track(cityGo);
            var defenseGo = new GameObject("defense");
            Track(defenseGo);
            var buildingGo = new GameObject("building");
            Track(buildingGo);
            var bossGo = new GameObject("boss");
            Track(bossGo);
            var ledgerGo = new GameObject("ledger");
            Track(ledgerGo);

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

            return new SiegeHarness(city, defense, building, boss, ledger);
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

        private void Track(GameObject go)
        {
            _created.Add(go);
        }

        private static void SetField(UnityEngine.Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            field.SetValue(target, value);
        }

        private static void ResetStaticSingletonProperty(Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
