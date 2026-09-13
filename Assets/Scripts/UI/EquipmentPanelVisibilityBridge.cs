namespace FantasyMerchant.UI
{
    /// <summary>Canvas sort order when <see cref="EquipmentPanel"/> is open (above hero bag I).</summary>
    public static class EquipmentPanelVisibilityBridge
    {
        public const int SortOrderWhenOpen = short.MaxValue - 4;
        public const int SortOrderWhenClosed = short.MaxValue - 20;
    }
}
