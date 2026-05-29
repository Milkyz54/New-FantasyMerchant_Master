using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CommercialPadPlacedBuildingUpgradePreviewTests
    {
        [Test]
        public void FormatUpgradePreview_SV003_ShowsNextBuildingAndCost()
        {
            BuildingDataCatalog.EnsureLoaded();
            string preview = CommercialPadPlacedBuildingUpgradePreviewBridge.FormatUpgradePreview("SV003");

            Assert.IsTrue(preview.Contains("If you upgrade"));
            Assert.IsTrue(preview.Contains("SV004"));
            Assert.IsTrue(preview.Contains("800G"));
        }
    }
}
