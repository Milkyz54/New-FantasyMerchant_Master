using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Clears stale in-shop flag when the runtime interior was destroyed (scene reload).</summary>
    public static class LoanSharkShopInteriorStaleStateBridge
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
            ClearStaleIfNeeded();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ClearStaleIfNeeded();
        }

        private static void ClearStaleIfNeeded()
        {
            LoanSharkShopInteriorManager manager = LoanSharkShopInteriorManager.Instance;
            manager?.ClearStaleInsideFlagIfInteriorMissing();
            if (manager == null || !manager.IsInsideShop)
            {
                LoanSharkShopInteriorDoorSuppressBridge.ForceClear();
            }
        }
    }
}
