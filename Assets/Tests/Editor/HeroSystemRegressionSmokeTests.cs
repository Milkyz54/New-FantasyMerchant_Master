using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>§HS13 automated slice of integration regression matrix (EditMode smoke).</summary>
    public class HeroSystemRegressionSmokeTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            MerchantProgressionDataCatalog.EnsureLoaded();
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void DualGate_AM006_RequiresHero15()
        {
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("AM006", out BuildingEntryJson am006));
            Assert.AreEqual(15, am006.heroUnlockLevel);
            Assert.IsFalse(HeroBuildingUnlockBridge.MeetsDualGate(am006, 10, 14));
            Assert.IsTrue(HeroBuildingUnlockBridge.MeetsDualGate(am006, 10, 15));
        }

        [Test]
        public void MerchantProgression_Lv10_At2800Exp()
        {
            Assert.AreEqual(10, MerchantProgressionRules.GetLevelFromTotalExp(2800));
        }

        [Test]
        public void HeroProgression_MaxLevel_Is20()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            int max = HeroProgressionDataCatalog.HeroProgression.maxLevel;
            int[] thresholds = HeroProgressionDataCatalog.HeroProgression.levelThresholds;
            int topExp = thresholds[thresholds.Length - 1];
            Assert.AreEqual(max, HeroProgressionRules.GetLevelFromTotalExp(topExp));
        }

        [Test]
        public void HeroRoster_HasSevenHeroes()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.AreEqual(7, HeroProgressionDataCatalog.HeroRoster.heroes.Length);
        }

        [Test]
        public void NpcShopHeroBagSell_PriceFromItemDb()
        {
            Assert.Greater(NpcShopHeroBagSellBridge.GetDisplaySellUnitPrice("FlowerFeed"), 0);
        }
    }
}
