namespace FantasyMerchant.Hero
{
    /// <summary>Suppresses Z attack input while sit-rest owns the key (HS4).</summary>
    public static class HeroSitRestInputGate
    {
        public static bool ShouldSuppressZAttackInput =>
            HeroSitRestSystem.Instance != null && HeroSitRestSystem.Instance.IsSitting;
    }
}
