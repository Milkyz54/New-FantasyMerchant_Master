using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§OB1/§OB2 — onboarding state in <see cref="GameSaveFile"/> only (FIX-3).</summary>
    public static class OnboardingSaveBridge
    {
        public const string WelcomeStepId = "welcome_seen";
        public const string EntryTitleStepId = "entry_title_seen";
        public const string EntryHeroCreateStepId = "entry_hero_created";
        public const string EntryCharacterCreateStepId = "entry_character_created";
        public const string CoachMarkCompleteStepId = "coach_mark_complete";
        public const int CoachMarkStepCount = OnboardingCoachMarkStepRules.StepCount;

        private static bool s_isFirstSession = true;
        private static bool s_titleSelectionPending = true;
        private static bool s_forceHeroSelectionForSession;
        private static bool s_storyPending;
        private static string[] s_completedSteps = Array.Empty<string>();
        private static string[] s_unlockedPanels = Array.Empty<string>();

        public static bool IsFirstSession => s_isFirstSession;

        public static IReadOnlyList<string> CompletedSteps => s_completedSteps;

        public static IReadOnlyList<string> UnlockedPanels => s_unlockedPanels;

        public static void ResetForTests()
        {
            s_isFirstSession = true;
            s_titleSelectionPending = true;
            s_forceHeroSelectionForSession = false;
            s_storyPending = false;
            s_completedSteps = Array.Empty<string>();
            s_unlockedPanels = Array.Empty<string>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ResetForTests();
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            s_isFirstSession = file.isFirstSession;
            s_completedSteps = file.completedOnboardingSteps ?? Array.Empty<string>();
            s_unlockedPanels = file.unlockedPanels ?? Array.Empty<string>();
        }

        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            file.isFirstSession = s_isFirstSession;
            file.completedOnboardingSteps = CloneArray(s_completedSteps);
            file.unlockedPanels = CloneArray(s_unlockedPanels);
        }

        public static bool IsEntryFlowComplete()
        {
            return !s_isFirstSession
                || (IsStepCompleted(EntryTitleStepId)
                    && IsStepCompleted(EntryHeroCreateStepId)
                    && IsStepCompleted(EntryCharacterCreateStepId));
        }

        public static bool ShouldShowEntryTitle()
        {
            return Application.isPlaying && OnboardingEntryFlowRules.WouldShowEntryTitle;
        }

        public static bool ShouldShowEntryHeroCreate()
        {
            return Application.isPlaying && OnboardingEntryFlowRules.WouldShowEntryHeroCreate;
        }

        public static bool ShouldShowEntryCharacterCreate()
        {
            return Application.isPlaying && OnboardingEntryFlowRules.WouldShowEntryCharacterCreate;
        }

        public static bool ShouldShowWelcomeModal()
        {
            return Application.isPlaying && OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry;
        }

        public static bool ShouldShowCoachMark()
        {
            return Application.isPlaying && OnboardingCoachMarkFlowRules.ShouldScheduleCoachMark;
        }

        public static string CoachMarkStepId(int step) => "coach_step_" + step;

        public static int GetActiveCoachMarkStep()
        {
            if (IsStepCompleted(CoachMarkCompleteStepId))
            {
                return 0;
            }

            for (int i = 1; i <= CoachMarkStepCount; i++)
            {
                if (!IsStepCompleted(CoachMarkStepId(i)))
                {
                    return i;
                }
            }

            return 0;
        }

        public static bool IsCoachMarkComplete() => GetActiveCoachMarkStep() == 0;

        public static void MarkCoachMarkStepCompleted(int step)
        {
            if (step < 1 || step > CoachMarkStepCount)
            {
                return;
            }

            CompleteStep(CoachMarkStepId(step));
        }

        public static void MarkCoachMarkComplete()
        {
            for (int i = 1; i <= CoachMarkStepCount; i++)
            {
                CompleteStep(CoachMarkStepId(i));
            }

            CompleteStep(CoachMarkCompleteStepId);
            MarkWelcomeSeen();
        }

        public static void MarkEntryTitleSeen()
        {
            CompleteStep(EntryTitleStepId);
            s_titleSelectionPending = false;
        }

        public static void MarkEntryHeroCreated()
        {
            CompleteStep(EntryHeroCreateStepId);
            s_forceHeroSelectionForSession = false;
        }

        public static void MarkEntryCharacterCreated()
        {
            CompleteStep(EntryCharacterCreateStepId);
            MarkWelcomeSeen();
            s_storyPending = true;
        }

        /// <summary>The opening story waits to be told: only in the session in which the character was made, so old saves never see it.</summary>
        public static bool IsEntryStoryPending => s_storyPending;

        public static void MarkEntryStoryTold()
        {
            s_storyPending = false;
        }

        public static bool ShouldShowEntryStory()
        {
            return Application.isPlaying && OnboardingEntryFlowRules.WouldShowEntryStory;
        }

        public static void MarkWelcomeSeen()
        {
            s_isFirstSession = false;
            CompleteStep(WelcomeStepId);
        }

        public static bool IsTitleSelectionPending => s_titleSelectionPending;

        public static void ForceTitleSelectionForSession()
        {
            s_titleSelectionPending = true;
        }

        public static void CompleteTitleSelectionForSession()
        {
            s_titleSelectionPending = false;
        }

        public static bool IsForcedHeroSelectionForSession => s_forceHeroSelectionForSession;

        public static void ForceHeroSelectionForSession()
        {
            s_forceHeroSelectionForSession = true;
        }

        public static bool IsStepCompleted(string stepId)
        {
            if (string.IsNullOrWhiteSpace(stepId) || s_completedSteps == null)
            {
                return false;
            }

            for (int i = 0; i < s_completedSteps.Length; i++)
            {
                if (string.Equals(s_completedSteps[i], stepId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static void CompleteStep(string stepId)
        {
            if (string.IsNullOrWhiteSpace(stepId) || IsStepCompleted(stepId))
            {
                return;
            }

            var list = new List<string>(s_completedSteps ?? Array.Empty<string>()) { stepId.Trim() };
            s_completedSteps = list.ToArray();
        }

        public static void ReopenStep(string stepId)
        {
            s_completedSteps = Array.FindAll(s_completedSteps ?? Array.Empty<string>(), s => !string.Equals(s, stepId, StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsPanelUnlocked(string panelKey)
        {
            if (string.IsNullOrWhiteSpace(panelKey) || s_unlockedPanels == null)
            {
                return false;
            }

            for (int i = 0; i < s_unlockedPanels.Length; i++)
            {
                if (string.Equals(s_unlockedPanels[i], panelKey, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static void UnlockPanel(string panelKey)
        {
            if (string.IsNullOrWhiteSpace(panelKey))
            {
                return;
            }

            for (int i = 0; i < s_unlockedPanels.Length; i++)
            {
                if (string.Equals(s_unlockedPanels[i], panelKey, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            var list = new List<string>(s_unlockedPanels ?? Array.Empty<string>()) { panelKey.Trim() };
            s_unlockedPanels = list.ToArray();
        }

        private static string[] CloneArray(string[] source)
        {
            if (source == null || source.Length == 0)
            {
                return Array.Empty<string>();
            }

            var copy = new string[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }
    }
}
