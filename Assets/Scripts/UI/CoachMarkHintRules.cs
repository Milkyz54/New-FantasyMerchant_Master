using System;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// How long a tutorial hint stays on the screen, and what "Skip tutorial" does (owner, 2026-12-25). The steps themselves go on in
    /// the background either way: on the first day the shops open because step 2 is the running one.
    /// </summary>
    public static class CoachMarkHintRules
    {
        public const float LeastSeconds = 5f, MostSeconds = 8f, SecondsPerWord = .25f;
        public const string HintsOffStepId = "coach_hints_off";

        /// <summary>Five seconds, and a little more for the long ones.</summary>
        public static float Seconds(string message)
        {
            int words = string.IsNullOrWhiteSpace(message)
                ? 0
                : message.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;
            return Mathf.Clamp(words * SecondsPerWord, LeastSeconds, MostSeconds);
        }

        /// <summary>Nothing the player does ends the last step, so it is done once it has been read. All others wait for the deed.</summary>
        public static bool DoneOnceRead(int step) => step == OnboardingCoachMarkStepRules.StepCount;

        public static bool HintsWanted => !OnboardingSaveBridge.IsStepCompleted(HintsOffStepId);

        public static void TurnOff() => OnboardingSaveBridge.CompleteStep(HintsOffStepId);

        /// <summary>From the settings page: the hint of the running step comes back.</summary>
        public static void TurnOn() => OnboardingSaveBridge.ReopenStep(HintsOffStepId);
    }
}
