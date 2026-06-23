using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — shows day-curve narrative hints via global status (no ToastQueue yet).</summary>
    public sealed class DayUnlockCurveNarrativeToastBridge : MonoBehaviour
    {
        private const string HostObjectName = "__DayUnlockCurveNarrativeToastBridge";

        private static DayUnlockCurveNarrativeToastBridge s_instance;
        private bool m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<DayUnlockCurveNarrativeToastBridge>();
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

            OnboardingEventBus.OnDayUnlockDispatched += HandleDispatched;
            m_subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!m_subscribed)
            {
                return;
            }

            OnboardingEventBus.OnDayUnlockDispatched -= HandleDispatched;
            m_subscribed = false;
        }

        private static void HandleDispatched(OnboardingDayUnlockDispatchArgs args)
        {
            if (args == null
                || args.IsCatchUp
                || !string.Equals(
                    args.ConditionType,
                    OnboardingDayUnlockCurveRules.ConditionNarrative,
                    System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string message = DayUnlockCurveNarrativeToastRules.FormatMessage(args.HintMessage, args.Day);
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            UIManager.Instance?.ShowGlobalStatus(message);
        }
    }
}
