using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>Assign livestock from active hero bag into pens (§HS6c).</summary>
    public static class AnimalFarmHeroBagBridge
    {
        public static bool TryAssignAnimalToSlotFromHeroBag(string instanceGuid, int slotIndex, string animalItemId)
        {
            ItemDatabase.EnsureLoaded();
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (afs == null || heroInv == null || string.IsNullOrWhiteSpace(animalItemId))
            {
                return false;
            }

            if (!ItemDatabase.TryGetAnimalDefinition(animalItemId, out AnimalFarmDefJson def) || def == null)
            {
                return false;
            }

            string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            string id = def.id.Trim();
            if (heroInv.CountItem(heroId, id) < 1)
            {
                return false;
            }

            if (!heroInv.TryRemoveItem(heroId, id, 1))
            {
                return false;
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant == null)
            {
                heroInv.TryAddItem(heroId, id, 1);
                return false;
            }

            merchant.AddItem(id, 1);
            bool assigned = afs.TryAssignAnimalToSlot(instanceGuid, slotIndex, id);
            if (!assigned)
            {
                merchant.RemoveItem(id, 1);
                heroInv.TryAddItem(heroId, id, 1);
            }

            return assigned;
        }
    }
}
