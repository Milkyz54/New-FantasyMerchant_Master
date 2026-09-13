using System.Collections;
using FantasyMerchant.City;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — carbon crisis band → warning toast on day advance (bridge, no DailyCycleSystem edit).</summary>
    public sealed class WorldEventNotificationCarbonCrisisDayBridge : MonoBehaviour
    {
        private const string HostObjectName = "__WorldEventNotificationCarbonCrisisDayBridge";

        private static WorldEventNotificationCarbonCrisisDayBridge s_instance;
        private DailyCycleSystem m_subscribedCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<WorldEventNotificationCarbonCrisisDayBridge>();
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

        private void HandleDayAdvanced(int totalDaysElapsed)
        {
            StartCoroutine(NotifyAfterScoresRefresh(totalDaysElapsed));
        }

        private static IEnumerator NotifyAfterScoresRefresh(int totalDaysElapsed)
        {
            yield return new WaitForEndOfFrame();

            CityScoreManager scores = CityScoreManager.Instance ??
                Object.FindFirstObjectByType<CityScoreManager>(FindObjectsInactive.Include);
            if (scores == null)
            {
                yield break;
            }

            int netCarbon = scores.GetLastNetCarbon();
            if (!WorldEventNotificationRules.IsCarbonCrisis(netCarbon))
            {
                yield break;
            }

            int displayDay = totalDaysElapsed + 1;
            if (!WorldEventNotificationCarbonCrisisDedupRules.CanNotifyForDisplayDay(displayDay))
            {
                yield break;
            }

            WorldEventNotificationCarbonCrisisDedupRules.MarkNotifiedForDisplayDay(displayDay);
            WorldEventNotification.Show(WorldEventNotificationType.CarbonCrisis, netCarbon);
        }
    }
}
