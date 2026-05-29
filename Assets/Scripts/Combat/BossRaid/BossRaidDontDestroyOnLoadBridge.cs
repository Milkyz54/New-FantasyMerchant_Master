using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// Keeps raid/defense hosts alive when warping Main → CityIndoor (Single-scene load).
    /// </summary>
    public sealed class BossRaidDontDestroyOnLoadBridge : MonoBehaviour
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
            PinRaidSystems();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PinRaidSystems();
        }

        public static void EnsurePinnedForRaid()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            PinRaidSystems();
        }

        private static void PinRaidSystems()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            PinComponentHost<BossRaidManager>();
            PinComponentHost<CityDefenseSystem>();
        }

        private static void PinComponentHost<T>() where T : Component
        {
            if (!Application.isPlaying)
            {
                return;
            }

            T[] systems = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                T system = systems[i];
                if (system == null)
                {
                    continue;
                }

                GameObject root = system.gameObject;
                if (root.transform.parent != null)
                {
                    root = root.transform.root.gameObject;
                }

                if (root.GetComponent<BossRaidDontDestroyOnLoadBridge>() == null)
                {
                    root.AddComponent<BossRaidDontDestroyOnLoadBridge>();
                }

                Object.DontDestroyOnLoad(root);
            }
        }
    }
}
