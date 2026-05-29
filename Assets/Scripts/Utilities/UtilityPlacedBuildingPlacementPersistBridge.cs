namespace FantasyMerchant.Utilities
{
    /// <summary>Persists utility markers immediately after a successful pad placement (before scene unload).</summary>
    public static class UtilityPlacedBuildingPlacementPersistBridge
    {
        public static void NotifyPlaced(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId)
                || !UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId))
            {
                return;
            }

            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
        }
    }
}
