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
        }

        private static void HandleDayAdvanced(int _)
        {
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                return;
            }

            int pnl = ledger.Gold - dayStartGold;
            EconomyDashboardHistoryRules.RecordDayPnl(pnl);
            dayStartGold = ledger.Gold;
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
