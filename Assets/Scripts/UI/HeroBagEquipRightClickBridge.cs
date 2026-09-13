using FantasyMerchant.Equipment;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Right-click gear in hero bag (I) — five-slot route (head/ring/shared) or legacy weapon/body (§WC-B).</summary>
    public static class HeroBagEquipRightClickBridge
    {
        public static bool TryHandle(string itemId, int upgradeTier = 0)
        {
            if (HouseWardrobePanel.IsOpen || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!WeaponCraftByHeroRules.TryResolveFiveSlotKind(itemId, out _))
            {
                return false;
            }

            if (HeroFiveSlotEquipBridge.TryEquipFromHeroBag(itemId, upgradeTier, out string message))
            {
                HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
                UIManager.Instance?.ShowPrompt(message);
                return true;
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                UIManager.Instance?.ShowPrompt(message);
            }

            return false;
        }
    }
}
