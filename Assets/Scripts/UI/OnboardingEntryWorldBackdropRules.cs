namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — keep world hidden until Title/Hero/Character entry steps finish.</summary>
    public static class OnboardingEntryWorldBackdropRules
    {
        public static bool ShouldHideWorld =>
            OnboardingSaveBridge.IsTitleSelectionPending
            || OnboardingEntryFlowRules.WouldShowEntryHeroCreate
            || OnboardingEntryFlowRules.WouldShowEntryCharacterCreate
            || OnboardingEntryFlowRules.WouldShowEntryStory;
    }
}
