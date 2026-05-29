using FantasyMerchant.Hero;
using FantasyMerchant.NPC;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeBossHeartGachaRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void RollHeroUnlockSuccess_UsesThirtyPercentThreshold()
        {
            Assert.IsTrue(ZincraeBossHeartGachaRules.RollHeroUnlockSuccess(0.29f));
            Assert.IsFalse(ZincraeBossHeartGachaRules.RollHeroUnlockSuccess(0.3f));
        }

        [Test]
        public void GetMaxRollsPerVisit_IsThree()
        {
            Assert.AreEqual(3, ZincraeBossHeartGachaRules.GetMaxRollsPerVisit());
        }
    }
}
