using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class Am009FamilyVisitorSpendingRulesTests
    {
        [Test]
        public void WithAm009_AppliesOnePointThreeMultiplierToBaseSpending()
        {
            int result = Am009FamilyVisitorSpendingRules.ApplyFamilyVisitorMultiplier(1000, hasAm009: true);
            Assert.AreEqual(1300, result);
        }

        [Test]
        public void WithoutAm009_KeepsBaseSpendingUnchanged()
        {
            int result = Am009FamilyVisitorSpendingRules.ApplyFamilyVisitorMultiplier(1000, hasAm009: false);
            Assert.AreEqual(1000, result);
        }

        [Test]
        public void WithAm009_BonusIsThirtyPercentOfBase()
        {
            int bonus = Am009FamilyVisitorSpendingRules.ComputeFamilyTourismBonus(500, hasAm009: true);
            Assert.AreEqual(150, bonus);
        }

        [Test]
        public void WithoutAm009_BonusIsZero()
        {
            int bonus = Am009FamilyVisitorSpendingRules.ComputeFamilyTourismBonus(500, hasAm009: false);
            Assert.AreEqual(0, bonus);
        }

        [Test]
        public void Dedup_AllowsRetrySameDayUntilBonusApplied()
        {
            Am009FamilyVisitorDailyApplyDedupRules.ResetForTests();
            Assert.IsTrue(Am009FamilyVisitorDailyApplyDedupRules.CanApplyForDay(5));
            Assert.IsTrue(Am009FamilyVisitorDailyApplyDedupRules.CanApplyForDay(5));
            Am009FamilyVisitorDailyApplyDedupRules.MarkAppliedForDay(5);
            Assert.IsFalse(Am009FamilyVisitorDailyApplyDedupRules.CanApplyForDay(5));
        }

        [Test]
        public void BaseSpending_WithHappiness40_MatchesDashboardVisitorFormula()
        {
            Assert.AreEqual(60, Am009FamilyVisitorSpendingRules.EstimateDayVisitors(40));
            int baseSpending = Am009FamilyVisitorSpendingRules.ComputeBaseDailySpending(
                happinessPercent: 40,
                tourismMultiplier: 1f);
            Assert.AreEqual(300, baseSpending);
            Assert.AreEqual(90, Am009FamilyVisitorSpendingRules.ComputeFamilyTourismBonus(baseSpending, hasAm009: true));
        }
    }
}
