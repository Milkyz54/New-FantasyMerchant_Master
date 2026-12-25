using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Routes <see cref="UnityEngine.KeyCode.I"/> — active hero bag only (§HS6c).</summary>
    public static class HeroInventoryPanelOpenBridge
    {
        public static void ToggleHeroBagPanel()
        {
            InventoryPanel merchant = InventoryPanel.Instance;
            HeroActiveInventoryPanel hero = HeroActiveInventoryPanel.Instance;

            bool anyOpen = (merchant != null && merchant.IsPanelOpen) ||
                (hero != null && hero.IsPanelOpen);

            if (anyOpen)
            {
                CloseAll();
                return;
            }

            merchant?.Close();
            HeroInventoryLegacyMerchantMigrateBridge.MigrateToActiveHeroIfNeeded();
            hero?.Open();
        }

        /// <summary>The bags and the pages that open from them.</summary>
        public static void CloseAll()
        {
            InventoryPanel.Instance?.Close();
            HeroActiveInventoryPanel.Instance?.Close();
            HeroDetailPanelOpenBridge.Close();
            ItemDetailPanelOpenBridge.Close();
        }
    }
}
