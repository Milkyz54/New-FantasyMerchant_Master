using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Records daily P&amp;L when <see cref="DailyCycleSystem"/> advances (no scene wiring).</summary>
    public static class EconomyDashboardHistoryDayAdvanceBridge
    {
        private static bool subscribed;
        private static int dayStartGold;
        private static int dayStartNonOperatingIncome;
        private static int dayStartNonOperatingExpense;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            Subscribe();
            ResetDayStartGold();
        }

        public static void Subscribe()
        {
            if (subscribed)
            {
                return;
            }

            DailyCycleSystem cycle = ResolveDailyCycle();
            if (cycle == null)
            {
                return;
            }

            cycle.OnDayAdvanced -= HandleDayAdvanced;
            cycle.OnDayAdvanced += HandleDayAdvanced;
            subscribed = true;
            ResetDayStartGold();
        }

        public static void ResetDayStartGold()
        {
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            dayStartGold = ledger != null ? ledger.Gold : 0;
            dayStartNonOperatingIncome = LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold;
            dayStartNonOperatingExpense = LedgerOperatingIncomeTracker.NonOperatingExpenseTotalGold;
        }

        /// <summary>
        /// After a load the purse already holds what the day earned before the save, so measuring from here
        /// alone left the morning out of the row this day becomes.
        /// </summary>
        public static void StartDayFromLoadedTallies()
        {
            ResetDayStartGold();
            dayStartGold -= LedgerOperatingIncomeTracker.OperatingPnlToday;
        }

        private static void HandleDayAdvanced(int _)
        {
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                return;
            }

            // V9 §14.2 - what the loader writes, loan principal and refunds are not revenue, and
            // a balance delta counts all three. Bootstrap also runs at AfterSceneLoad, before
            // SaveSystem applies the saved balance, so dayStartGold is the pre-load zero: loading
            // a 5,000 gold save and sleeping once locked "+5000G" into the history and sparkline,
            // and borrowing 10,000 locked in "+9400", both on days nothing was sold. Taken back
            // out here, so this line and the panel's own "Income today" follow one rule.
            int excludedSinceDayStart = Mathf.Max(
                0,
                LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold - dayStartNonOperatingIncome);

            // §14.1 row 2 - and the other way round: a building bought or a loan paid back lowered
            // the balance without being a cost of the day, so it is put back.
            int addedBackSinceDayStart = Mathf.Max(
                0,
                LedgerOperatingIncomeTracker.NonOperatingExpenseTotalGold - dayStartNonOperatingExpense);
            int pnl = ledger.Gold - dayStartGold - excludedSinceDayStart + addedBackSinceDayStart;
            EconomyDashboardHistoryRules.RecordDayPnl(pnl);
            dayStartGold = ledger.Gold;
            dayStartNonOperatingIncome = LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold;
            dayStartNonOperatingExpense = LedgerOperatingIncomeTracker.NonOperatingExpenseTotalGold;
            RefreshDashboardHistory();
        }

        private static void RefreshDashboardHistory()
        {
            EconomyDashboard dashboard = Object.FindFirstObjectByType<EconomyDashboard>(
                FindObjectsInactive.Include);
            if (dashboard != null)
            {
                EconomyDashboardHistoryRefreshBridge.ApplyToDashboard(dashboard);
            }
        }

        private static DailyCycleSystem ResolveDailyCycle()
        {
            return DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
        }
    }
}
