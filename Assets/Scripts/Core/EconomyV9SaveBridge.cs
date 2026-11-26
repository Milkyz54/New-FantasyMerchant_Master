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

            file.hasEconomyV9State = true;
            file.settlementLastDayIndex = DailySettlementCoordinator.LastSettledDayIndex;
            file.activeIncomeToday = ActivePlayDayTracker.ActiveIncomeToday;
            MarketDemandState.Capture(out file.marketDemandItemIds, out file.marketDemandQ, out file.marketDemandLastDecayDay);
            file.merchantSaleGoldToday = MerchantExpSaleBridge.SaleGoldToday;
            file.transactionReplayOwners = TransactionReplayGuard.Capture();
            file.magicFruitPlantDayIndex = FantasyMerchant.Farm.MagicFruitDailyPlantLimit.DayIndex;
            file.magicFruitPlantedToday = FantasyMerchant.Farm.MagicFruitDailyPlantLimit.PlantedToday;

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

            bool has = file.hasEconomyV9State;
            DailySettlementCoordinator.RestoreLastSettledDayIndex(has ? file.settlementLastDayIndex : -1);
            ActivePlayDayTracker.RestoreFromSave(has ? file.activeIncomeToday : 0);
            MarketDemandState.Restore(
                has ? file.marketDemandItemIds : null,
                has ? file.marketDemandQ : null,
                has ? file.marketDemandLastDecayDay : -1);
            MerchantExpSaleBridge.RestoreFromSave(has ? file.merchantSaleGoldToday : 0);
            TransactionReplayGuard.Restore(has ? file.transactionReplayOwners : null);
            FantasyMerchant.Farm.MagicFruitDailyPlantLimit.RestoreFromSave(
                has ? file.magicFruitPlantDayIndex : -1,
                has ? file.magicFruitPlantedToday : 0);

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
