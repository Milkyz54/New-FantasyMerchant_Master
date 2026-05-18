using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SeasonalPriceRulesTests
    {
        [Test]
        public void Tomato_Summer_IsTenPercentDiscount()
        {
            Assert.AreEqual(0.9f, SeasonalPriceRules.GetMultiplier("Tomato", SeasonType.Summer));
            Assert.AreEqual(45, SeasonalPriceRules.ApplyToBasePrice("Tomato", 50, SeasonType.Summer));
        }

        [Test]
        public void Cucumber_Rainy_IsTenPercentDiscount()
        {
            Assert.AreEqual(0.9f, SeasonalPriceRules.GetMultiplier("Cucumber", SeasonType.Rainy));
            Assert.AreEqual(36, SeasonalPriceRules.ApplyToBasePrice("Cucumber", 40, SeasonType.Rainy));
        }

        [Test]
        public void Apple_Winter_IsFifteenPercentPremium()
        {
            Assert.AreEqual(1.15f, SeasonalPriceRules.GetMultiplier("Apple", SeasonType.Winter));
            Assert.AreEqual(40, SeasonalPriceRules.ApplyToBasePrice("Apple", 35, SeasonType.Winter));
        }

        [Test]
        public void FishMeat_Winter_IsThirtyPercentPremium()
        {
            Assert.AreEqual(1.3f, SeasonalPriceRules.GetMultiplier("FishMeat", SeasonType.Winter));
            Assert.AreEqual(117, SeasonalPriceRules.ApplyToBasePrice("FishMeat", 90, SeasonType.Winter));
        }

        [Test]
        public void UnknownItem_ReturnsNeutralMultiplier()
        {
            Assert.AreEqual(1f, SeasonalPriceRules.GetMultiplier("Turnip", SeasonType.Winter));
        }

        [Test]
        public void MagicFruit_AllSeasons_StayFlat()
        {
            Assert.AreEqual(200, SeasonalPriceRules.ApplyToBasePrice("MagicFruit", 200, SeasonType.Summer));
            Assert.AreEqual(200, SeasonalPriceRules.ApplyToBasePrice("MagicFruit", 200, SeasonType.Rainy));
            Assert.AreEqual(200, SeasonalPriceRules.ApplyToBasePrice("MagicFruit", 200, SeasonType.Winter));
        }
    }
}
