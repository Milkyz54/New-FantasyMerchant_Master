using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    /// <summary>Ensures <see cref="EquipmentSystem"/> item DB is loaded before equip (§HS9).</summary>
    public static class EquipmentSystemRuntimeEnsureBridge
    {
        public static void EnsureEquipDataLoaded()
        {
            EquipmentSystem.Instance?.EnsureEquipDataLoaded();
        }
    }
}
