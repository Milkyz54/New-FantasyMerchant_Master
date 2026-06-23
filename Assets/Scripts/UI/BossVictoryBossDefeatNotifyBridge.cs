namespace FantasyMerchant.UI
{
    /// <summary>§P3-B — show victory overlay after dungeon floor boss clear.</summary>
    public static class BossVictoryBossDefeatNotifyBridge
    {
        public static void TryShow(BossVictoryShowRequest request)
        {
            if (request == null)
            {
                return;
            }

            BossVictoryPanel.Show(request);
        }
    }
}
