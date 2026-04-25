using UnityEngine;

namespace FantasyMerchant.Core
{
    public static class BootstrapAutoRunner
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureBootstrapperExists()
        {
            if (Object.FindAnyObjectByType<GameBootstrapper>() != null)
            {
                return;
            }

            var go = new GameObject("GameBootstrapper");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<GameBootstrapper>();
        }
    }
}
