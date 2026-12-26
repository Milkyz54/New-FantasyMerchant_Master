using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>When true, world interaction hints must hide (§P1-B.2 / OB-T08).</summary>
    public static class InteractionHintSuppressRules
    {
        public static bool ShouldSuppressHints(bool dialogueOpen, bool heroBagOpen, bool merchantBagOpen, bool trashOpen, bool npcShopOpen, bool farmPanelOpen)
        {
            return dialogueOpen || heroBagOpen || merchantBagOpen || trashOpen || npcShopOpen || farmPanelOpen;
        }

        public static bool ShouldSuppressHintsRuntime()
        {
            bool dialogue = DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen;
            bool heroBag = HeroActiveInventoryPanel.Instance != null && HeroActiveInventoryPanel.Instance.IsPanelOpen;
            bool merchantBag = InventoryPanel.Instance != null && InventoryPanel.Instance.IsPanelOpen;
            bool trash = TrashPanel.Instance != null && TrashPanel.Instance.IsPanelOpen;
            bool npcShop = NpcShopPanel.Instance != null && NpcShopPanel.Instance.gameObject.activeInHierarchy;
            bool farm = IsFarmPanelVisible();
            bool farmDeco = FarmDecorationPanelVisibilityRules.IsOpen;
            bool dailySummary = DailySummaryPanelVisibilityBridge.IsOpen;
            bool constructionShop = DecorationShopPanelVisibilityRules.IsAnyOpen;
            bool wardrobe = FantasyMerchant.House.HouseWardrobePanel.IsOpen;
            return ShouldSuppressHints(dialogue, heroBag, merchantBag, trash, npcShop, farm)
                || farmDeco
                || dailySummary
                || constructionShop
                || wardrobe
                || InteractionHintWeddingNpcRules.IsPanelOpen()
                || OnboardingWelcomeUiBlockRules.ShouldBlockWorldInteractionHints;
        }

        private static bool IsFarmPanelVisible()
        {
            FarmPanel panel = UnityEngine.Object.FindFirstObjectByType<FarmPanel>(UnityEngine.FindObjectsInactive.Include);
            return panel != null && panel.IsOpen;
        }
    }
}
