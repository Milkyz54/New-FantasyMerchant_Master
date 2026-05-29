using FantasyMerchant.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>BossHeart gacha at Zincrae when friendship is full (§HS11).</summary>
    public static class ZincraeBossHeartUseBridge
    {
        public const string BossHeartItemId = "BossHeart";
        public const string DefaultTestUnlockHeroId = "HR001";

        public static bool TryUseBossHeart(out string message, float? successRoll01 = null)
        {
            message = string.Empty;
            bool unlocked = ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(
                out message,
                out bool bossHeartConsumed,
                successRoll01);
            if (unlocked)
            {
                if (UIManager.Instance != null && !string.IsNullOrWhiteSpace(message))
                {
                    UIManager.Instance.ShowPrompt("Zincrae: " + message);
                }
            }
            else if (!bossHeartConsumed
                && !string.IsNullOrWhiteSpace(message)
                && !ZincraeBossHeartVisitRollBridge.HasUsedAllRollsThisVisit)
            {
                ZincraeDialogController.ShowFeedbackLine(message);
            }

            return unlocked;
        }
    }
}
