namespace FantasyMerchant.Farm
{
    /// <summary>§A-2 layout for the hand/tool slot row on <see cref="FantasyMerchant.UI.HeroActiveInventoryPanel"/>.</summary>
    public static class FarmToolSlotLayoutRules
    {
        public const int SlotSizePixels = 72;
        public const float RowHeightPixels = 76f;
        /// <summary>Below header (44) + Character Details row (~84).</summary>
        public const float RowOffsetFromTop = 88f;
        public const float StatusLineGapPixels = 10f;
        public const float GridTopGapBelowHandRow = 12f;
        /// <summary>Bag grid top edge — below header, Details, and Hand row.</summary>
        public const float GridTopOffsetFromPanelTop = RowOffsetFromTop + RowHeightPixels + GridTopGapBelowHandRow;
        public const float PanelHorizontalPaddingPixels = 48f;
        /// <summary>Extra width so footer hint wraps to fewer lines.</summary>
        public const float PanelExtraWidthPixels = 64f;
        public const float BottomHintHeightPixels = 56f;
        public const float BottomHintOffsetPixels = 12f;
        public const float BottomMarginPixels = 14f;

        public static float ComputePanelHeight(float gridHeightPixels)
        {
            return GridTopOffsetFromPanelTop + gridHeightPixels
                + BottomHintOffsetPixels + BottomHintHeightPixels + BottomMarginPixels;
        }

        public static float ComputePanelWidth(float gridWidthPixels)
        {
            return gridWidthPixels + PanelHorizontalPaddingPixels + PanelExtraWidthPixels;
        }

        /// <summary>Matches centered bag grid left edge inside the panel.</summary>
        public static float ComputeGridLeftInsetPixels()
        {
            return (PanelHorizontalPaddingPixels + PanelExtraWidthPixels) * 0.5f;
        }
    }
}
