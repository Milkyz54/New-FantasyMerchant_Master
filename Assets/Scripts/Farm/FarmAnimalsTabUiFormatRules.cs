using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>Display strings for warehouse Animals tab — shorter labels, slot numbers.</summary>
    public static class FarmAnimalsTabUiFormatRules
    {
        public static string FormatPenHeader(int penNumberOneBased, AnimalPenState pen)
        {
            int occupied = CountOccupiedSlots(pen);
            int cap = LivestockPenCapacityRules.Af001MaxAnimalsPerPen;
            return $"Pen {penNumberOneBased} · {occupied}/{cap} animals";
        }

        public static string FormatSlotLine(int slotIndexOneBased, AnimalFarmSlotState slot)
        {
            string prefix = $"#{slotIndexOneBased}";
            if (slot == null ||
                string.IsNullOrWhiteSpace(slot.animalDefId) ||
                slot.phase == AnimalFarmSlotPhase.Empty)
            {
                return $"{prefix} · Empty — tap Add to choose from bag";
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetAnimalDefinition(slot.animalDefId, out AnimalFarmDefJson def) || def == null)
            {
                return $"{prefix} · {slot.animalDefId} (unknown)";
            }

            int need = ItemDatabase.GetAnimalProductionGameDays(def);
            string name = ItemDatabase.GetAnimalDisplayName(def);
            string bond = AnimalAffectionUiFormatRules.FormatWarehouseBond(slot.affection);
            switch (slot.phase)
            {
                case AnimalFarmSlotPhase.IdleNeedsFeed:
                    return $"{prefix} · {name} · needs feed (0/{need}) · {bond}";
                case AnimalFarmSlotPhase.Producing:
                    return $"{prefix} · {name} · fed {slot.productionDaysAccumulated}/{need} · {bond}";
                case AnimalFarmSlotPhase.ReadyToCollect:
                    return $"{prefix} · {name} · ready to collect · {bond}";
                default:
                    return $"{prefix} · {name} · {slot.phase} · {bond}";
            }
        }

        public static int CountOccupiedSlots(AnimalPenState pen)
        {
            if (pen?.slots == null)
            {
                return 0;
            }

            int n = 0;
            for (int i = 0; i < pen.slots.Count; i++)
            {
                AnimalFarmSlotState s = pen.slots[i];
                if (s != null &&
                    !string.IsNullOrWhiteSpace(s.animalDefId) &&
                    s.phase != AnimalFarmSlotPhase.Empty)
                {
                    n++;
                }
            }

            return n;
        }
    }
}
