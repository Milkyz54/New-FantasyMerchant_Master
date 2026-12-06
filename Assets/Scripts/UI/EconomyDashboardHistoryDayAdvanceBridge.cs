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
        private static int dayStartSaveSyncTotal;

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
            dayStartSaveSyncTotal = LedgerOperatingIncomeTracker.SaveSyncTotalGold;
        }

        private static void HandleDayAdvanced(int _)
        {
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                return;
            }

            // Bootstrap runs at AfterSceneLoad, before SaveSystem has applied the saved balance,
            // so dayStartGold is the ledger's pre-load gold - zero. Loading a 5,000 gold save and
            // sleeping once locked "+5000G" into the 7-day history and the sparkline, on a day
            // nothing had been sold. V9 §14.2 excludes what the loader writes from revenue, so it
            // is taken back out here rather than guessing at a later moment to take the baseline.
            int syncedSinceDayStart = Mathf.Max(
                0, LedgerOperatingIncomeTracker.SaveSyncTotalGold - dayStartSaveSyncTotal);
            int pnl = ledger.Gold - dayStartGold - syncedSinceDayStart;
            EconomyDashboardHistoryRules.RecordDayPnl(pnl);
            dayStartGold = ledger.Gold;
            dayStartSaveSyncTotal = LedgerOperatingIncomeTracker.SaveSyncTotalGold;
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
