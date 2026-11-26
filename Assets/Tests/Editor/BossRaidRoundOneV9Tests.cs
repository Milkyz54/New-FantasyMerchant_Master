using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 R8 §8.1–8.3 — raid round 1: 10:00, RaidClear 20 only without a destroyed building, 120 s, paid once.</summary>
    public class BossRaidRoundOneV9Tests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private GameObject raidGo, ledgerGo;
        private BossRaidManager raid;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            ledgerGo = new GameObject("ledger");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
            raidGo = new GameObject("raid");
            raid = raidGo.AddComponent<BossRaidManager>();
            raid.Initialize(ledger, null); // loads Resources/Data/BossEventTable.csv
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
        }

        [Test]
        public void Csv_Wave001_At10_Reward20_Warning10_SingleRow()
        {
            var waves = (List<BossRaidManager.RaidWaveConfig>)typeof(BossRaidManager).GetField("raidWaves", Any).GetValue(raid);
            Assert.AreEqual(1, waves.Count, "rounds 2–3 stay off (§8.1)");
            Assert.AreEqual("wave_001", waves[0].bossId);
            Assert.AreEqual(10, waves[0].raidHour);
            Assert.AreEqual(20, waves[0].goldReward);
            Assert.AreEqual(10f, waves[0].warningSeconds, 1e-4f);
        }

        [Test]
        public void ActiveDuration_Is120Seconds()
        {
            Assert.AreEqual(120f, BossRaidManager.RaidActiveDurationSeconds, 1e-4f);
        }

        [Test]
        public void Rules_RoundOneGold()
        {
            Assert.AreEqual(70, BossRaidRewardRules.ResolveRoundGold(50, 20, buildingDestroyedThisRaid: false));
            Assert.AreEqual(50, BossRaidRewardRules.ResolveRoundGold(50, 20, buildingDestroyedThisRaid: true));
            Assert.LessOrEqual(BossRaidRewardRules.ResolveRoundGold(50, 20, false), BossRaidRewardRules.RoundOneMaxGold);
            Assert.AreEqual(0, BossRaidRewardRules.ResolveRaidClearGold(20, true));
            Assert.AreEqual(20, BossRaidRewardRules.DefaultRaidClearGold, "missing column no longer pays the old 100");
        }

        [Test]
        public void Clear_NoBuildingDestroyed_Pays20_Once()
        {
            StartFakeRaid();
            int before = ledger.Gold;

            raid.ForceClearActiveRaid();
            Assert.AreEqual(20, ledger.Gold - before, "RaidClear 20, not the old 100");

            raid.EditModeTests_SetActiveRaidCountdown(60f); // same raid still flagged as paid
            raid.ForceClearActiveRaid();
            Assert.AreEqual(20, ledger.Gold - before, "RaidClear is paid once per raid");
        }

        [Test]
        public void Clear_AfterBuildingDestroyed_PaysNoRaidClear()
        {
            StartFakeRaid();
            typeof(BossRaidManager).GetField("buildingDestroyedThisRaid", Any).SetValue(raid, true);
            int before = ledger.Gold;

            raid.ForceClearActiveRaid();

            Assert.AreEqual(0, ledger.Gold - before);
        }

        private void StartFakeRaid()
        {
            raid.EditModeTests_SetActiveRaidCountdown(BossRaidManager.RaidActiveDurationSeconds);
            var waves = (List<BossRaidManager.RaidWaveConfig>)typeof(BossRaidManager).GetField("raidWaves", Any).GetValue(raid);
            typeof(BossRaidManager).GetField("activeWave", Any).SetValue(raid, waves[0]);
            typeof(BossRaidManager).GetField("buildingDestroyedThisRaid", Any).SetValue(raid, false);
            typeof(BossRaidManager).GetField("raidClearPaidThisRaid", Any).SetValue(raid, false);
        }
    }
}
