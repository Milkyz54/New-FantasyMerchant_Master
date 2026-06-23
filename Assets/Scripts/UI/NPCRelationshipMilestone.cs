using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — heart milestone + marriage result toasts (Design §13.5–13.6).</summary>
    public static class NPCRelationshipMilestone
    {
        public static void ShowHeartMilestone(string npcId, int redHearts)
        {
            if (!Application.isPlaying || redHearts <= 0)
            {
                return;
            }

            string message = NPCRelationshipMilestoneRules.FormatHeartMilestone(
                NPCRelationshipMilestoneRules.ResolveNpcDisplayName(npcId),
                redHearts);
            Enqueue(message, ToastQueueStyle.Success);
        }

        public static void ShowMarriageAccepted(string npcId)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            string message = NPCRelationshipMilestoneRules.FormatMarriageAccepted(
                NPCRelationshipMilestoneRules.ResolveNpcDisplayName(npcId));
            Enqueue(message, ToastQueueStyle.LevelUp, ToastQueuePriority.P1_High, 5f);
        }

        public static void ShowMarriageRejected(string npcId, int pinkHearts)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            string message = NPCRelationshipMilestoneRules.FormatMarriageRejected(
                NPCRelationshipMilestoneRules.ResolveNpcDisplayName(npcId),
                pinkHearts);
            Enqueue(message, ToastQueueStyle.Failure, ToastQueuePriority.P2_Medium, 4f);
        }

        private static void Enqueue(
            string message,
            ToastQueueStyle style,
            ToastQueuePriority priority = ToastQueuePriority.P2_Medium,
            float durationSeconds = 4f)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ToastQueueManager.Enqueue(
                priority,
                message,
                ToastQueuePlacement.TopCenter,
                style,
                durationSeconds);
        }
    }
}
