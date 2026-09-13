using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — registers default day/progress gates at runtime.</summary>
    public static class ProgressiveUIGatekeeperRegisterBridge
    {
        private static bool s_registered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            EnsureDefaultsRegistered();
        }

        public static void EnsureDefaultsRegistered()
        {
            if (s_registered)
            {
                return;
            }

            ProgressiveUIGatekeeper.RegisterDefaults();
            s_registered = true;
        }

        internal static void ResetForTests()
        {
            s_registered = false;
            ProgressiveUIGatekeeper.ClearForTests();
        }
    }
}
