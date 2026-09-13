using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-C — listens to <see cref="GamePhaseManager.OnPhaseChanged"/> without editing GamePhaseManager.</summary>
    public sealed class PhaseUnlockPopupListenBridge : MonoBehaviour
    {
        private const string HostObjectName = "__PhaseUnlockPopupListenBridge";

        private static PhaseUnlockPopupListenBridge s_instance;
        private bool m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<PhaseUnlockPopupListenBridge>();
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            Unsubscribe();
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Update()
        {
            TrySubscribe();
        }

        private void TrySubscribe()
        {
            if (m_subscribed)
            {
                return;
            }

            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            m_subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!m_subscribed)
            {
                return;
            }

            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
            m_subscribed = false;
        }

        private static void HandlePhaseChanged(GamePhase phase)
        {
            if (!PhaseUnlockPopupShowRules.ShouldShow(phase))
            {
                if (PhaseUnlockPopupShowRules.ShouldMarkSeenSilently(phase))
                {
                    OnboardingSaveBridge.CompleteStep(PhaseUnlockPopupShowRules.StepId(phase));
                }

                PhaseUnlockPopup.Hide();
                return;
            }

            PhaseUnlockPopup.Show(phase);
        }
    }
}
