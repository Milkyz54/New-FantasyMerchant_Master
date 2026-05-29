using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Keeps economy/defense systems alive across Main ↔ CityIndoor scene loads.</summary>
    public sealed class CommerceCoreSystemsDontDestroyBridge : MonoBehaviour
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
            SceneManager.sceneLoaded += (_, __) => PinSystems();
            PinSystems();
        }

        private static void PinSystems()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            PinHost<CityFinanceSystem>();
            PinHost<CityBuildingSystem>();
            PinHost<LedgerSystem>();
            PinHost<UIManager>();
        }

        private static void PinHost<T>() where T : Component
        {
            T[] systems = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                T system = systems[i];
                if (system == null)
                {
                    continue;
                }

                GameObject root = system.transform.root.gameObject;
                Object.DontDestroyOnLoad(root);
            }
        }
    }
}
