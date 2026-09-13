using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>DDOL host + scene visual refresh for <see cref="FarmDecorationSystem"/>.</summary>
    public static class FarmDecorationRuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            FarmDecorationSystem.EnsureHost();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            RefreshActiveScene();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RefreshActiveScene();
        }

        public static void EnsureInitialized()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            FarmDecorationSystem.EnsureHost();
            RefreshActiveScene();
        }

        private static void RefreshActiveScene()
        {
            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            if (system == null)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (active.IsValid())
            {
                system.RefreshSceneVisuals(active);
            }
        }
    }
}
