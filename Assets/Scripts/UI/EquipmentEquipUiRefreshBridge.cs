namespace FantasyMerchant.UI
{
    /// <summary>Refreshes hero bag (I) and equipment (Q) UIs after equip changes.</summary>
    public static class EquipmentEquipUiRefreshBridge
    {
        public static void RefreshOpenPanels()
        {
            HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
        }
    }
}
