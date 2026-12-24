using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.1 — เปิดร้าน Noland ให้มี EventSystem, panel, ItemDB ก่อนโชว์ UI.</summary>
    public static class LakeNolandShopOpenGuard
    {
        public static void OpenNolandShop(Component merchant = null)
        {
            UiEventSystemEnsure.EnsureExists();
            ItemDatabase.EnsureLoaded();
            EnsureNpcShopPanel();

            if (NpcShopPanel.Instance == null)
            {
                return;
            }

            NpcShopPanel.Instance.Open(NpcMerchantShopKind.NolandFishingShop);
            NpcShopPanel.Instance.KeepNear(merchant);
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
