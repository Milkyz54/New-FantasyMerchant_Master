using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The same night, measured 2026-12-20: slept in bed AM009 paid its family bonus of 36, ended by the
    /// clock at midnight it paid nothing. Counting placed buildings only works while playing, so PlayMode.
    /// </summary>
    public sealed class Am009MidnightBonusPlayModeTests
    {
        private GameObject host;
        private LedgerSystem previousLedger;
        private BuildingSystem previousBuildings;
        private LedgerSystem ledger;
        private BuildingSystem buildings;

        [SetUp]
        public void SetUp()
        {
            previousLedger = LedgerSystem.Instance;
            previousBuildings = BuildingSystem.Instance;
            Publish(typeof(LedgerSystem), null);
            Publish(typeof(BuildingSystem), null);
            DailySettlementCoordinator.ResetForTests();
            Am009FamilyVisitorDailyApplyDedupRules.ResetForTests();
            Am009FamilyVisitorDailySummaryStore.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();

            host = new GameObject("__Am009Test");
            ledger = host.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            buildings = host.AddComponent<BuildingSystem>();
            buildings.RestorePlacementsFromSave(
                new[]
                {
                    new PlacedBuildingSnapshot
                    {
                        instanceGuid = "am009-test",
                        buildingId = "AM009",
                        placementSceneName = "CityIndoor"
                    }
                },
                null);
            Assert.AreEqual(1, Am009FamilyVisitorActiveRules.CountPlacedAm009(), "Test setup failed to place AM009.");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Publish(typeof(LedgerSystem), previousLedger);
            Publish(typeof(BuildingSystem), previousBuildings);
            DailySettlementCoordinator.ResetForTests();
            // A game that is already running keeps settling its days, or the loan would be collected twice in later tests.
            GameBootstrapper game = Object.FindFirstObjectByType<GameBootstrapper>();
            if (game) DailySettlementCoordinator.Register(game);
            Am009FamilyVisitorDailyApplyDedupRules.ResetForTests();
            Am009FamilyVisitorDailySummaryStore.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        [Test]
        public void TheClockEndsTheDay_AndTheBonusIsPaid()
        {
            ledger.RecordIncome("MarketSell", 200);

            int paid = PaidBySettlement();

            Assert.Greater(paid, 0, "Midnight paid no family bonus.");
            Assert.AreEqual(paid, Am009FamilyVisitorDailySummaryStore.CaptureAndClear(), "The summary's line.");
        }

        [Test]
        public void TheBedPaysFirst_TheSettlementDoesNotPayAgain()
        {
            ledger.RecordIncome("MarketSell", 200);
            Assert.Greater(Am009FamilyVisitorDailyBridge.TryApplyForConcludingDay(4), 0, "Test setup failed: the bed paid nothing.");

            Assert.AreEqual(0, PaidBySettlement());
        }

        [Test]
        public void ADayWithoutRealPlay_PaysNoBonus()
        {
            ledger.RecordIncome("MarketSell", 100);
            Assert.AreEqual(0, PaidBySettlement());
        }

        /// <summary>Gold the day's end brought in; no income system is passed, so only the bonus can.</summary>
        private int PaidBySettlement()
        {
            int before = ledger.Gold;
            DailySettlementCoordinator.Result result = DailySettlementCoordinator.Settle(5, null, buildings, null);
            return ledger.Gold - before + result.opexCharged;
        }

        private static void Publish(System.Type type, object value)
        {
            type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .SetValue(null, value);
        }
    }
}
