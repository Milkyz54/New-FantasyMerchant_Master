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

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(target, value);
        }

        private static void InvokePrivate(Object target, string methodName)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance);
            method.Invoke(target, null);
        }
    }
}
