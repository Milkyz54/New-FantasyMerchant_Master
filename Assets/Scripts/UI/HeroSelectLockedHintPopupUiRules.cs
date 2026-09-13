namespace FantasyMerchant.UI
{
    /// <summary>3s center popup when tapping [Unlock] on locked hero (§HS13).</summary>
    public static class HeroSelectLockedHintPopupUiRules
    {
        public const float DisplaySeconds = 3f;
        public const float FadeOutSeconds = 0.25f;

        public static string ResolveMessage()
        {
            return HeroSelectPanelUiRules.LockedHeroHintEnglish;
        }
    }
}
