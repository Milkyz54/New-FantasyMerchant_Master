using System.Collections;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Schedules <see cref="CoachMarkSystem"/> after save load / Welcome / ENTRY.</summary>
    public sealed class CoachMarkRuntimeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CoachMarkRuntimeBridge";
        private static CoachMarkRuntimeBridge s_instance;

        public static void ScheduleShowIfNeeded()
        {
            if (!Application.isPlaying || !OnboardingCoachMarkFlowRules.ShouldScheduleCoachMark)
            {
                return;
            }

            EnsureHost();
            s_instance.StopAllCoroutines();
            s_instance.StartCoroutine(s_instance.ShowAfterFrames());
        }

        private static void EnsureHost()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            s_instance = host.AddComponent<CoachMarkRuntimeBridge>();
        }

        private IEnumerator ShowAfterFrames()
        {
            yield return null;
            yield return null;

            if (OnboardingCoachMarkFlowRules.ShouldScheduleCoachMark)
            {
                CoachMarkSystem.ShowOrResume();
            }
        }
    }
}
