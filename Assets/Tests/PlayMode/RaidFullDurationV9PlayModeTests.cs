using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// V9 R9 Q30 — a raid ends only when the boss dies or the 120 s window runs out.
    /// Boss dies → BossDrop 50 (+ RaidClear 20 only if no building was ruined). Time out → nothing.
    /// </summary>
    public class RaidFullDurationV9PlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string BuildingId = "RAID_Q30_TARGET";
        private readonly List<GameObject> created = new List<GameObject>();

        private LedgerSystem ledger;
        private CityBuildingSystem city;
        private CityBuilding building;
        private RaidBossEnemy boss;
        private BossRaidManager raid;
        private int bossDefeatedEvents;

        [SetUp]
        public void SetUp()
        {
            // The play-mode runner reuses this fixture instance, so a counter left over from the
            // previous test keeps climbing — which is why these tests passed alone and failed in the
            // suite, reporting 2 and 3 payouts where one happened.
            bossDefeatedEvents = 0;

            ResetInstance(typeof(LedgerSystem));
            ledger = New("ledger").AddComponent<LedgerSystem>();
            ledger.Initialize();
            city = New("city").AddComponent<CityBuildingSystem>();
            city.Initialize(ledger);
            SetField(city, "defaultRaidDurabilityMax", 10); // one siege tick ruins it
            CityDefenseSystem defense = New("defense").AddComponent<CityDefenseSystem>();
            SetField(defense, "cityBuildingSystem", city);
            building = New("building").AddComponent<CityBuilding>();
            SetField(building, "buildingId", BuildingId);

            boss = New("boss").AddComponent<RaidBossEnemy>();
            SetField(boss, "targetBuildings", new[] { building });
            boss.transform.position = new Vector3(500f, 500f, 0f); // far away: Update only walks, no siege

            raid = New("raid").AddComponent<BossRaidManager>();
            raid.Initialize(ledger, city); // wave_001 from BossEventTable.csv (gold_reward 20)
            StartRaidWithBoss();
        }

        // UnityTearDown, not TearDown: in play mode Object.Destroy is deferred to the end of the
        // frame, so objects from one test were still alive — and still subscribed to raid events —
        // when the next test began, which made event counts accumulate across the suite.
        [UnityTearDown]
        public IEnumerator UnityTearDown()
        {
            for (int i = created.Count - 1; i >= 0; i--)
            {
                if (created[i] != null)
                {
                    UnityEngine.Object.Destroy(created[i]);
                }
            }

            created.Clear();
            ResetInstance(typeof(LedgerSystem));

            yield return null;
        }

        [UnityTest]
        public IEnumerator Ruin_DoesNotEndRaid_ThenBossDies_Pays50_NoRaidClear()
        {
            int before = ledger.Gold;
            yield return null;

            Siege();
            Assert.IsTrue(city.IsBuildingDamaged(BuildingId), "building ruined");
            Assert.AreEqual(BossRaidManager.RaidState.Active, raid.State, "a ruin no longer ends the raid");
            Siege(); // boss keeps sieging the same ruined building
            Assert.AreEqual(BossRaidManager.RaidState.Active, raid.State);

            boss.Defeat();
            yield return null;

            Assert.AreEqual(1, bossDefeatedEvents);
            Assert.AreEqual(50, ledger.Gold - before, "BossDrop 50 only — no RaidClear after a ruin");
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
        }

        [UnityTest]
        public IEnumerator BossDies_NoRuin_Pays50Plus20()
        {
            int before = ledger.Gold;
            yield return null;

            boss.Defeat();
            yield return null;

            Assert.AreEqual(70, ledger.Gold - before, "BossDrop 50 + RaidClear 20");
            Assert.LessOrEqual(ledger.Gold - before, BossRaidRewardRules.RoundOneMaxGold);
        }

        [UnityTest]
        public IEnumerator Timeout_BossAlive_PaysNothing_NoDrops()
        {
            int before = ledger.Gold;
            yield return null;

            Siege(); // even with a ruin, timeout pays nothing
            raid.EditModeTests_AdvanceRaidCountdown(BossRaidManager.RaidActiveDurationSeconds + 1f);
            yield return null;

            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
            Assert.AreEqual(0, ledger.Gold - before);
            Assert.AreEqual(0, bossDefeatedEvents, "boss did not die → no BossDrop / heart roll");
            Assert.IsTrue(boss == null, "boss removed when time runs out");
        }

        [UnityTest]
        public IEnumerator Rewards_PaidOncePerRaid()
        {
            int before = ledger.Gold;
            yield return null;

            boss.Defeat();
            yield return null;
            raid.ForceClearActiveRaid(); // raid already over → ignored
            raid.EditModeTests_AdvanceRaidCountdown(999f);
            yield return null;

            Assert.AreEqual(70, ledger.Gold - before);
            Assert.AreEqual(1, bossDefeatedEvents);
        }

        private void StartRaidWithBoss()
        {
            raid.EditModeTests_SetActiveRaidCountdown(BossRaidManager.RaidActiveDurationSeconds);
            var waves = (List<BossRaidManager.RaidWaveConfig>)typeof(BossRaidManager).GetField("raidWaves", Any).GetValue(raid);
            Assert.IsTrue(waves.Count > 0, "wave_001 loaded");
            Assert.AreEqual(20, waves[0].goldReward);
            typeof(BossRaidManager).GetField("activeWave", Any).SetValue(raid, waves[0]);
            typeof(BossRaidManager).GetField("activeBoss", Any).SetValue(raid, boss);
            typeof(BossRaidManager).GetField("buildingDestroyedThisRaid", Any).SetValue(raid, false);
            typeof(BossRaidManager).GetField("raidClearPaidThisRaid", Any).SetValue(raid, false);

            // Same subscriptions as BossRaidManager.RaidCoroutine.
            MethodInfo onDefeated = typeof(BossRaidManager).GetMethod("OnBossDefeated", Any);
            MethodInfo onRuined = typeof(BossRaidManager).GetMethod("OnCityStructureRuined", Any);
            boss.OnDefeated += () =>
            {
                bossDefeatedEvents++;
                onDefeated.Invoke(raid, null);
            };
            boss.OnCityStructureDestroyed += b => onRuined.Invoke(raid, new object[] { b });
        }

        private void Siege()
        {
            MethodInfo siege = typeof(RaidBossEnemy).GetMethod("TrySiegeCityBuilding", Any);
            siege.Invoke(boss, new object[] { building });
        }

        private GameObject New(string name)
        {
            var go = new GameObject("q30_" + name);
            created.Add(go);
            return go;
        }

        private static void SetField(UnityEngine.Object target, string field, object value)
        {
            FieldInfo f = target.GetType().GetField(field, Any);
            Assert.IsNotNull(f, field);
            f.SetValue(target, value);
        }

        private static void ResetInstance(Type type)
        {
            PropertyInfo p = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            p?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
