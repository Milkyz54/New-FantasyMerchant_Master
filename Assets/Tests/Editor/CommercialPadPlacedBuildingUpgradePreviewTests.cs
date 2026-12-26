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
            Assert.IsTrue(preview.Contains("Becomes: " + BuildingDataCatalog.GetBuildingDisplayName("SV004")));
            Assert.IsFalse(preview.Contains("SV004"), "The player knows the building by its name.");
            Assert.IsTrue(preview.Contains("800G"));
        }
    }
}
