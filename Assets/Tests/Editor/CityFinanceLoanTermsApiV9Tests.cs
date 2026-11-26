using System.Globalization;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 R7 Q26 — loan numbers the player sees come from CityFinanceSystem.TryGetLoanPlanTerms and match what
    /// TryTakeLoan actually books. Fails if LoanPlan fields are renamed or the borrow formula drifts from the API.
    /// </summary>
    public class CityFinanceLoanTermsApiV9Tests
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
            finance.Initialize(ledger, null, null); // loads Resources/Data/LoanPlans.csv
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(financeGo);
            Object.DestroyImmediate(ledgerGo);
            ResetInstance(typeof(LedgerSystem));
        }

        [TestCase("STARTER_LOAN")]
        [TestCase("GROWTH_LOAN")]
        [TestCase("BIG_LOAN")]
        public void Terms_MatchCsvRow(string planId)
        {
            Assert.IsTrue(ReadCsvRow(planId, out int principal, out float interest, out int term, out float miss), "row in LoanPlans.csv");
            Assert.IsTrue(finance.TryGetLoanPlanTerms(planId, out CityFinanceSystem.LoanPlanTerms t));

            Assert.AreEqual(principal, t.principal);
            Assert.AreEqual(interest, t.interestRate, 1e-6f);
            Assert.AreEqual(term, t.termDays);
            Assert.AreEqual(miss, t.missPenaltyRate, 1e-6f);
        }

        [TestCase("STARTER_LOAN")]
        [TestCase("GROWTH_LOAN")]
        [TestCase("BIG_LOAN")]
        public void Terms_EqualWhatBorrowingBooks(string planId)
        {
            Assert.IsTrue(finance.TryGetLoanPlanTerms(planId, out CityFinanceSystem.LoanPlanTerms t));
            int goldBefore = ledger.Gold;

            Assert.IsTrue(finance.TryTakeLoan(planId));

            Assert.AreEqual(t.principal, ledger.Gold - goldBefore, "disbursed principal");
            Assert.AreEqual(t.totalRepayment, finance.OutstandingLoanDebt, "total repay shown = debt booked");
            Assert.AreEqual(t.dailyInstallment, finance.ActiveLoanDailyInstallment, "G/day shown = installment booked");
        }

        [Test]
        public void Starter_And_Growth_PinnedNumbers()
        {
            // Pinned against the CSV at the time of R7 (10,000 @ 7 days / 50,000 @ 10 days). If LoanPlans.csv is retuned
            // (e.g. Round 8 terms 20/30/45) these pins are skipped — the row/borrow tests above stay valid.
            Assume.That(ReadCsvRow("STARTER_LOAN", out int p, out _, out int st, out _) && p == 10000 && st == 7);
            Assume.That(ReadCsvRow("GROWTH_LOAN", out int gp, out _, out int gt, out _) && gp == 50000 && gt == 10);
            Assert.IsTrue(finance.TryGetLoanPlanTerms("STARTER_LOAN", out CityFinanceSystem.LoanPlanTerms s));
            Assert.AreEqual(11000, s.totalRepayment);
            Assert.AreEqual(1572, s.dailyInstallment);
            Assert.AreEqual(158, s.missPenaltyPerInstallment);

            Assert.IsTrue(finance.TryGetLoanPlanTerms("GROWTH_LOAN", out CityFinanceSystem.LoanPlanTerms g));
            Assert.AreEqual(57500, g.totalRepayment);
            Assert.AreEqual(5750, g.dailyInstallment);
            Assert.AreEqual(690, g.missPenaltyPerInstallment);
        }

        [Test]
        public void UnknownPlan_ReturnsFalse()
        {
            Assert.IsFalse(finance.TryGetLoanPlanTerms("NOPE", out _));
            Assert.IsFalse(finance.TryGetLoanPlanTerms("", out _));
        }

        [Test]
        public void ReadBridge_Principal_IsRealPlan_NotFallback()
        {
            Assert.IsTrue(ReadCsvRow("GROWTH_LOAN", out int growth, out _, out _, out _));
            Assert.AreEqual(growth, LoanSharkLoanPlanReadBridge.TryGetPrincipal(finance, "GROWTH_LOAN", fallback: -1));
            Assert.AreEqual(-1, LoanSharkLoanPlanReadBridge.TryGetPrincipal(null, "GROWTH_LOAN", fallback: -1));
            Assert.AreEqual(-1, LoanSharkLoanPlanReadBridge.TryGetPrincipal(finance, "NOPE", fallback: -1));
        }

        [Test]
        public void OfferText_UsesApiNumbers()
        {
            Assert.IsTrue(finance.TryGetLoanPlanTerms("STARTER_LOAN", out CityFinanceSystem.LoanPlanTerms t));
            string offer = LoanInfoDisplayRules.FormatOffer(t);

            StringAssert.Contains($"Total repay {t.totalRepayment:N0} G", offer);
            StringAssert.Contains($"{t.dailyInstallment:N0} G/day for {t.termDays} days", offer);
            StringAssert.Contains($"+{t.missPenaltyPerInstallment:N0} G debt", offer);
            StringAssert.Contains($"Overdue > {LoanDelinquencyActionRules.SabotageThresholdDays} days", offer);
        }

        [Test]
        public void LoanPlanFields_StillExist()
        {
            System.Type plan = typeof(CityFinanceSystem).GetNestedType("LoanPlan", BindingFlags.NonPublic);
            Assert.IsNotNull(plan, "CityFinanceSystem.LoanPlan renamed?");
            foreach (string f in new[] { "planId", "principal", "interestRate", "termDays", "missPenaltyRate" })
            {
                Assert.IsNotNull(plan.GetField(f, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic), f);
            }
        }

        private static bool ReadCsvRow(string planId, out int principal, out float interest, out int term, out float miss)
        {
            principal = 0; interest = 0f; term = 0; miss = 0f;
            TextAsset csv = Resources.Load<TextAsset>("Data/LoanPlans");
            if (csv == null)
            {
                return false;
            }

            foreach (string raw in csv.text.Split('\n'))
            {
                string[] c = raw.Trim().Split(',');
                if (c.Length < 5 || c[0].Trim() != planId)
                {
                    continue;
                }

                principal = int.Parse(c[1].Trim(), CultureInfo.InvariantCulture);
                interest = float.Parse(c[2].Trim(), CultureInfo.InvariantCulture);
                term = int.Parse(c[3].Trim(), CultureInfo.InvariantCulture);
                miss = float.Parse(c[4].Trim(), CultureInfo.InvariantCulture);
                return true;
            }

            return false;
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
