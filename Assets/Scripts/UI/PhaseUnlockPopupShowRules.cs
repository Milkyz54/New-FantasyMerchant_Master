using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-C — when to show PhaseUnlockPopup (not on title/entry or save restore).</summary>
    public static class PhaseUnlockPopupShowRules
    {
        public static string StepId(GamePhase phase) => "phase_unlock_popup_" + (int)phase;

        public static bool ShouldShow(GamePhase phase)
        {
            if (phase <= GamePhase.Phase1)
            {
                return false;
            }

            if (PhaseUnlockPopupRestoreSuppressBridge.IsSuppressed)
            {
                return false;
            }

            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldInteractionHints)
            {
                return false;
            }

            return !OnboardingSaveBridge.IsStepCompleted(StepId(phase));
        }

        public static bool ShouldMarkSeenSilently(GamePhase phase)
        {
            if (phase <= GamePhase.Phase1)
            {
                return false;
            }

            return PhaseUnlockPopupRestoreSuppressBridge.IsSuppressed
                || OnboardingWelcomeUiBlockRules.ShouldBlockWorldInteractionHints;
        }
    }
}
