using UnityEngine;

namespace FantasyMerchant.Core
{
    public static class BootstrapAutoRunner
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureBootstrapperExists()
        {
            if (PlayModeTestRuntimeGuard.ShouldSuppressGameplayBoot())
            {
                return;
            }

            if (GameBootstrapper.Instance != null)
            {
                return;
            }

            var go = new GameObject("GameBootstrapper");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<GameBootstrapper>();
        }
    }
}
