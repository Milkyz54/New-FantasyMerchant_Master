using System.IO;
using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2 — daily BuildingDB income is <c>incomePerDay × tier × happiness × service ×
    /// delinquency</c>, each applied once.
    ///
    /// <para>The multipliers were absent until 2026-12-04: the player's own buildings paid a flat
    /// rate, so raising the city tier or keeping the town happy changed nothing about them. These
    /// tests pin both the arithmetic and, just as importantly, that an unwired scene still pays
    /// exactly what it paid before.</para>
    /// </summary>
    public class BuildingDbIncomeMultiplierV9Tests
    {
        /// <summary>RS003, the largest earner in BuildingDB and the one a tuning error would show on first.</summary>
        private const int Rs003 = 1800;

        [Test]
        public void WithNothingWired_EveryFactorIsOne_AndIncomeIsUnchanged()
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(1f, 1f, 1f, 1f);

            Assert.AreEqual(1f, combined, 0.0001f);
            Assert.AreEqual(Rs003, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined),
                "A scene with no city systems must pay what it paid before §9.2 was wired, not less.");
            Assert.AreEqual(81, BuildingDbIncomeMultiplierRules.ApplyTo(81, combined),
                "AM007's flat daily 81 must survive untouched when nothing modifies it.");
        }

        /// <summary>
        /// The realistic best case: city buffs at tier 3, a happy town and a tier-3 water service on a
        /// residential building. It must stay comfortably inside the range §16.3 measures against.
        /// </summary>
        [Test]
        public void TheRealisticBestCase_IsAModestLift_NotAnExplosion()
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(1.8f, 1.1f, 1.1f, 1f);

            Assert.Less(combined, 2.3f, "A fully upgraded city should improve income, not multiply it beyond recognition.");
            Assert.Greater(combined, 2.1f);
            Assert.AreEqual(3920, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined));
        }

        [Test]
        public void EachFactorIsAppliedExactlyOnce()
        {
            // 1.2 x 1.1 x 1.05 x 0.9 = 1.2474
            float combined = BuildingDbIncomeMultiplierRules.Combine(1.2f, 1.1f, 1.05f, 0.9f);

            Assert.AreEqual(1.2474f, combined, 0.0001f);
            Assert.AreEqual(125, BuildingDbIncomeMultiplierRules.ApplyTo(100, combined));
        }

        /// <summary>
        /// §9.2's happiness bands come from BuildingRules.json. These are the values the plan prints,
        /// so a change to that file is a decision rather than a drift.
        /// </summary>
        [TestCase(1.1f, 1980, TestName = "Happy town lifts RS003 to 1980")]
        [TestCase(1.0f, 1800, TestName = "Neutral town leaves RS003 alone")]
        [TestCase(0.9f, 1620, TestName = "Unhappy town drops RS003 to 1620")]
        public void TheHappinessBands_MoveIncomeByThePublishedAmounts(float happiness, int expected)
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(1f, happiness, 1f, 1f);
            Assert.AreEqual(expected, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined));
        }

        /// <summary>
        /// Ten days delinquent zeroes the penalty multiplier. That is harsh, and it is deliberate -
        /// the CSV passive path has always done it, so this path doing something gentler would mean
        /// two kinds of debt in one game.
        /// </summary>
        [Test]
        public void TenDaysDelinquent_StopsBuildingIncomeEntirely()
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(1.8f, 1.1f, 1.1f, 0f);

            Assert.AreEqual(0f, combined, 0.0001f);
            Assert.AreEqual(0, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined),
                "A fully upgraded city must not out-earn a ten-day debt.");
        }

        [Test]
        public void PartialDelinquency_ScalesRatherThanCliffs()
        {
            // GetDelinquencyPenaltyMultiplier is 1 - days x 0.1
            Assert.AreEqual(1620, BuildingDbIncomeMultiplierRules.ApplyTo(
                Rs003, BuildingDbIncomeMultiplierRules.Combine(1f, 1f, 1f, 0.9f)), "one day overdue");
            Assert.AreEqual(900, BuildingDbIncomeMultiplierRules.ApplyTo(
                Rs003, BuildingDbIncomeMultiplierRules.Combine(1f, 1f, 1f, 0.5f)), "five days overdue");
        }

        [Test]
        public void TheWaterServiceTouchesResidentialOnly()
        {
            Assert.AreEqual(1.1f, BuildingDbIncomeMultiplierRules.ResolveServiceFactor("Residential", 1.1f), 0.0001f);
            Assert.AreEqual(1f, BuildingDbIncomeMultiplierRules.ResolveServiceFactor("Amusement", 1.1f), 0.0001f,
                "AM007 must not be scaled by a residential water service.");
            Assert.AreEqual(1f, BuildingDbIncomeMultiplierRules.ResolveServiceFactor("Economic", 1.1f), 0.0001f);
            Assert.AreEqual(1f, BuildingDbIncomeMultiplierRules.ResolveServiceFactor(null, 1.1f), 0.0001f);
        }

        [Test]
        public void TheCategoryMatchIsNotCaseSensitive()
        {
            Assert.IsTrue(BuildingDbIncomeMultiplierRules.IsResidential("residential"));
            Assert.IsTrue(BuildingDbIncomeMultiplierRules.IsResidential("RESIDENTIAL"));
            Assert.IsFalse(BuildingDbIncomeMultiplierRules.IsResidential("Residences"));
        }

        /// <summary>
        /// A mis-typed CSV value must not multiply the economy out of the band §16.3 measures. The cap
        /// is the difference between a bad tuning row and an unplayable save.
        /// </summary>
        [Test]
        public void ARunawayMultiplier_IsHeldAtTheCap()
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(100f, 100f, 1f, 1f);

            Assert.AreEqual(BuildingDbIncomeMultiplierRules.MaxCombined, combined, 0.0001f);
            Assert.AreEqual(Rs003 * 4, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined));
        }

        [Test]
        public void AMissingOrNonsenseFactor_ReadsAsNoEffect_NotAsZeroIncome()
        {
            float combined = BuildingDbIncomeMultiplierRules.Combine(float.NaN, -5f, float.PositiveInfinity, 1f);

            Assert.AreEqual(1f, combined, 0.0001f);
            Assert.AreEqual(Rs003, BuildingDbIncomeMultiplierRules.ApplyTo(Rs003, combined),
                "A broken reading must never be the reason a player earns nothing for a day.");
        }

        [Test]
        public void BuildingsThatEarnNothing_StayAtNothing()
        {
            Assert.AreEqual(0, BuildingDbIncomeMultiplierRules.ApplyTo(0, 2f));
            Assert.AreEqual(0, BuildingDbIncomeMultiplierRules.ApplyTo(-10, 2f));
        }

        /// <summary>
        /// The factors are gathered in PassiveIncomeSystem from systems that already compute them.
        /// If one is ever swapped for a locally invented number, this is where it shows.
        /// </summary>
        [Test]
        public void EveryFactorIsReadFromTheSystemThatOwnsIt()
        {
            string src = File.ReadAllText("Assets/Scripts/City/PassiveIncomeSystem.cs");

            StringAssert.Contains("cityBuildingSystem.GetPassiveIncomeMultiplier()", src, "tier");
            StringAssert.Contains("CityScoreManager.Instance.GetPassiveIncomeMultiplier()", src, "happiness");
            StringAssert.Contains("UtilityUbServicesAccessBridge.GetResidentialRevenueMultiplier()", src, "service");
            StringAssert.Contains("cityBuildingSystem.GetDelinquencyPenaltyMultiplier()", src, "delinquency");
        }

        /// <summary>
        /// The CSV passive path scales residential income by the same water multiplier. The two paths
        /// pay different buildings, so they stay separate - but they must not disagree about what the
        /// water service does.
        /// </summary>
        [Test]
        public void BothIncomePaths_AgreeOnWhatTheWaterServiceDoes()
        {
            string csvPath = File.ReadAllText("Assets/Scripts/City/CityPassiveIncomeUtilityWaterBridge.cs");

            StringAssert.Contains("GetResidentialRevenueMultiplier()", csvPath);
            StringAssert.Contains("residentialBase", csvPath,
                "The CSV path applies water to residential income only; the BuildingDB path matches it.");
        }
    }
}
