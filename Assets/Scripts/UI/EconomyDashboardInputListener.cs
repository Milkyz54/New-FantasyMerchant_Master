using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Always-on [L] hotkey — works after Force Phase 3 even when dashboard GO was bootstrap-disabled.</summary>
    [DisallowMultipleComponent]
    public sealed class EconomyDashboardInputListener : MonoBehaviour
    {
        private const string HostObjectName = "__EconomyDashboardInputHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<EconomyDashboardInputListener>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<EconomyDashboardInputListener>();
        }

        private void Update()
        {
            EconomyDashboardToggleBridge.TryHandleHotkeyThisFrame();
        }
    }
}
