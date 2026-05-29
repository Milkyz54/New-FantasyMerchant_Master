namespace FantasyMerchant.UI
{
    /// <summary>Thin notify hook for crafting-station detail actions (§WC-B).</summary>
    public static class CraftStationResultToastNotifyBridge
    {
        public static void Notify(bool success, string message)
        {
            if (success)
            {
                CraftStationResultToastBridge.ShowSuccess(message);
                return;
            }

            if (ErrorToastBridge.TryShowCraftFailureAsSoftToast(message))
            {
                return;
            }

            CraftStationResultToastBridge.ShowFailure(message);
        }
    }
}
