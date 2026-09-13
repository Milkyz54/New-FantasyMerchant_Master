using System.Text;
using FantasyMerchant.UI;

namespace FantasyMerchant.Utilities
{
    /// <summary>Upgrade panel body: blueprint details + live tier state (§U3/U5).</summary>
    public static class UtilityPlacedBuildingPanelBodyBridge
    {
        public static string Format(UtilityService service, string buildingCode)
        {
            if (service != null && service.IsBuilt)
            {
                return UtilityPlacedBuildingUpgradePreviewBridge.AppendToPlacedBody(
                    UtilityServicePanelRules.FormatPlacedBuildingStatus(service),
                    service);
            }

            if (service == null)
            {
                return UtilityBlueprintInfoCatalog.BuildInfoPanelBody(buildingCode);
            }

            return UtilityServicePanelRules.FormatPanelBody(service);
        }
    }
}
