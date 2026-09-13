using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class Am007NightPassiveIncomeRulesTests
    {
        [Test]
        public void NightHour_WithAm007_AppliesOnePointFiveMultiplierToAm007Portion()
        {
            int result = Am007NightPassiveIncomeRules.ApplyNightMultiplierToScaledIncome(
                scaledDailyIncome: 200,
                am007PassiveBase: 100f,
                delinquencyPenalty: 1f,
                cityMultiplier: 1f,
                hour: 20,
                hasAm007Active: true);

            Assert.AreEqual(250, result);
        }

        [Test]
        public void DayHour_WithAm007_KeepsScaledIncomeUnchanged()
        {
            int result = Am007NightPassiveIncomeRules.ApplyNightMultiplierToScaledIncome(
                scaledDailyIncome: 200,
                am007PassiveBase: 100f,
                delinquencyPenalty: 1f,
                cityMultiplier: 1f,
                hour: 12,
                hasAm007Active: true);

            Assert.AreEqual(200, result);
        }

        [Test]
        public void NightHour_WithoutAm007_KeepsScaledIncomeUnchanged()
        {
            int result = Am007NightPassiveIncomeRules.ApplyNightMultiplierToScaledIncome(
                scaledDailyIncome: 200,
                am007PassiveBase: 100f,
                delinquencyPenalty: 1f,
                cityMultiplier: 1f,
                hour: 21,
                hasAm007Active: false);

            Assert.AreEqual(200, result);
        }

        [Test]
        public void NightWindow_IncludesSixPmThroughElevenPm()
        {
            Assert.IsFalse(Am007NightIncomeWindowRules.IsNightTheatreHour(17));
            Assert.IsTrue(Am007NightIncomeWindowRules.IsNightTheatreHour(18));
            Assert.IsTrue(Am007NightIncomeWindowRules.IsNightTheatreHour(23));
            Assert.IsFalse(Am007NightIncomeWindowRules.IsNightTheatreHour(0));
        }

        [Test]
        public void HourTickDedup_BlocksSameHourSameDayTwice()
        {
            Am007NightIncomeHourTickDedupRules.ResetForTests();
            Assert.IsTrue(Am007NightIncomeHourTickDedupRules.ShouldProcessHour(20, 5));
            Assert.IsFalse(Am007NightIncomeHourTickDedupRules.ShouldProcessHour(20, 5));
            Assert.IsTrue(Am007NightIncomeHourTickDedupRules.ShouldProcessHour(21, 5));
        }
    }
}
