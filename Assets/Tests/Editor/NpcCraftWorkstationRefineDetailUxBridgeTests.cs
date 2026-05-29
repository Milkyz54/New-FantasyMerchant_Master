using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftWorkstationRefineDetailUxBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void BuildRefineHint_RiskTier_IncludesPercent()
        {
            string hint = NpcCraftWorkstationRefineDetailUxBridge.BuildRefineHint("WP-WR01", 5);
            Assert.That(hint, Does.Contain("RISK ZONE"));
            Assert.That(hint, Does.Contain("% success"));
        }

        [Test]
        public void BuildRefineHint_SafeTier_IncludesGuaranteed()
        {
            string hint = NpcCraftWorkstationRefineDetailUxBridge.BuildRefineHint("WP-WR01", 2);
            Assert.That(hint, Does.Contain("Safe zone"));
            Assert.That(hint, Does.Contain("100%"));
        }
    }
}
