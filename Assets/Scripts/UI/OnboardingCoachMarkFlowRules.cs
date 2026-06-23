namespace FantasyMerchant.UI
{
    /// <summary>§P2-A slice 2 — CoachMark gate (EditMode-safe <see cref="WouldShowCoachMark"/>).</summary>
    public static class OnboardingCoachMarkFlowRules
    {
        public static bool WouldShowCoachMark =>
            OnboardingSaveBridge.IsEntryFlowComplete()
            && !OnboardingSaveBridge.IsCoachMarkComplete()
            && !OnboardingEntryFlowRules.ShouldScheduleEntryFlow;

        public static bool ShouldScheduleCoachMark =>
            WouldShowCoachMark;
    }
}
