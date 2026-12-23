namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — block world UI (hints) while Welcome / ENTRY modals or the wedding are open.</summary>
    public static class OnboardingWelcomeUiBlockRules
    {
        public static bool ShouldBlockWorldInteractionHints =>
            WelcomeModal.IsVisible
            || OnboardingTitleScreenModal.IsVisible
            || OnboardingHeroCreateModal.IsVisible
            || OnboardingCharacterCreateModal.IsVisible
            || IntroStoryModal.IsVisible
            || WeddingScene.IsVisible;

        public static bool ShouldBlockWorldHotkeys => ShouldBlockWorldInteractionHints;
    }
}
