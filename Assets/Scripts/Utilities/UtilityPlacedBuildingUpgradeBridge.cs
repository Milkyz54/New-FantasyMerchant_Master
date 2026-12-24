namespace FantasyMerchant.Utilities
{
    /// <summary>Opens upgrade panel when clicking a placed utility marker (§U5 runtime).</summary>
    public static class UtilityPlacedBuildingUpgradeBridge
    {
        public static bool TryOpenUpgradePanel(string buildingCode, UnityEngine.GameObject markerRoot = null)
        {
            if (string.IsNullOrWhiteSpace(buildingCode)
                || !UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingCode))
            {
                return false;
            }

            string code = buildingCode.Trim();
            if (!UtilityBlueprintRegistry.IsBuilt(code))
            {
                UtilityBlueprintRegistry.MarkBuilt(code);
            }

            UtilityTooltip.EnsureInstance().HideImmediate();
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityService service = manager != null ? manager.GetServiceByBuildingCode(code) : null;
            service ??= UtilityUbServicesRuntimeBridge.GetService(code);
            if (service == null)
            {
                return false;
            }

            if (service.Tier < 1)
            {
                service.SetTierForTesting(1);
            }

            UtilityServicePanel.EnsureInstance().OpenPlacedBuilding(service, code, markerRoot);
            UtilityServicePanel.KeepNear(markerRoot != null ? markerRoot.transform : null);
            return true;
        }
    }
}
