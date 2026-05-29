namespace FantasyMerchant.Economy
{
    /// <summary>Editor / test reset — Shop Level back to Lv.1 (MP4).</summary>
    public static class MerchantProgressionEditorResetBridge
    {
        public static bool TryResetToLevelOne()
        {
            MerchantProgressionSystem system = MerchantProgressionSystem.Instance;
            if (system == null)
            {
                return false;
            }

            MerchantProgressionSaveBridge.ClearForTests();
            MerchantExpMilestoneStore.ClearForTests();
            system.SetTotalExp(MerchantProgressionSeedBridge.InitialTotalExp, syncPlayerLevel: true);
            return true;
        }
    }
}
