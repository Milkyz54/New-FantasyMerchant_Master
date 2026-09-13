using System;

namespace FantasyMerchant.Inventory
{
    [Serializable]
    public struct HeroItemSlot
    {
        public string itemId;
        public int quantity;
        /// <summary>Gear only — stacks with same itemId + tier share a slot (§HS9b).</summary>
        public int upgradeTier;

        public bool IsEmpty => string.IsNullOrWhiteSpace(itemId) || quantity <= 0;

        public static HeroItemSlot Empty => new HeroItemSlot { itemId = string.Empty, quantity = 0 };
    }
}
