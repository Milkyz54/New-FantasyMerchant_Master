using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Keep Tab panel canvas above Robin shop when shop open/close toggles.</summary>
    public static class RobinShopTabPanelLayerSyncBridge
    {
        public static void SyncTabPanelLayerForRobinShop()
        {
            FarmDecorationPanel panel = FarmDecorationPanel.Instance;
            if (panel == null)
            {
                return;
            }

            Canvas canvas = panel.GetComponent<Canvas>();
            RobinTabPanelLayerBridge.ApplyForCurrentContext(canvas);
        }
    }
}
