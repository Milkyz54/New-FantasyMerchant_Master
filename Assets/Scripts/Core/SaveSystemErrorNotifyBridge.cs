using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Save/load error UX without modifying frozen <see cref="SaveSystem"/> (§P1-C).</summary>
    public static class SaveSystemErrorNotifyBridge
    {
        private static bool s_forceNextSaveFailForTests;

        public static void SetForceNextSaveFailForTests(bool value)
        {
            s_forceNextSaveFailForTests = value;
        }

        public static bool TrySaveGame(SaveSystem save)
        {
            if (save == null)
            {
                return false;
            }

            if (NewerGame.Waits && PlayerPrefs.GetString("FantasyMerchant.SaveFile.ActiveSlot") != "new") return false;

            if (s_forceNextSaveFailForTests)
            {
                s_forceNextSaveFailForTests = false;
                ErrorModalController.Show(ErrorModalRules.SaveFailed(() => TrySaveGame(save)));
                return false;
            }

            try
            {
                save.SaveGame();
                PlayerPrefs.Save();
                OnboardingEntrySaveSlotBridge.KeepProfileWithSave();
                SaveFileOnDisk.Write();
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[SaveSystemErrorNotifyBridge] Save failed: " + ex.Message);
                ErrorModalController.Show(ErrorModalRules.SaveFailed(() => TrySaveGame(save)));
                return false;
            }
        }

        public static bool TryLoadGame(SaveSystem save)
        {
            if (save == null || NewerGame.Waits)
            {
                return false;
            }

            if (!SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                if (SaveSystemSavePayloadParseRules.HasSaveKey())
                {
                    ErrorModalController.Show(ErrorModalRules.LoadFailed(
                        () => TryLoadGame(save),
                        DeleteCorruptSaveAndHide));
                    return false;
                }

                return true;
            }

            save.LoadGame();
            return true;
        }

        public static void NotifyCorruptSaveOnStartupIfNeeded()
        {
            if (!SaveSystemSavePayloadParseRules.HasSaveKey() || NewerGame.Waits)
            {
                return;
            }

            if (SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                return;
            }

            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            ErrorModalController.Show(ErrorModalRules.LoadFailed(
                () =>
                {
                    if (save != null)
                    {
                        TryLoadGame(save);
                    }
                },
                DeleteCorruptSaveAndHide));
        }

        private static void DeleteCorruptSaveAndHide()
        {
            SaveSystemSavePayloadParseRules.DeleteStoredSave();
            ErrorModalController.Hide();
        }
    }
}
