namespace FantasyMerchant.UI
{
    /// <summary>§P5-C — toast when AM007 night income bonus applies (Design §AM007 FIX-5).</summary>
    public static class Am007NightIncomeToastBridge
    {
        public const string ToastMessage = "\U0001F3AD \u0E42\u0E23\u0E07\u0E25\u0E30\u0E04\u0E23\u0E23\u0E32\u0E22\u0E44\u0E14\u0E49\u0E04\u0E37\u0E19\u0E19\u0E35\u0E49 \u00D71.5";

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
