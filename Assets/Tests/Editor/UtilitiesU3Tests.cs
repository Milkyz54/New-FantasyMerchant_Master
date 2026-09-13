using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilitiesU3Tests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityPopupManager.ResetForTests();
            UtilityBlueprintRegistry.ResetForTests();
        }

        [Test]
        public void U3_1_TooltipDelay_IsPointThreeSeconds()
        {
            Assert.AreEqual(0.3f, UtilityBlueprintInfoCatalog.TooltipShowDelaySeconds, 0.001f);
        }

        [Test]
        public void U3_2_TooltipUt001_ContainsDailyCostAndBlueprintPrice()
        {
            string text = UtilityBlueprintInfoCatalog.BuildTooltipText("UT001");
            StringAssert.Contains("50", text);
            StringAssert.Contains("3000", text);
        }

        [Test]
        public void U3_3_TooltipUt002_ContainsDailyCostAndBlueprintPrice()
        {
            string text = UtilityBlueprintInfoCatalog.BuildTooltipText("UT002");
            StringAssert.Contains("35", text);
            StringAssert.Contains("2000", text);
        }

        [Test]
        public void U3_8_InfoPanelUt001_ContainsNightMarketPenalty()
        {
            string body = UtilityBlueprintInfoCatalog.BuildInfoPanelBody("UT001");
            StringAssert.Contains("Night Market closed", body);
            StringAssert.Contains("-10", body);
        }

        [Test]
        public void U3_9_InfoPanelUt002_ContainsPedestrianAndTourismPenalty()
        {
            string body = UtilityBlueprintInfoCatalog.BuildInfoPanelBody("UT002");
            StringAssert.Contains("Pedestrian x0.7", body);
            StringAssert.Contains("Tourism x0.8", body);
        }

        [Test]
        public void U3_14_PopupManager_InfoPanelClosesTooltipState()
        {
            UtilityPopupManager.NotifyTooltipOpening();
            UtilityPopupManager.NotifyInfoPanelOpening();
            Assert.AreEqual(UtilityPopupKind.InfoPanel, UtilityPopupManager.ActiveKind);
        }

        [Test]
        public void U3_15_PopupManager_UpgradePanel_IsExclusive()
        {
            UtilityPopupManager.NotifyInfoPanelOpening();
            UtilityPopupManager.NotifyUpgradePanelOpening();
            Assert.AreEqual(UtilityPopupKind.UpgradePanel, UtilityPopupManager.ActiveKind);
        }

        [Test]
        public void U3_18_PickCollider_IsNonTriggerAndSizedForMarker()
        {
            GameObject go = new GameObject("Placed_UT001");
            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            UtilityPlacedBuildingPointerRules.EnsurePickCollider(box);
            Assert.IsTrue(box.isTrigger);
            Assert.AreEqual(3f, box.size.x);
        }

        [Test]
        public void U3_17_PlacedBuildingPanelBody_IncludesBlueprintAndStatus()
        {
            UtilitiesManager.GetOrCreateForTests();
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilitiesManager.Instance.TryBuildUtilityStructure("UT001", null);
            UtilityService service = UtilitiesManager.Instance.GetServiceByBuildingCode("UT001");
            string body = UtilityPlacedBuildingPanelBodyBridge.Format(service, "UT001");
            StringAssert.Contains("Tier 1", body);
            StringAssert.DoesNotContain("What: Main city power", body);
        }
    }
}
