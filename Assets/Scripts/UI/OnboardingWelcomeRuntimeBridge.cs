using System.Collections;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Schedules <see cref="WelcomeModal"/> after save load / bootstrap.</summary>
    public sealed class OnboardingWelcomeRuntimeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingWelcomeRuntimeBridge";
        private static OnboardingWelcomeRuntimeBridge s_instance;

        public static void ScheduleShowIfNeeded()
        {
            if (!Application.isPlaying || !OnboardingSaveBridge.ShouldShowWelcomeModal())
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
            s_instance = host.AddComponent<OnboardingWelcomeRuntimeBridge>();
        }

        private IEnumerator ShowAfterFrames()
        {
            yield return null;
            yield return null;

            if (OnboardingSaveBridge.ShouldShowWelcomeModal())
            {
                WelcomeModal.Show();
            }
        }
    }
}
