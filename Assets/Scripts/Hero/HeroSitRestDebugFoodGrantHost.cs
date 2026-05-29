namespace FantasyMerchant.Hero
{
    /// <summary>Legacy HS4 debug host — superseded by <see cref="HeroInventoryDebugGrantHost"/> (HS6).</summary>
    public static class HeroSitRestDebugFoodGrantHost
    {
        public static void ResetForTests()
        {
            HeroInventoryDebugGrantHost.ResetForTests();
        }
    }
}
