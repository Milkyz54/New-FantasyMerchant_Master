using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>§P2 — persist onboarding fields via <see cref="GameSaveHeroEquipmentWireBridge"/>.</summary>
    public static class OnboardingGameSaveWireBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            OnboardingSaveBridge.PopulateCaptureFields(file);
            OnboardingCharacterCreateSaveBridge.PopulateCaptureFields(file);
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            OnboardingSaveBridge.ApplyFromSaveFile(file);
            DayUnlockCurveSaveLoadBridge.ApplyCatchUpAfterLoad();
            OnboardingCharacterCreateSaveBridge.ApplyFromSaveFile(file);
            if (OnboardingEntrySaveSlotBridge.HasAnyLegacyProfile())
            {
                OnboardingSaveBridge.ForceTitleSelectionForSession();
            }
            if (!Application.isPlaying)
            {
                return;
            }

            OnboardingEntryRuntimeBridge.ScheduleShowIfNeeded();
            OnboardingWelcomeRuntimeBridge.ScheduleShowIfNeeded();
            CoachMarkRuntimeBridge.ScheduleShowIfNeeded();
        }
    }
}
