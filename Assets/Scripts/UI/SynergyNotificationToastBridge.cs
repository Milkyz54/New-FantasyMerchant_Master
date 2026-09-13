using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C — synergy toasts via ToastQueueManager (P3-A).</summary>
    public static class SynergyNotificationToastBridge
    {
        public static void ShowActivated(BuildingSynergyActiveEntry entry)
        {
            string message = SynergyNotificationUiRules.BuildActivateMessage(entry);
            ToastQueueManager.Enqueue(
                ToastQueuePriority.P2_Medium,
                message,
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Success,
                SynergyNotificationUiRules.ActivateDurationSeconds);
        }

        public static void ShowDeactivated(
            BuildingSynergyActiveEntry entry,
            BuildingSynergyDeactivateReason reason)
        {
            string message = SynergyNotificationUiRules.BuildDeactivateMessage(entry, reason);
            ToastQueueManager.Enqueue(
                ToastQueuePriority.P2_Medium,
                message,
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Failure,
                SynergyNotificationUiRules.DeactivateDurationSeconds);
        }
    }
}
