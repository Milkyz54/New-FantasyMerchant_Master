using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>Stashes <see cref="WorldFarmTile"/> rows before Main unloads on zone scene teleport.</summary>
    public static class WorldFarmTileZoneTransitionBridge
    {
        public static void CaptureBeforeSceneLoadIfOnMain()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || !MainFarmPlayAreaRules.IsMainFarmPlayArea(active.name))
            {
                return;
            }

            WorldFarmTileSaveBridge.StashRuntimeTilesForSceneReturn();
        }
    }
}
