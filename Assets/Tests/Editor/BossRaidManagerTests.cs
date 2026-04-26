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
            raid.Initialize(ledger, city);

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
            raid.Initialize(ledger, city);

            time.AdvanceHour();

            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void SoftIntroWarning_EndsWithoutActivatingRaid()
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
            raid.Initialize(ledger, city);

            time.AdvanceHour();
            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);

            raid.TickWarning(2f);
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);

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
    }
}
