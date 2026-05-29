using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Slot quantity / tier label for hero bag (§HS9b).</summary>
    public static class HeroInventorySlotTierLabelBridge
    {
        public static string FormatQuantityLabel(in HeroItemSlot slot)
        {
            if (slot.IsEmpty)
            {
                return string.Empty;
            }

            int tier = HeroInventoryGearTierStackRules.GetSlotTier(slot);
            string qty = slot.quantity <= 1 ? string.Empty : slot.quantity.ToString();
            if (tier <= 0)
            {
                return qty;
            }

            string tierTag = "+" + tier;
            return string.IsNullOrEmpty(qty) ? tierTag : qty + " " + tierTag;
        }
    }
}
