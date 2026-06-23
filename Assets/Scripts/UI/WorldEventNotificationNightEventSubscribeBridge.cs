using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — Blood Moon / Night Festival → WorldEventNotification without editing NightEventSystem.</summary>
    public sealed class WorldEventNotificationNightEventSubscribeBridge : MonoBehaviour
    {
        private static WorldEventNotificationNightEventSubscribeBridge s_instance;
        private NightEventSystem m_subscribedEvents;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WorldEventNotificationNightEventSubscribeBridge));
            s_instance = host.AddComponent<WorldEventNotificationNightEventSubscribeBridge>();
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
            NightEventSystem events = Object.FindFirstObjectByType<NightEventSystem>(FindObjectsInactive.Include);
            if (events == null || events == m_subscribedEvents)
            {
                return;
            }

            Unsubscribe();
            m_subscribedEvents = events;
            m_subscribedEvents.OnNightEventStarted += HandleNightEventStarted;
        }

        private void Unsubscribe()
        {
            if (m_subscribedEvents == null)
            {
                return;
            }

            m_subscribedEvents.OnNightEventStarted -= HandleNightEventStarted;
            m_subscribedEvents = null;
        }

        private static void HandleNightEventStarted(NightEventType nightEvent)
        {
            if (!WorldEventNotificationRules.TryMapNightEvent(nightEvent, out WorldEventNotificationType type))
            {
                return;
            }

            WorldEventNotification.Show(type);
        }
    }
}
