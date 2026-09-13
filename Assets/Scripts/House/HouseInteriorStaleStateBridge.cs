using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.House
{
    /// <summary>
    /// After zone loads (Main), reconcile stale <see cref="HouseInteriorManager.IsInsideHouse"/> when the player
    /// is still on the main-world plane (e.g. teleported out of interior without <see cref="HouseInteriorManager.ExitHouse"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseInteriorStaleStateBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HouseInteriorStaleStateBridge";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<HouseInteriorStaleStateBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HouseInteriorStaleStateBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior == null)
            {
                return;
            }

            if (HouseInteriorStaleStateRules.TryClearStaleOutsideInterior(interior))
            {
                Debug.Log("[HouseInterior] Cleared stale inside-house flag on Main load.");
            }
        }
    }
}
