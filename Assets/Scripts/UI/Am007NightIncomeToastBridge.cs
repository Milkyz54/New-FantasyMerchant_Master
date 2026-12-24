namespace FantasyMerchant.UI
{
    /// <summary>§P5-C — toast when AM007 night income bonus applies (Design §AM007 FIX-5).</summary>
    public static class Am007NightIncomeToastBridge
    {
        public const string ToastMessage = "The theatre earned x1.5 tonight";

        public static void TryShow()
        {
            TryShow(ToastMessage);
        }

        public static void TryShow(string message)
        {
            if (!UnityEngine.Application.isPlaying || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ToastQueueManager.Enqueue(
                ToastQueuePriority.P4_Low,
                message,
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Success,
                3f);
        }
    }
}
