using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>§C-5b extension — embed hero scene/position in <see cref="GameSaveFile"/> (not only PlayerPrefs).</summary>
    public static class PlayerPositionGameSaveWireBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            PlayerPositionSaveBridge.CaptureAndSave();
            if (!PlayerPositionSaveBridge.TryLoad(
                    out string sceneName,
                    out Vector3 worldPosition,
                    out bool insideHouse,
                    out Vector3 mainReturn))
            {
                ClearFields(file);
                return;
            }

            file.playerSceneName = sceneName;
            file.playerWorldX = worldPosition.x;
            file.playerWorldY = worldPosition.y;
            file.playerInsideProceduralHouse = insideHouse;
            file.playerMainReturnX = mainReturn.x;
            file.playerMainReturnY = mainReturn.y;
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (file == null)
            {
                ScheduleFromPlayerPrefsWhenPresent();
                return;
            }

            if (string.IsNullOrWhiteSpace(file.playerSceneName))
            {
                ScheduleFromPlayerPrefsWhenPresent();
                return;
            }

            Vector3 worldPosition = new Vector3(file.playerWorldX, file.playerWorldY, 0f);
            Vector3 mainReturn = new Vector3(file.playerMainReturnX, file.playerMainReturnY, 0f);
            ScheduleRestoreFromEmbedded(
                file.playerSceneName,
                worldPosition,
                file.playerInsideProceduralHouse,
                mainReturn);
        }

        private static void ScheduleRestoreFromEmbedded(
            string sceneName,
            Vector3 worldPosition,
            bool insideHouse,
            Vector3 mainReturn)
        {
            PlayerPositionSaveLoadCoordinatorBridge.MarkPostSaveLoadScheduled();
            PlayerPositionPendingRestoreBridge.SetPending(sceneName, worldPosition, insideHouse, mainReturn);
            PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady();
            PlayerPositionPostSaveLoadRestoreBridge.ScheduleRestore(
                sceneName,
                worldPosition,
                insideHouse,
                mainReturn);
        }

        private static void ScheduleFromPlayerPrefsWhenPresent()
        {
            if (!PlayerPositionSaveBridge.TryLoad(
                    out string sceneName,
                    out Vector3 worldPosition,
                    out bool insideHouse,
                    out Vector3 mainReturn))
            {
                return;
            }

            ScheduleRestoreFromEmbedded(sceneName, worldPosition, insideHouse, mainReturn);
        }

        private static void ClearFields(GameSaveFile file)
        {
            file.playerSceneName = string.Empty;
            file.playerWorldX = 0f;
            file.playerWorldY = 0f;
            file.playerInsideProceduralHouse = false;
            file.playerMainReturnX = 0f;
            file.playerMainReturnY = 0f;
        }
    }
}
