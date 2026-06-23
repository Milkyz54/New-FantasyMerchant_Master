namespace FantasyMerchant.City
{
    public static class BuildingSynergyRuntimeStore
    {
        public static int ActivePairCount { get; private set; }
        public static int CritPercentBonus { get; private set; }
        public static float PairedBuildingIncomeBonus { get; private set; }
        public static float ResidentSpendingBonus { get; private set; }

        public static void SetFromActive(
            int activeCount,
            int critPercentBonus,
            float pairedIncomeBonus,
            float residentSpendingBonus)
        {
            ActivePairCount = activeCount;
            CritPercentBonus = critPercentBonus;
            PairedBuildingIncomeBonus = pairedIncomeBonus;
            ResidentSpendingBonus = residentSpendingBonus;
        }

        public static void ClearForTests()
        {
            ActivePairCount = 0;
            CritPercentBonus = 0;
            PairedBuildingIncomeBonus = 0f;
            ResidentSpendingBonus = 0f;
        }
    }
}
