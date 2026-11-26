using System.Reflection;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 R8 Q28 — total repayment computed without float drift (BIG = 240,000, not 240,001).</summary>
    public class CityFinanceLoanRoundingV9Tests
    {
        private GameObject financeGo, ledgerGo;
        private CityFinanceSystem finance;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            ResetInstance(typeof(LedgerSystem));
            ledgerGo = new GameObject("ledger");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
            financeGo = new GameObject("finance");
            finance = financeGo.AddComponent<CityFinanceSystem>();
            finance.Initialize(ledger, null, null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(financeGo);
            Object.DestroyImmediate(ledgerGo);
            ResetInstance(typeof(LedgerSystem));
        }

        [TestCase("STARTER_LOAN", 11000)]
        [TestCase("GROWTH_LOAN", 57500)]
        [TestCase("BIG_LOAN", 240000)]
        public void TotalRepayment_IsExact(string planId, int expectedTotal)
        {
            Assert.IsTrue(finance.TryGetLoanPlanTerms(planId, out CityFinanceSystem.LoanPlanTerms t));
            Assert.AreEqual(expectedTotal, t.totalRepayment);
            Assert.AreEqual((t.totalRepayment + t.termDays - 1) / t.termDays, t.dailyInstallment, "installment = ceil(total ÷ term)");
        }

        [TestCase("STARTER_LOAN", 11000)]
        [TestCase("GROWTH_LOAN", 57500)]
        [TestCase("BIG_LOAN", 240000)]
        public void Borrowing_BooksExactTotal(string planId, int expectedTotal)
        {
            Assert.IsTrue(finance.TryTakeLoan(planId));
            Assert.AreEqual(expectedTotal, finance.OutstandingLoanDebt);
            Assert.IsTrue(finance.TryGetLoanPlanTerms(planId, out CityFinanceSystem.LoanPlanTerms t));
            Assert.AreEqual(t.dailyInstallment, finance.ActiveLoanDailyInstallment);
        }

        [Test]
        public void RoundEight_Terms_Installments()
        {
            // Round 8 Part C terms 20 / 30 / 45 → 550 / 1,917 / 5,334 per day.
            Assert.IsTrue(finance.TryGetLoanPlanTerms("STARTER_LOAN", out CityFinanceSystem.LoanPlanTerms s));
            Assert.IsTrue(finance.TryGetLoanPlanTerms("GROWTH_LOAN", out CityFinanceSystem.LoanPlanTerms g));
            Assert.IsTrue(finance.TryGetLoanPlanTerms("BIG_LOAN", out CityFinanceSystem.LoanPlanTerms b));
            Assert.AreEqual(20, s.termDays);
            Assert.AreEqual(30, g.termDays);
            Assert.AreEqual(45, b.termDays);
            Assert.AreEqual(550, s.dailyInstallment);
            Assert.AreEqual(1917, g.dailyInstallment);
            Assert.AreEqual(5334, b.dailyInstallment);
        }

        private static void ResetInstance(System.Type t)
        {
            PropertyInfo p = t.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo setter = p?.GetSetMethod(true);
            if (setter != null)
            {
                setter.Invoke(null, new object[] { null });
                return;
            }

            t.GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic)?.SetValue(null, null);
        }
    }
}
