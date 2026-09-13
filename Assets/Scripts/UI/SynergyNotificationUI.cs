using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C — listens to <see cref="BuildingSynergySystem"/> and shows toast + glow.</summary>
    [DisallowMultipleComponent]
    public sealed class SynergyNotificationUI : MonoBehaviour
    {
        private const string HostObjectName = "__SynergyNotificationUIHost";

        private bool subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<SynergyNotificationUI>();
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Start()
        {
            TrySubscribe();
        }

        private void Update()
        {
            TrySubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void TrySubscribe()
        {
            if (subscribed)
            {
                return;
            }

            BuildingSynergySystem system = BuildingSynergySystem.Instance;
            if (system == null)
            {
                return;
            }

            system.SynergyActivated += HandleActivated;
            system.SynergyDeactivated += HandleDeactivated;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed)
            {
                return;
            }

            BuildingSynergySystem system = BuildingSynergySystem.Instance;
            if (system != null)
            {
                system.SynergyActivated -= HandleActivated;
                system.SynergyDeactivated -= HandleDeactivated;
            }

            subscribed = false;
        }

        private static void HandleActivated(BuildingSynergyActiveEntry entry)
        {
            SynergyNotificationBonusToastBridge.TryShow(entry);
            SynergyNotificationToastBridge.ShowActivated(entry);
            SynergyNotificationGlowBridge.ApplyGlow(entry);
        }

        private static void HandleDeactivated(
            BuildingSynergyActiveEntry entry,
            BuildingSynergyDeactivateReason reason)
        {
            SynergyNotificationToastBridge.ShowDeactivated(entry, reason);
            SynergyNotificationGlowBridge.RemoveGlow(entry);
        }
    }
}
