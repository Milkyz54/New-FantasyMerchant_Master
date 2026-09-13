namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — Kappa spawn moment → world-event toast (called from KappaSpawnSystem).</summary>
    public static class WorldEventNotificationKappaNotifyBridge
    {
        public static void TryShow()
        {
            WorldEventNotification.Show(WorldEventNotificationType.KappaAppearance);
        }
    }
}
