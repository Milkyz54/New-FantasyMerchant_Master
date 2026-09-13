using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using UnityEngine;
namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — open Robin farm decoration catalog via <see cref="NpcShopPanel"/>.</summary>
    public static class FarmRobinDecorationShopOpenBridge
    {
        public static void TryOpenRobinFarmDecorationShop()
        {
            UiEventSystemEnsure.EnsureExists();
            ItemDatabase.EnsureLoaded();
            EnsureNpcShopPanel();

            NpcShopPanel panel = NpcShopPanel.Instance;
            if (panel == null)
            {
                return;
            }

            NpcShopWanderPauseBridge.PendingMerchantAnchor = FindRobinTransform();
            panel.Open(NpcMerchantShopKind.RobinFarmDecorationShop);
        }

        public static bool IsRobinFarmDecorationShopOpen()
        {
            NpcShopPanel panel = NpcShopPanel.Instance;
            return panel != null
                && panel.gameObject.activeInHierarchy
                && panel.ActiveMerchantKind == NpcMerchantShopKind.RobinFarmDecorationShop;
        }

        public static void TryCloseRobinFarmDecorationShop()
        {
            if (!IsRobinFarmDecorationShopOpen())
            {
                return;
            }

            NpcShopPanel.Instance?.Close();
        }

        private static Transform FindRobinTransform()
        {
            ConstructionShopNpc robin =
                Object.FindFirstObjectByType<ConstructionShopNpc>(FindObjectsInactive.Include);
            return robin != null ? robin.transform : null;
        }

        private static void EnsureNpcShopPanel()
        {
            if (NpcShopPanel.Instance != null)
            {
                return;
            }

            NpcShopPanel existing = Object.FindFirstObjectByType<NpcShopPanel>(FindObjectsInactive.Include);
            if (existing != null)
            {
                return;
            }

            new GameObject(nameof(NpcShopPanel)).AddComponent<NpcShopPanel>();
        }
    }
}
