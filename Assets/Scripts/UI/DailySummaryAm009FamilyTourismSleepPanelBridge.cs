namespace FantasyMerchant.UI
{
    /// <summary>§P5-D — passes family tourism bonus from SleepPanel into summary text.</summary>
    public static class DailySummaryAm009FamilyTourismSleepPanelBridge
    {
        private static int pendingBonusGold = -1;

        public static void SetPendingBonus(int bonusGold)
        {
            pendingBonusGold = bonusGold;
        }

        public static string TryConsumePendingLine()
        {
            if (pendingBonusGold < 0)
            {
                return string.Empty;
            }

            int bonus = pendingBonusGold;
            pendingBonusGold = -1;
            return bonus > 0 ? $"\nFamily Tourism Bonus: +{bonus}G" : string.Empty;
        }

        public static void ResetForTests()
        {
            pendingBonusGold = -1;
        }
    }
}
