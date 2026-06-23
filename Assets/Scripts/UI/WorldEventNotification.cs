using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — enqueue world-event toasts (Design Doc §7).</summary>
    public static class WorldEventNotification
    {
        public static void Show(WorldEventNotificationType type, int contextValue = 0)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            string message = WorldEventNotificationRules.FormatMessage(type, contextValue);
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ToastQueueManager.Enqueue(
                WorldEventNotificationRules.ResolvePriority(type),
                message,
                ToastQueuePlacement.TopCenter,
                WorldEventNotificationRules.ResolveToastStyle(type),
                WorldEventNotificationRules.ResolveDurationSeconds(type));
        }
    }
}
