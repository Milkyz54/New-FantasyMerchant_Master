using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BossRaidManagerTests
    {
        [Test]
        public void Initialize_LoadsWavesFromCsv()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");
            var timeGo = new GameObject("time");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var time = timeGo.AddComponent<TimeSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            time.Initialize();

            SetField(raid, "bossEventTableCsv", new TextAsset("BossID,RaidHour,WarningSeconds,GoldReward\nBOSS_A,10,60,120\n"));
            SetField(raid, "timeSystem", time);
            SetField(raid, "phase3Only", false);
            raid.Initialize(ledger, city);
            InvokePrivate(raid, "ActivateRaidSchedule");

            Assert.AreEqual(1, raid.LoadedWaveCount);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void HourMatchingCsv_TransitionsToWarning()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");
            var timeGo = new GameObject("time");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var time = timeGo.AddComponent<TimeSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            time.Initialize();

            SetField(raid, "bossEventTableCsv", new TextAsset("BossID,RaidHour,WarningSeconds,GoldReward\nBOSS_A,7,60,120\n"));
            SetField(raid, "timeSystem", time);
            SetField(raid, "phase3Only", false);
            raid.Initialize(ledger, city);
            InvokePrivate(raid, "ActivateRaidSchedule");

            time.AdvanceHour();

            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void SoftIntroWarning_StartsWarningState()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");
            var timeGo = new GameObject("time");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var time = timeGo.AddComponent<TimeSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            time.Initialize();

            SetField(raid, "bossEventTableCsv", new TextAsset("BossID,RaidHour,WarningSeconds,GoldReward\nBOSS_A,7,1,120\n"));
            SetField(raid, "timeSystem", time);
            SetField(raid, "softIntroRaidMode", true);
            SetField(raid, "allowRaidActivationDuringSoftIntro", false);
            SetField(raid, "phase3Only", false);
            raid.Initialize(ledger, city);
            InvokePrivate(raid, "ActivateRaidSchedule");

            time.AdvanceHour();
            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void RaidCleared_GrantsGoldReward()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            raid.Initialize(ledger, city);

            var wave = new BossRaidManager.RaidWaveConfig
            {
                bossId = "BOSS_TEST",
                goldReward = 120
            };
            SetField(raid, "activeWave", wave);
            Assert.AreEqual(0, ledger.Gold);

            InvokePrivate(raid, "OnBossDefeated");

            Assert.AreEqual(120, ledger.Gold);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
        }

        [Test]
        public void OnCityStructureRuined_SetsFailedState()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");
            var buildingGo = new GameObject("ruined_building");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            raid.Initialize(ledger, city);
            raid.EditModeTests_SetActiveRaidCountdown(600f);

            InvokePrivate(raid, "OnCityStructureRuined", buildingGo);

            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(buildingGo);
        }

        [Test]
        public void RaidFailed_NoGoldGranted()
        {
            var raidGo = new GameObject("raid");
            var ledgerGo = new GameObject("ledger");
            var cityGo = new GameObject("city");
            var buildingGo = new GameObject("ruined_building");

            var raid = raidGo.AddComponent<BossRaidManager>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();

            ledger.Initialize();
            city.Initialize(ledger);
            raid.Initialize(ledger, city);

            var wave = new BossRaidManager.RaidWaveConfig { goldReward = 250 };
            SetField(raid, "activeWave", wave);
            Assert.AreEqual(0, ledger.Gold);

            InvokePrivate(raid, "OnCityStructureRuined", buildingGo);
            Assert.AreEqual(0, ledger.Gold);

            SetField(raid, "activeWave", wave);
            raid.EditModeTests_SetActiveRaidCountdown(2f);
            raid.EditModeTests_AdvanceRaidCountdown(3f);
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
            Assert.AreEqual(0, ledger.Gold);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(buildingGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(target, value);
        }

        private static void InvokePrivate(Object target, string methodName, params object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(
                methodName,
                BindingFlags.NonPublic | BindingFlags.Instance);
            method.Invoke(target, args.Length == 0 ? null : args);
        }
    }
}
