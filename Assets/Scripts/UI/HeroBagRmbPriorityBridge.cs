using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>§FPF-2: dispatches hero-bag RMB using <see cref="HeroBagRmbPriorityRules"/>.</summary>
    public static class HeroBagRmbPriorityBridge
    {
        public static bool TryHandle(string itemId, int quantity, int upgradeTier, out bool refreshBag)
        {
            refreshBag = false;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            switch (HeroBagRmbPriorityRules.Resolve(itemId))
            {
                case HeroBagRmbPriorityAction.FarmToolEquip:
                    if (FarmToolSystem.TryEquipFromHeroBag(itemId))
                    {
                        refreshBag = true;
                        return true;
                    }

                    return false;

                case HeroBagRmbPriorityAction.SeedEquip:
                    if (ActiveSeedEquipBridge.TryEquipFromHeroBag(itemId))
                    {
                        refreshBag = true;
                        return true;
                    }

                    return false;

                case HeroBagRmbPriorityAction.AnimalFeedEquip:
                    if (ActiveAnimalFeedEquipBridge.TryEquipFromHeroBag(itemId))
                    {
                        refreshBag = true;
                        return true;
                    }

                    return false;

                case HeroBagRmbPriorityAction.FiveSlotEquip:
                    return HeroBagEquipRightClickBridge.TryHandle(itemId, upgradeTier);

                case HeroBagRmbPriorityAction.OpenDetailPanel:
                    ItemDetailPanelOpenBridge.Show(itemId, quantity, upgradeTier);
                    return true;

                default:
                    return false;
            }
        }
    }
}
