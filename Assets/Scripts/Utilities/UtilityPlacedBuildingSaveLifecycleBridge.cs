using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Captures utility placements on application quit (Save &amp; Quit path also calls <see cref="UtilityPlacedBuildingSaveBridge.CaptureAndSave"/> explicitly).</summary>
    public static class UtilityPlacedBuildingSaveLifecycleBridge
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetHooks()
        {
            s_hooked = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureQuitHook()
        {
            if (s_hooked)
            {
                return;
            }

            Application.quitting += OnApplicationQuitting;
            s_hooked = true;
        }

        private static void OnApplicationQuitting()
        {
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
        }
    }
}
