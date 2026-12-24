namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — block world UI (hints) while Welcome / ENTRY modals, the wedding or a boss scene are open, or the curtain between two places is shut.</summary>
    public static class OnboardingWelcomeUiBlockRules
    {
        public static bool ShouldBlockWorldInteractionHints =>
            WelcomeModal.IsVisible
            || OnboardingTitleScreenModal.IsVisible
            || OnboardingHeroCreateModal.IsVisible
            || OnboardingCharacterCreateModal.IsVisible
            || IntroStoryModal.IsVisible
            || WeddingScene.IsVisible
            || BossIntroScene.IsVisible
            || FantasyMerchant.Map.SceneCurtain.Covers;

        public static bool ShouldBlockWorldHotkeys => ShouldBlockWorldInteractionHints;
    }
}
