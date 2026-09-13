namespace FantasyMerchant.Utilities
{
    /// <summary>Snap utility markers before Sleep advances the day (while visuals still exist).</summary>
    public static class UtilityPlacedBuildingSleepCaptureBridge
    {
        public static void CaptureBeforeSleepProcessing()
        {
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
        }
    }
}
