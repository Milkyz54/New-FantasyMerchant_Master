using FantasyMerchant.City;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// V9 round 3 — persists the daily settlement guard and per-day economy tallies.
    /// Legacy saves (<see cref="GameSaveFile.hasEconomyV9State"/> = false) load with safe defaults:
    /// guard -1 (next day change settles normally) and empty tallies.
    /// </summary>
    public static class EconomyV9SaveBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            file.closedDayPnlHistory = new int[FantasyMerchant.UI.EconomyDashboardHistoryRules.Count];
            FantasyMerchant.UI.EconomyDashboardHistoryRules.CopyPnlValues(file.closedDayPnlHistory, out _);
            file.hasEconomyV9State = true;
            file.settlementLastDayIndex = DailySettlementCoordinator.LastSettledDayIndex;
            file.activeIncomeToday = ActivePlayDayTracker.ActiveIncomeToday;
            file.operatingIncomeToday = LedgerOperatingIncomeTracker.OperatingIncomeToday;
            file.operatingExpenseToday = LedgerOperatingIncomeTracker.OperatingExpenseToday;
            file.capitalExpenseToday = LedgerOperatingIncomeTracker.CapitalExpenseToday;
            file.financingIncomeToday = LedgerOperatingIncomeTracker.FinancingIncomeToday;
            file.financingExpenseToday = LedgerOperatingIncomeTracker.FinancingExpenseToday;
            file.refundIncomeToday = LedgerOperatingIncomeTracker.RefundIncomeToday;
            ClosedDayTotals.CaptureForSave(out file.summaryShownEarned, out file.summaryShownSpent);
            file.monthSoFar = MonthlySummaryTracker.Totals;
            file.monthLastDay = MonthlySummaryTracker.LastCapturedDayNumber;
            MarketDemandState.Capture(out file.marketDemandItemIds, out file.marketDemandQ, out file.marketDemandLastDecayDay);
            file.merchantSaleGoldToday = MerchantExpSaleBridge.SaleGoldToday;
            file.transactionReplayOwners = TransactionReplayGuard.Capture();
            file.magicFruitPlantDayIndex = FantasyMerchant.Farm.MagicFruitDailyPlantLimit.DayIndex;
            file.magicFruitPlantedToday = FantasyMerchant.Farm.MagicFruitDailyPlantLimit.PlantedToday;

            FantasyMerchant.Farm.FarmGatherDepletionStore.Capture(file.totalGameDaysElapsed,
                out file.gatheredSpots, out file.gatheredDays, out file.gatherBegunSpots, out file.gatherBegunLeft);

            // V9 §26 H4 — Boss Heart pity / first heart / boost
            FantasyMerchant.Combat.BossHeart.BossHeartManager hearts =
                UnityEngine.Object.FindFirstObjectByType<FantasyMerchant.Combat.BossHeart.BossHeartManager>(UnityEngine.FindObjectsInactive.Include);
            if (hearts != null)
            {
                hearts.CaptureState(out file.bossHeartPityBossIds, out file.bossHeartPityCounts, out file.bossHeartFirstGranted, out file.bossHeartFirstBoostPercent);
                file.hasBossHeartState = true;
            }
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            FantasyMerchant.UI.EconomyDashboardHistoryRules.Clear();
            if (file.closedDayPnlHistory != null)
                foreach (int pnl in file.closedDayPnlHistory)
                    FantasyMerchant.UI.EconomyDashboardHistoryRules.RecordDayPnl(pnl);
            bool has = file.hasEconomyV9State;
            DailySettlementCoordinator.RestoreLastSettledDayIndex(has ? file.settlementLastDayIndex : -1);
            ActivePlayDayTracker.RestoreFromSave(has ? file.activeIncomeToday : 0);

            // Absent from older saves, where they read 0: the day starts counting at the load, as before.
            LedgerOperatingIncomeTracker.RestoreTodayFromSave(
                file.operatingIncomeToday,
                file.operatingExpenseToday,
                file.capitalExpenseToday,
                file.financingIncomeToday,
                file.financingExpenseToday,
                file.refundIncomeToday);
            ClosedDayTotals.RestoreFromSave(file.summaryShownEarned, file.summaryShownSpent);
            MonthlySummaryTracker.RestoreFromSave(file.monthSoFar, file.monthLastDay);
            FantasyMerchant.UI.EconomyDashboardHistoryDayAdvanceBridge.StartDayFromLoadedTallies();
            MarketDemandState.Restore(
                has ? file.marketDemandItemIds : null,
                has ? file.marketDemandQ : null,
                has ? file.marketDemandLastDecayDay : -1);
            MerchantExpSaleBridge.RestoreFromSave(has ? file.merchantSaleGoldToday : 0);
            TransactionReplayGuard.Restore(has ? file.transactionReplayOwners : null);
            FantasyMerchant.Farm.MagicFruitDailyPlantLimit.RestoreFromSave(
                has ? file.magicFruitPlantDayIndex : -1,
                has ? file.magicFruitPlantedToday : 0);

            FantasyMerchant.Farm.FarmGatherDepletionStore.Restore(file.gatheredSpots, file.gatheredDays, file.gatherBegunSpots, file.gatherBegunLeft);

            // V9 §26 H4 — legacy saves (no Boss Heart state) leave the manager as it is.
            if (file.hasBossHeartState)
            {
                FantasyMerchant.Combat.BossHeart.BossHeartManager hearts =
                    UnityEngine.Object.FindFirstObjectByType<FantasyMerchant.Combat.BossHeart.BossHeartManager>(UnityEngine.FindObjectsInactive.Include);
                hearts?.RestoreState(
                    file.bossHeartPityBossIds,
                    file.bossHeartPityCounts,
                    file.bossHeartFirstGranted,
                    file.bossHeartFirstBoostPercent,
                    FantasyMerchant.Player.PlayerStats.Instance);
            }
        }
    }
}
