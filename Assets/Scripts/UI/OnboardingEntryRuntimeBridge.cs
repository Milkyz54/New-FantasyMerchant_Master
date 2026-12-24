using System.Collections;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Schedules §P2-A-ENTRY Title / Hero create after save load (before Welcome).</summary>
    public sealed class OnboardingEntryRuntimeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingEntryRuntimeBridge";
        private static OnboardingEntryRuntimeBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoScheduleOnBoot()
        {
            StudioLogoScene.PlayAtLaunch();
            ScheduleShowIfNeeded();
        }

        public static void ScheduleShowIfNeeded()
        {
            if (!Application.isPlaying || !OnboardingEntryFlowRules.ShouldScheduleEntryFlow)
            {
                return;
            }

            EnsureHost();
            s_instance.StopAllCoroutines();
            s_instance.StartCoroutine(s_instance.ShowAfterFrames());
        }

        public static void ShowNextInFlow()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (OnboardingSaveBridge.ShouldShowEntryHeroCreate())
            {
                OnboardingHeroCreateModal.Show();
                return;
            }

            if (OnboardingSaveBridge.ShouldShowEntryCharacterCreate())
            {
                OnboardingCharacterCreateModal.Show();
                return;
            }

            if (OnboardingSaveBridge.ShouldShowEntryStory())
            {
                IntroStoryModal.Show();
                return;
            }

            if (OnboardingSaveBridge.ShouldShowWelcomeModal())
            {
                OnboardingWelcomeRuntimeBridge.ScheduleShowIfNeeded();
                return;
            }

            CoachMarkRuntimeBridge.ScheduleShowIfNeeded();
        }

        private static void EnsureHost()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            s_instance = host.AddComponent<OnboardingEntryRuntimeBridge>();
        }

        private IEnumerator ShowAfterFrames()
        {
            yield return null;
            yield return null;
            // The studio's logo comes first; the title is made ready when its light fills the screen.
            while (StudioLogoScene.Covers) yield return null;

            if (OnboardingSaveBridge.ShouldShowEntryTitle())
            {
                OnboardingTitleScreenModal.Show();
            }
            else if (OnboardingSaveBridge.ShouldShowEntryHeroCreate())
            {
                OnboardingHeroCreateModal.Show();
            }
            else if (OnboardingSaveBridge.ShouldShowEntryCharacterCreate())
            {
                OnboardingCharacterCreateModal.Show();
            }
        }
    }
}
