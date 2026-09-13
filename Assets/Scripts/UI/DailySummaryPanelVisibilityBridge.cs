namespace FantasyMerchant.UI
{
    /// <summary>Tracks whether <see cref="DailySummaryPanel"/> is open (suppress world hints).</summary>
    public static class DailySummaryPanelVisibilityBridge
    {
        public static bool IsOpen { get; private set; }

        public static void SetOpen(bool open)
        {
            IsOpen = open;
        }
    }
}
