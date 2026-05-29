namespace FantasyMerchant.City
{
    /// <summary>Blocks placed-building detail panel on the same LMB click that confirms blueprint placement.</summary>
    public static class PlacedBuildingPanelClickSuppressBridge
    {
        private static int suppressOpenUntilFrame = -1;

        public static void NotifyPlacementConfirmClick()
        {
            suppressOpenUntilFrame = UnityEngine.Time.frameCount;
        }

        public static bool ShouldSuppressPanelOpen()
        {
            return UnityEngine.Time.frameCount <= suppressOpenUntilFrame;
        }
    }
}
