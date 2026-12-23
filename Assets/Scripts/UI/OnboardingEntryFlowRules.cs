namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — Title → Hero create → Character create → Story → Main (before Welcome / CoachMark).</summary>
    public static class OnboardingEntryFlowRules
    {
        /// <summary>Pure state gate (EditMode-safe). Runtime UI adds <c>Application.isPlaying</c>.</summary>
        public static bool WouldShowEntryTitle =>
            OnboardingSaveBridge.IsTitleSelectionPending;

        public static bool WouldShowEntryHeroCreate =>
            (OnboardingSaveBridge.IsFirstSession || OnboardingSaveBridge.IsForcedHeroSelectionForSession)
            && !OnboardingSaveBridge.IsTitleSelectionPending
            && (OnboardingSaveBridge.IsForcedHeroSelectionForSession
                || (OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.EntryTitleStepId)
                    && !OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.EntryHeroCreateStepId)));

        public static bool WouldShowEntryCharacterCreate =>
            OnboardingSaveBridge.IsFirstSession
            && !OnboardingSaveBridge.IsTitleSelectionPending
            && OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.EntryTitleStepId)
            && OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.EntryHeroCreateStepId)
            && !OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.EntryCharacterCreateStepId);

        /// <summary>The opening story, once, right after the character was made.</summary>
        public static bool WouldShowEntryStory =>
            OnboardingSaveBridge.IsEntryStoryPending && OnboardingSaveBridge.IsEntryFlowComplete();

        public static bool WouldShowWelcomeAfterEntry =>
            OnboardingSaveBridge.IsFirstSession
            && OnboardingSaveBridge.IsEntryFlowComplete()
            && !OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.WelcomeStepId);

        public static bool ShouldScheduleEntryFlow =>
            WouldShowEntryTitle || WouldShowEntryHeroCreate || WouldShowEntryCharacterCreate;

        public static bool ShouldDeferWelcomeUntilEntryComplete =>
            OnboardingSaveBridge.IsFirstSession && !OnboardingSaveBridge.IsEntryFlowComplete();
    }
}
