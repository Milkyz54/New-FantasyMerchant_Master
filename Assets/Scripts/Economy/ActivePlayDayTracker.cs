namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 §25 (C13) — "real play day" = active income of the day ≥ <see cref="ActiveDayIncomeThreshold"/> gold.
    /// Fed by <see cref="LedgerSystem.RecordIncome"/> using the existing ledger source names only.
    /// Not counted: PassiveIncome, Am007/Am009 building income, LoanDisbursement, refunds, sell-back, SaveLoadSync.
    /// The tally is persisted (EconomyV9SaveBridge) and reset once per day by DailySettlementCoordinator.
    /// </summary>
    public static class ActivePlayDayTracker
    {
        /// <summary>Owner decision Q9: code constant (Fixed_Economy_Balance.csv is not read by any code).</summary>
        public const int ActiveDayIncomeThreshold = 150;

        public static int ActiveIncomeToday { get; private set; }

        public static bool IsActiveSource(string source)
        {
            switch (source)
            {
                case "MarketSell":
                case "NpcShopSell":
                case "NpcShopHeroBagSell":
                case "DungeonClear":
                case "RaidClear":
                case "BossDrop":
                    return true;
                default:
                    return false;
            }
        }

        public static void NotifyIncome(string source, int amount)
        {
            // §14.2 needs the same (source, amount) pair this method already receives, and
            // LedgerSystem is a locked file with no second hook to add one to. Passed on first and
            // unconditionally: the §25 guard below drops everything that is not a sale or a clear,
            // which is most of what the dashboard still has to count.
            LedgerOperatingIncomeTracker.NotifyIncome(source, amount);

            if (amount <= 0 || !IsActiveSource(source))
            {
                return;
            }

            long next = (long)ActiveIncomeToday + amount;
            ActiveIncomeToday = next > int.MaxValue ? int.MaxValue : (int)next;
        }

        public static bool IsActivePlayDay()
        {
            return ActiveIncomeToday >= ActiveDayIncomeThreshold;
        }

        public static void ResetForNewDay()
        {
            ActiveIncomeToday = 0;
        }

        public static void RestoreFromSave(int activeIncomeToday)
        {
            ActiveIncomeToday = activeIncomeToday < 0 ? 0 : activeIncomeToday;
        }
    }
}
