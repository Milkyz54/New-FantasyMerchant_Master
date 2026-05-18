using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// After any scene load: reparent orphan singletons and ensure an <see cref="UnityEngine.EventSystems.EventSystem"/>
    /// exists for DDOL UI. Complements <see cref="ZoneSceneTeleport"/> pre-load reparent.
    /// </summary>
    public static class ZoneTransitionRuntimeGuard
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyGuards();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyGuards();
        }

        public static void ApplyGuards()
        {
            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();
            UiEventSystemEnsure.EnsureExists();
        }
    }
}
