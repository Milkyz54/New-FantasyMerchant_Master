using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C — center-screen 3s popup for synergy stat bonus on activate.</summary>
    public static class SynergyNotificationBonusToastBridge
    {
        public static void TryShow(BuildingSynergyActiveEntry entry)
        {
            string line = SynergyNotificationBonusFormatRules.FormatShortLine(entry?.Pair);
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            ToastQueueManager.Enqueue(
                ToastQueuePriority.P2_Medium,
                line,
                ToastQueuePlacement.ScreenCenter,
                ToastQueueStyle.Success,
                SynergyNotificationUiRules.ActivateDurationSeconds);
        }
    }
}
