namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §9 / §16 T6 / Q11 (J1) — AM007 Open-Air Theatre pays ONE daily income of 81 per undamaged copy
    /// (base 54 × night bonus 1.5, applied once) inside the daily settlement on real play days.
    /// The hourly night bridge (120 × 1.5 per hour = 1,080/day) is switched off; BuildingDB incomePerHour is left as legacy data.
    /// </summary>
    public static class Am007DailyIncomeRules
    {
        public const int BaseDailyIncome = 54;
        public const int DailyIncomePerCopy = 81; // 54 × 1.5 — owner Q11

        /// <summary>The hourly payer is disabled (kept in code, not removed). Must stay false while the daily payout is active.</summary>
        public static readonly bool HourlyPayoutEnabled = false;

        public static int ComputeDailyIncome(int undamagedCopies)
        {
            return undamagedCopies <= 0 ? 0 : undamagedCopies * DailyIncomePerCopy;
        }

        /// <summary>Undamaged placed AM007 instances from BuildingSystem (scene-independent, unlike pad markers).</summary>
        public static int CountUndamagedPlaced(BuildingSystem buildings)
        {
            if (buildings == null)
            {
                return 0;
            }

            string id = Am007NightIncomeWindowRules.BuildingId;
            int total = buildings.GetCountForBuildingId(id) - buildings.CountDamagedForBuildingId(id);
            return total < 0 ? 0 : total;
        }
    }
}
