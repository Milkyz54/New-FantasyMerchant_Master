using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Save &amp; Quit capture + restore wrapper (position + Barn pen context).</summary>
    public static class PlayerPositionQuitPersistBridge
    {
        public static void CaptureForSaveQuit()
        {
            PlayerPositionSaveBridge.CaptureAndSave();
            PlayerPositionBarnNavPersistBridge.CaptureFromActiveNavContext();
        }

        public static void ApplySavedPositionRestore(string sceneName, Vector3 worldPosition, bool isInsideProceduralHouse, Vector3 mainReturnPosition)
        {
            PlayerPositionBarnNavPersistBridge.TryApplyBeforeSceneRestore(sceneName);
            PlayerPositionSaveBridge.RecallShopDoor(sceneName);
            PlayerPositionSaveBridge.ApplyRestore(sceneName, worldPosition, isInsideProceduralHouse, mainReturnPosition);

            if (string.Equals(sceneName, BarnNavContext.BarnSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                PlayerPositionBarnLateApplyBridge.ScheduleApply(worldPosition);
            }
        }
    }
}
