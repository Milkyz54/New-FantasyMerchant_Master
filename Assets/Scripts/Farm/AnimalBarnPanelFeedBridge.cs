using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Barn panel Feed — hero bag first, merchant inventory fallback.</summary>
    public static class AnimalBarnPanelFeedBridge
    {
        public static bool TryFeedSlot(string penGuid, int slotIndex, out string failureHint)
        {
            failureHint = "Cannot feed right now.";
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null ||
                string.IsNullOrWhiteSpace(penGuid) ||
                !afs.TryGetPen(penGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 ||
                slotIndex >= pen.slots.Count)
            {
                return false;
            }

            AnimalFarmSlotState slot = pen.slots[slotIndex];
            if (slot == null ||
                string.IsNullOrWhiteSpace(slot.animalDefId) ||
                !ItemDatabase.TryGetAnimalDefinition(slot.animalDefId, out AnimalFarmDefJson def) ||
                def == null ||
                string.IsNullOrWhiteSpace(def.feedItemId))
            {
                return false;
            }

            string feedId = def.feedItemId.Trim();
            if (AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag(penGuid, slotIndex, feedId))
            {
                if (FarmPlotHeroBagBridge.CountItem(feedId) <= 0)
                {
                    ActiveAnimalFeedStore.Clear();
                }

                HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
                return true;
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant != null && afs.TryFeedSlot(penGuid, slotIndex))
            {
                return true;
            }

            failureHint = BuildFailureHint(feedId, slot);
            return false;
        }

        private static string BuildFailureHint(string feedId, AnimalFarmSlotState slot)
        {
            if (slot.lastFedDayIndex >= 0)
            {
                AnimalFarmSystem afs = AnimalFarmSystem.Instance;
                int day = afs != null ? afs.GetCurrentGameDayIndex() : -1;
                if (day >= 0 && slot.lastFedDayIndex == day)
                {
                    return "Already fed today.";
                }
            }

            int heroHave = FarmPlotHeroBagBridge.CountItem(feedId);
            int merchantHave = InventorySystem.Instance != null ? InventorySystem.Instance.GetCount(feedId) : 0;
            if (heroHave < 1 && merchantHave < 1)
            {
                return $"Need {ItemDatabase.GetItemDisplayName(feedId)} (x1) in hero bag [I].";
            }

            return "Cannot feed right now.";
        }
    }
}
