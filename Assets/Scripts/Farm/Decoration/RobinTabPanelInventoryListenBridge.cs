using FantasyMerchant.House;

namespace FantasyMerchant.Farm
{
    /// <summary>Refresh Tab panel when house virtual inventory changes (buy / pick up / remove).</summary>
    public static class RobinTabPanelInventoryListenBridge
    {
        private static bool s_registered;

        public static void EnsureRegistered()
        {
            if (s_registered)
            {
                return;
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys == null)
            {
                return;
            }

            sys.OnInventoryChanged += OnHouseInventoryChanged;
            s_registered = true;
        }

        private static void OnHouseInventoryChanged()
        {
            RobinTabPanelRefreshBridge.RefreshIfOpen();
        }
    }
}
