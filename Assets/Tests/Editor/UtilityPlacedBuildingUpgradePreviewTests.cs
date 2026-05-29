using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilityPlacedBuildingUpgradePreviewTests
    {
        [Test]
        public void FormatNextTierPreview_UT003_Tier1_ShowsTier2BulletsAndCost()
        {
            UtilityService service = UtilityUbServicesRuntimeBridge.GetService("UT003");
            service.SetTierForTesting(1);

            string preview = UtilityPlacedBuildingUpgradePreviewBridge.FormatNextTierPreview(service);

            Assert.IsTrue(preview.Contains("If you upgrade"));
            Assert.IsTrue(preview.Contains("Farm yield x1.1"));
            Assert.IsTrue(preview.Contains("Cost: 7,000G") || preview.Contains("Cost: 7000G"));
        }

        [Test]
        public void AppendToPlacedBody_PreservesBaseText()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityService service = manager.GetServiceByBuildingCode("UT001");
            service.SetTierForTesting(1);
            string merged = UtilityPlacedBuildingUpgradePreviewBridge.AppendToPlacedBody("Tier 1 — Small Station", service);

            Assert.IsTrue(merged.StartsWith("Tier 1"));
            Assert.IsTrue(merged.Contains("If you upgrade"));
        }
    }
}
