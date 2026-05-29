using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Merchant EXP amounts from gameplay (MP4 · design v1.1).</summary>
    public static class MerchantExpRules
    {
        public const int SaleExpCap = 20;
        public const int SaleGoldPerExp = 50;
        public const int SleepExpPerDay = 15;
        public const int FirstBuildingBuyExp = 25;
        public const int FirstBuildingPlaceExp = 10;

        public static int GetExpFromSaleGold(int totalGold)
        {
            if (totalGold <= 0)
            {
                return 0;
            }

            int scaled = totalGold / Mathf.Max(1, SaleGoldPerExp);
            return Mathf.Clamp(scaled, 0, SaleExpCap);
        }
    }
}
