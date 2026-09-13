using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>Re-applies pending <see cref="WorldFarmTileSaveBridge"/> rows when Main loads.</summary>
    public static class WorldFarmTileRestoreRuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            WorldFarmTileSaveBridge.TryApplyPendingToMainScene();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            WorldFarmTileSaveBridge.TryApplyPendingToMainScene();
        }
    }
}
