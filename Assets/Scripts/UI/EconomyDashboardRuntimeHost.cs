using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Ensures <see cref="EconomyDashboard"/> exists at runtime (no scene wiring required).</summary>
    [DisallowMultipleComponent]
    public sealed class EconomyDashboardRuntimeHost : MonoBehaviour
    {
        private const string HostObjectName = "__EconomyDashboardHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            EnsureDashboardExists();
        }

        public static void EnsureDashboardExists()
        {
            EconomyDashboardProgressionBridge.Subscribe();

            if (Object.FindFirstObjectByType<EconomyDashboard>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject existing = GameObject.Find(HostObjectName);
            if (existing != null)
            {
                if (existing.GetComponent<EconomyDashboard>() == null)
                {
                    existing.AddComponent<EconomyDashboard>();
                }

                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<EconomyDashboard>();
        }
    }
}
