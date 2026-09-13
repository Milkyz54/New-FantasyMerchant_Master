namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — block world UI (hints) while Welcome / ENTRY modals are open.</summary>
    public static class OnboardingWelcomeUiBlockRules
    {
        public static bool ShouldBlockWorldInteractionHints =>
            WelcomeModal.IsVisible
            || OnboardingTitleScreenModal.IsVisible
            || OnboardingHeroCreateModal.IsVisible
            || OnboardingCharacterCreateModal.IsVisible;

        public static bool ShouldBlockWorldHotkeys => ShouldBlockWorldInteractionHints;
    }
}
