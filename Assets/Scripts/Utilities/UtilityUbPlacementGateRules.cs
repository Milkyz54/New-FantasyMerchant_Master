namespace FantasyMerchant.Utilities
{
    /// <summary>§U4-16 — UT003/UT004 require §U-A (UT001+UT002 built) before placement.</summary>
    public static class UtilityUbPlacementGateRules
    {
        public static bool TryGetPlacementBlockReason(string utilityBuildingCode, out string reason)
        {
            reason = string.Empty;
            if (!UtilityUbServicesRuntimeBridge.IsUbBuildingCode(utilityBuildingCode))
            {
                return false;
            }

            if (UtilityBlueprintRegistry.IsUaPhaseComplete())
            {
                return false;
            }

            reason = "Build Power Station and Waste Center first.";
            return true;
        }
    }
}
