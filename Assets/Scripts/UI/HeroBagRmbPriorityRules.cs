using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>§FPF-2: hero-bag RMB routing — FarmTool → equip · Seed → hold · Equipment → detail or five-slot equip.</summary>
    public enum HeroBagRmbPriorityAction
    {
        None = 0,
        FarmToolEquip = 1,
        SeedEquip = 2,
        AnimalFeedEquip = 5,
        FiveSlotEquip = 3,
        OpenDetailPanel = 4
    }

    public static class HeroBagRmbPriorityRules
    {
        public static HeroBagRmbPriorityAction Resolve(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return HeroBagRmbPriorityAction.None;
            }

            string trimmed = itemId.Trim();

            if (FarmToolEquipRules.IsEquippableFarmTool(trimmed)
                || ItemTypeRules.TryGetFarmToolSubType(trimmed, out _))
            {
                return HeroBagRmbPriorityAction.FarmToolEquip;
            }

            if (ActiveSeedEquipRules.IsPlantableSeed(trimmed))
            {
                return HeroBagRmbPriorityAction.SeedEquip;
            }

            if (ActiveAnimalFeedEquipRules.IsHoldableAnimalFeed(trimmed))
            {
                return HeroBagRmbPriorityAction.AnimalFeedEquip;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(trimmed, out ItemDbEntry entry))
            {
                return HeroBagRmbPriorityAction.None;
            }

            if (ItemTypeRules.ResolveItemType(entry) == ItemType.Equipment)
            {
                if (WeaponCraftByHeroRules.TryResolveFiveSlotKind(trimmed, out _))
                {
                    return HeroBagRmbPriorityAction.FiveSlotEquip;
                }

                return HeroBagRmbPriorityAction.OpenDetailPanel;
            }

            return HeroBagRmbPriorityAction.None;
        }
    }
}
