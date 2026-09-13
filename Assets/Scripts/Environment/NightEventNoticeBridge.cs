using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>Shows UI when a random night event starts or clears at dawn.</summary>
    public sealed class NightEventNoticeBridge : MonoBehaviour
    {
        private NightEventSystem boundEvents;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            NightEventRuntimeBootstrap.EnsureOnClockHost();
            if (Object.FindFirstObjectByType<NightEventNoticeBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NightEventNoticeBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<NightEventNoticeBridge>();
        }

        private void Update()
        {
            NightEventSystem events = Object.FindFirstObjectByType<NightEventSystem>(FindObjectsInactive.Include);
            if (events == boundEvents)
            {
                return;
            }

            Unbind();
            boundEvents = events;
            if (boundEvents != null)
            {
                boundEvents.OnNightEventStarted += HandleStarted;
                boundEvents.OnNightEventCleared += HandleCleared;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (boundEvents != null)
            {
                boundEvents.OnNightEventStarted -= HandleStarted;
                boundEvents.OnNightEventCleared -= HandleCleared;
                boundEvents = null;
            }
        }

        private static void HandleStarted(NightEventType eventType)
        {
            string label = FormatEventName(eventType);
            string message = $"Night event: {label}";
            UIManager.Instance?.ShowGlobalStatus(message);
            Debug.Log($"[NightEvent] {message}");
        }

        private static void HandleCleared()
        {
            const string message = "Night event ended at dawn.";
            UIManager.Instance?.ShowGlobalStatus(message);
            Debug.Log($"[NightEvent] {message}");
        }

        private static string FormatEventName(NightEventType eventType)
        {
            return eventType switch
            {
                NightEventType.MonsterRaid => "Monster Raid",
                NightEventType.NightFestival => "Night Festival",
                NightEventType.FoggyNight => "Foggy Night",
                NightEventType.MeteorShower => "Meteor Shower",
                NightEventType.BloodMoon => "Blood Moon (dungeon buff)",
                _ => eventType.ToString()
            };
        }
    }
}
