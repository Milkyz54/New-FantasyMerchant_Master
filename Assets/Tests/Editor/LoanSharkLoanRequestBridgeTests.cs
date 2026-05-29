using FantasyMerchant.City;
using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LoanSharkLoanRequestBridgeTests
    {
        [Test]
        public void TryRequestLoan_WithValidPlan_Approves()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetLoanCsv(finance,
                "plan_id,principal,interest_rate,term_days,miss_penalty_rate\n" +
                "STARTER_LOAN,100,0.1,7,0.1\n");
            finance.Initialize(ledger, city, daily);

            bool ok = LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out string message);

            Assert.IsTrue(ok, message);
            Assert.IsTrue(finance.HasActiveLoan);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        private static void SetLoanCsv(CityFinanceSystem finance, string csv)
        {
            var field = typeof(CityFinanceSystem).GetField(
                "loanPlansCsv",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(finance, new TextAsset(csv));
        }
    }
}
