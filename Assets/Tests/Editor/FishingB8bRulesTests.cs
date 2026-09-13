using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Fishing;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingLakeCatchIdRulesTests
    {
        [Test]
        public void MapLakeRoll_MapsToFe2CatchIds()
        {
            Assert.AreEqual(FarmCatchFishItemRules.CommonFishId,
                FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_red"));
            Assert.AreEqual(FarmCatchFishItemRules.RareFishId,
                FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_gold"));
            Assert.AreEqual(FarmCatchFishItemRules.LegendaryFishId,
                FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_dragon"));
        }

        [Test]
        public void MapLakeRoll_PassthroughExistingCatchFishId()
        {
            Assert.AreEqual(FarmCatchFishItemRules.CommonFishId,
                FishingLakeCatchIdRules.MapLakeRollToFarmCatchId(FarmCatchFishItemRules.CommonFishId));
        }
    }

    public sealed class FishingSpotWinterHintRulesTests
    {
        [Test]
        public void IsFrozenInWinter_CommonZoneOnly()
        {
            Assert.IsTrue(FishingSpotWinterHintRules.IsFrozenInWinter(FishRarity.Common, SeasonType.Winter));
            Assert.IsFalse(FishingSpotWinterHintRules.IsFrozenInWinter(FishRarity.Rare, SeasonType.Winter));
            Assert.IsFalse(FishingSpotWinterHintRules.IsFrozenInWinter(FishRarity.Common, SeasonType.Summer));
        }

        [Test]
        public void ResolveCastHintLabel_FrozenInWinter()
        {
            StringAssert.Contains("frozen",
                FishingSpotWinterHintRules.ResolveCastHintLabel(FishRarity.Common, SeasonType.Winter));
            Assert.AreEqual(FishingSpotWinterHintRules.CastHintEn,
                FishingSpotWinterHintRules.ResolveCastHintLabel(FishRarity.Rare, SeasonType.Winter));
        }
    }
}
