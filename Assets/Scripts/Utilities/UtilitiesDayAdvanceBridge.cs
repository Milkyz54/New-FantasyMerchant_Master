using FantasyMerchant.Economy;

namespace FantasyMerchant.Utilities
{
    public static class UtilitiesDayAdvanceBridge
    {
        public static void ChargeDailyUtilityCosts(UtilitiesManager manager)
        {
            if (manager == null)
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null)
            {
                return;
            }

            int total = MaintenanceSystem.EnsureInstance().GetTotalUtilityDailyCost();
            if (total <= 0)
            {
                return;
            }

            ledger.TryRecordExpense("UtilityMaintenance", total);
        }
    }
}
