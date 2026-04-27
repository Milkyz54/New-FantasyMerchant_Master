using UnityEngine;

namespace FantasyMerchant.Core
{
    public static class BootstrapAutoRunner
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureBootstrapperExists()
        {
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
