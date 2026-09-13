using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — shows hero speech bubble on synergy activate/deactivate.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroSpeechBubbleSynergySubscribeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HeroSpeechBubbleSynergySubscribeBridge";
        private const string TriggerActivate = "synergyActivate";
        private const string TriggerDeactivate = "synergyDeactivate";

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
            host.AddComponent<HeroSpeechBubbleSynergySubscribeBridge>();
        }

        private void OnEnable()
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
            if (entry == null)
            {
                return;
            }

            HeroSpeechBubble.ShowTrigger(TriggerActivate);
        }

        private static void HandleDeactivated(
            BuildingSynergyActiveEntry entry,
            BuildingSynergyDeactivateReason reason)
        {
            if (entry == null)
            {
                return;
            }

            HeroSpeechBubble.ShowTrigger(TriggerDeactivate);
        }
    }
}
