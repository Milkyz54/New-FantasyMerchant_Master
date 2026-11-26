using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Merchant EXP amounts from gameplay (MP4 · design v1.1).</summary>
    public static class MerchantExpRules
    {
        /// <summary>V9 §4.5 / §13 (J2, Q10) — sale EXP is capped per DAY (was 20 per transaction).</summary>
        public const int DailySaleExpCap = 150;

        /// <summary>Kept for existing references; now equals <see cref="DailySaleExpCap"/>.</summary>
        public const int SaleExpCap = DailySaleExpCap;
        public const int SaleGoldPerExp = 50;
        public const int SleepExpPerDay = 15;
        public const int FirstBuildingBuyExp = 25;
        public const int FirstBuildingPlaceExp = 10;

        /// <summary>EXP for a whole day's cumulative sale gold: min(floor(gold ÷ 50), 150).</summary>
        public static int GetExpFromSaleGold(int totalGold)
        {
            if (totalGold <= 0)
            {
                return 0;
            }

            int scaled = totalGold / Mathf.Max(1, SaleGoldPerExp);
            return Mathf.Clamp(scaled, 0, DailySaleExpCap);
        }

        /// <summary>EXP earned by one sale given the day's sale gold before it (cumulative daily formula, no per-transaction cap).</summary>
        public static int GetExpForSale(int saleGoldBeforeToday, int saleGold)
        {
            if (saleGold <= 0)
            {
                return 0;
            }

            int before = Mathf.Max(0, saleGoldBeforeToday);
            long after = (long)before + saleGold;
            int afterClamped = after > int.MaxValue ? int.MaxValue : (int)after;
            return Mathf.Max(0, GetExpFromSaleGold(afterClamped) - GetExpFromSaleGold(before));
        }
    }
}
