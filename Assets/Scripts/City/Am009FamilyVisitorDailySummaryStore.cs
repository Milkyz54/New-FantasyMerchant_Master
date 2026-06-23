namespace FantasyMerchant.City
{
    /// <summary>§P5-D — bonus gold captured for Daily Summary line.</summary>
    public static class Am009FamilyVisitorDailySummaryStore
    {
        private static int pendingBonusGold;

        public static void SetBonus(int bonusGold)
        {
            pendingBonusGold = bonusGold > 0 ? bonusGold : 0;
        }

        public static int CaptureAndClear()
        {
            int captured = pendingBonusGold;
            pendingBonusGold = 0;
            return captured;
        }

        public static void ResetForTests()
        {
            pendingBonusGold = 0;
        }
    }
}
