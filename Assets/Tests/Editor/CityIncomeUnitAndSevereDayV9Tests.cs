using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Plan V9 §9.1 item 3 and §21.5.</summary>
    public sealed class CityIncomeUnitAndSevereDayV9Tests
    {
        private GameObject host;
        private LedgerSystem ledger;
        private CityBuildingSystem city;

        [SetUp]
        public void SetUp()
        {
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(InventorySystem));
            host = new GameObject("__CityIncomeUnitTest");
            ledger = host.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            InventorySystem inventory = host.AddComponent<InventorySystem>();
            inventory.Initialize();
            city = host.AddComponent<CityBuildingSystem>();
            city.Initialize(ledger, inventory);
            inventory.AddItem("HEART_T1", 2);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(InventorySystem));
        }

        [Test]
        public void AMultiplier_IsNotGold()
        {
            Assert.AreEqual(0f, city.GetPassiveIncomePerDayFromCsv(), "1.10 and 1.00 were added up and paid as 2 gold.");

            PassiveIncomeSystem passive = host.AddComponent<PassiveIncomeSystem>();
            typeof(PassiveIncomeSystem).GetField("cityBuildingSystem", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(passive, city);
            passive.Initialize(ledger);
            int before = ledger.Gold;
            passive.TickIncome();
            Assert.AreEqual(before, ledger.Gold);
        }

        [Test]
        public void ItStillRaisesWhatTheOtherBuildingsEarn()
        {
            Assert.AreEqual(1.10f, city.GetPassiveIncomeMultiplier(), 0.001f);
        }

        [Test]
        public void SevereIsDayFour_BlockedIsDayThree()
        {
            DelinquencySystem overdue = host.AddComponent<DelinquencySystem>();
            overdue.SyncFromFinance(true, 3);
            Assert.IsTrue(overdue.IsActionBlocked);
            Assert.IsFalse(overdue.IsSevere);

            overdue.SyncFromFinance(true, 4);
            Assert.IsTrue(overdue.IsSevere);
        }
    }
}
