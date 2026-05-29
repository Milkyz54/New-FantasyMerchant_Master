namespace FantasyMerchant.UI
{
    /// <summary>Layout rules for <see cref="HeroActiveInventoryPanel"/> (HS6).</summary>
    public static class HeroInventoryPanelUiRules
    {
        public const int GridColumns = 5;
        public const int GridRows = 4;
        public const int TotalSlots = GridColumns * GridRows;
        public const int SlotSizePixels = 72;
        public const int SlotSpacingPixels = 8;

        public static string FormatHeader(string heroId, string heroName)
        {
            string id = string.IsNullOrWhiteSpace(heroId) ? "?" : heroId.Trim();
            string name = string.IsNullOrWhiteSpace(heroName) ? id : heroName.Trim();
            return $"Hero Bag — {name} ({id})";
        }
    }
}
