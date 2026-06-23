using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>Return removed pen livestock to hero bag (§HS6c); fallback merchant storage if bag full.</summary>
    public static class AnimalFarmRemoveToHeroBagBridge
    {
        public static bool TryReturnRemovedAnimal(string animalItemId)
        {
            if (string.IsNullOrWhiteSpace(animalItemId))
            {
                return false;
            }

            string id = animalItemId.Trim();
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv != null)
            {
                string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
                if (heroInv.TryAddItem(heroId, id, 1))
                {
                    return true;
                }
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant != null)
            {
                merchant.AddItem(id, 1);
                return true;
            }

            return false;
        }
    }
}
