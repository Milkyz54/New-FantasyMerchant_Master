using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Walking to a plot and pressing E is the path the game actually runs, and it charged no
    /// stamina at all: StaminaCost.csv's Plant / Water / Harvest rows only ever reached FarmPanel,
    /// which nothing opens.
    /// </summary>
    public class ActiveFarmStaminaV9Tests
    {
        [Test]
        public void TableCost_IsUsedWhenPresent()
        {
            Assert.AreEqual(1f, ActiveFarmStaminaRules.ResolveCost(1f, 1f, 1f), 0.0001f);
            Assert.AreEqual(3f, ActiveFarmStaminaRules.ResolveCost(3f, 1f, 1f), 0.0001f);
        }

        [Test]
        public void MissingTableRow_FallsBackToOne_LikeFarmSystem()
        {
            Assert.AreEqual(ActiveFarmStaminaRules.FallbackCost,
                ActiveFarmStaminaRules.ResolveCost(0f, 1f, 1f), 0.0001f);
            Assert.AreEqual(ActiveFarmStaminaRules.FallbackCost,
                ActiveFarmStaminaRules.ResolveCost(-5f, 1f, 1f), 0.0001f);
        }

        [Test]
        public void HeroTraitAndWeather_BothApply()
        {
            // storm outdoors is x1.20 (C07 §20.6), a hero trait that halves resource cost is x0.5
            Assert.AreEqual(1.2f, ActiveFarmStaminaRules.ResolveCost(1f, 1f, 1.2f), 0.0001f);
            Assert.AreEqual(0.5f, ActiveFarmStaminaRules.ResolveCost(1f, 0.5f, 1f), 0.0001f);
            Assert.AreEqual(0.6f, ActiveFarmStaminaRules.ResolveCost(1f, 0.5f, 1.2f), 0.0001f);
        }

        [Test]
        public void CostNeverGoesNegative()
        {
            Assert.AreEqual(0f, ActiveFarmStaminaRules.ResolveCost(1f, -2f, 1f), 0.0001f);
            Assert.AreEqual(0f, ActiveFarmStaminaRules.ResolveCost(1f, 1f, -1f), 0.0001f);
        }

        [Test]
        public void ActionNames_MatchTheCsvSpelling()
        {
            // StaminaCost.csv rows are Plant, Water, Harvest - a typo here means a silent 1.0 fallback
            Assert.AreEqual("Plant", ActiveFarmStaminaRules.Plant);
            Assert.AreEqual("Water", ActiveFarmStaminaRules.Water);
            Assert.AreEqual("Harvest", ActiveFarmStaminaRules.Harvest);
        }
    }
}
