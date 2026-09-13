using FantasyMerchant.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>3-second thank-you toast after a successful NPC gift.</summary>
    public static class GiftInteractionThankYouToastBridge
    {
        public const float DurationSeconds = 3f;
        private const string Message = "Thank you!";

        public static void ShowAfterGift()
        {
            ToastQueueManager.Enqueue(
                ToastQueuePriority.P3_Normal,
                Message,
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Neutral,
                DurationSeconds);
        }
    }
}
