using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>Attaches <see cref="NightEventSystem"/> to the runtime <see cref="GameClock"/> host.</summary>
    public static class NightEventRuntimeBootstrap
    {
        private static bool s_installed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_installed)
            {
                return;
            }

            s_installed = true;
            EnsureOnClockHost();
        }

        public static void EnsureOnClockHost()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            if (clock.GetComponent<NightEventSystem>() == null)
            {
                clock.gameObject.AddComponent<NightEventSystem>();
            }
        }
    }
}
