using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BootstrapStructureTests
    {
        [Test]
        public void LedgerSystem_TracksIncomeAndExpense()
        {
            var go = new GameObject("ledger");
            var ledger = go.AddComponent<LedgerSystem>();
            ledger.Initialize();

            ledger.RecordIncome("test", 100);
            bool spent = ledger.TryRecordExpense("test", 40);

            Assert.IsTrue(spent);
            Assert.AreEqual(60, ledger.Gold);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void MapZoneManager_RaisesEnterZoneEvent()
        {
            var go = new GameObject("zone");
            var manager = go.AddComponent<MapZoneManager>();
            manager.Initialize();

            bool raised = false;
            manager.OnPlayerEnterZone += _ => raised = true;
            manager.PlayerEnteredZone(ZoneType.City);

            Assert.IsTrue(raised);
            Assert.AreEqual(ZoneType.City, manager.CurrentZone);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void MapZoneManager_ExitingCurrentZone_ReturnsToPath()
        {
            var go = new GameObject("zone");
            var manager = go.AddComponent<MapZoneManager>();
            manager.Initialize();
            manager.PlayerEnteredZone(ZoneType.Farm);

            manager.PlayerExitedZone(ZoneType.Farm);

            Assert.AreEqual(ZoneType.Path, manager.CurrentZone);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void BossRaidManager_IsReadyAfterInitialize()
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

            Assert.IsTrue(raid.IsReady());

            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(cityGo);
        }
    }
}
