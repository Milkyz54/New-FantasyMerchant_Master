namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — block world UI (hints) while Welcome / ENTRY modals, the wedding, a boss scene or the drawing of a hero, the Esc menu, the settings, the recipe book or the achievements are open, or the curtain between two places is shut.</summary>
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
            || SummonScene.IsVisible
            || FantasyMerchant.Sea.SeaNow.Telling
            || MenuPause.Held
            || FantasyMerchant.Map.SceneCurtain.Covers;

        public static bool ShouldBlockWorldHotkeys => ShouldBlockWorldInteractionHints;
    }
}
