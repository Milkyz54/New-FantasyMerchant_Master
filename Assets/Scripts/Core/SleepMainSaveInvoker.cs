using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Single entry for sleep main save — enforces ordering without changing <see cref="SaveSystem"/>.</summary>
    public static class SleepMainSaveInvoker
    {
        public static bool TrySaveAfterSleep(SaveSystem save)
        {
            if (save == null)
            {
                return false;
            }

            if (!SleepSaveOrderingGuard.TryBeginMainSave(out string blockReason))
            {
                Debug.LogWarning("[SleepSave] " + blockReason);
                return false;
            }

            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneBeforeMainSaveGame);
            SaveLedgerWireBridge.EnsureSaveSystemWired(save);
            GameSaveHeroEquipmentWireBridge.CaptureBeforeMainSave();
            PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            GameClockSaveBridge.CaptureAndSave();
            FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            FantasyMerchant.Utilities.UtilityPlacedBuildingSleepRestoreBridge.TryReapplyActiveCityIndoorAfterSleep();
            if (!SaveSystemErrorNotifyBridge.TrySaveGame(save))
            {
                return false;
            }

            // As Save & Quit does: the title's "Play The Old One" loads this slot and writes it over the
            // main one, so a night saved only there was lost at the next launch.
            FantasyMerchant.UI.OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneAfterMainSaveGame);
            SleepSaveOrderingGuard.NotifyMainSaveCompleted();
            return true;
        }
    }
}
