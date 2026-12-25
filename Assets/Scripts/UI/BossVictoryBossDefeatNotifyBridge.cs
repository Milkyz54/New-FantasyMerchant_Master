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

            // The window covers the hero, so it lets them be happy about a heart first.
            if (request.HeartDropped) FantasyMerchant.Combat.BossHeart.HeartJoy.After(() => BossVictoryPanel.Show(request));
            else BossVictoryPanel.Show(request);
        }
    }
}
