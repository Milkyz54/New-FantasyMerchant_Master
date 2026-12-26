namespace FantasyMerchant.UI
{
    /// <summary>Entry points for pickup feedback (§P1-A) — keeps hooks minimal in gameplay files.</summary>
    public static class ItemPickupNotifyBridge
    {
        public static void NotifyMerchantCollected(string itemId, int amount)
        {
            Sounds.SoundDeeds.PicksUp();
            ItemPickupPopup.ShowCollected(itemId, amount);
        }

        public static void NotifyDungeonCollected(string itemId, int amount)
        {
            Sounds.SoundDeeds.PicksUp();
            ItemPickupPopup.ShowCollected(itemId, amount);
        }

        public static void NotifyHeroBagCollected(string itemId, int amount)
        {
            Sounds.SoundDeeds.PicksUp();
            ItemPickupPopup.ShowCollected(itemId, amount);
        }

        public static void NotifyHeroBagFull(string itemId, int amount)
        {
            Sounds.SoundHost.Noise("deny");
            ItemPickupPopup.ShowBagFull(itemId, amount);
        }

        public static void OpenHeroBagFromPickupUi()
        {
            HeroInventoryPanelOpenBridge.ToggleHeroBagPanel();
        }

        public static void ShowBossHeartRecipeHint()
        {
            UIManager.Instance?.ShowPrompt(
                "Boss Heart: visit Zincrae at the Night Market or use Magic Fruit recipes.");
        }
    }
}
