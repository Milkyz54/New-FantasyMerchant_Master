namespace FantasyMerchant.UI
{
    /// <summary>Legacy entry — delegates to <see cref="CraftStationResultToastBridge"/> (§WC-B).</summary>
    public static class EquipmentRefineResultToastBridge
    {
        public static void ShowSuccess(string message) =>
            CraftStationResultToastBridge.ShowSuccess(message);

        public static void ShowFailure(string message) =>
            CraftStationResultToastBridge.ShowFailure(message);

        public static void ShowFromUpgradeMessage(string message) =>
            CraftStationResultToastBridge.ShowFromUpgradeMessage(message);
    }
}
