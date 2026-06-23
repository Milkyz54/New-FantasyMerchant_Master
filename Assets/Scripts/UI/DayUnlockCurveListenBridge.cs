using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — listens to <see cref="DailyCycleSystem.OnDayAdvanced"/> without editing DailyCycleSystem.</summary>
    public sealed class DayUnlockCurveListenBridge : MonoBehaviour
    {
        private const string HostObjectName = "__DayUnlockCurveListenBridge";

        private static DayUnlockCurveListenBridge s_instance;
        private DailyCycleSystem m_subscribedCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<DayUnlockCurveListenBridge>();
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
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (cycle == null || cycle == m_subscribedCycle)
            {
                return;
            }

            Unsubscribe();
            m_subscribedCycle = cycle;
            m_subscribedCycle.OnDayAdvanced += HandleDayAdvanced;
        }

        private void Unsubscribe()
        {
            if (m_subscribedCycle == null)
            {
                return;
            }

            m_subscribedCycle.OnDayAdvanced -= HandleDayAdvanced;
            m_subscribedCycle = null;
        }

        private static void HandleDayAdvanced(int totalDaysElapsed)
        {
            int displayDay = totalDaysElapsed + 1;
            DayUnlockCurveSystem.EvaluateNewDay(displayDay);
        }
    }
}
