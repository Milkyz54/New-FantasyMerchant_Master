using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>AF001 pen slot cap — max 4 livestock per pen (design + BuildingDB).</summary>
    public static class LivestockPenCapacityRules
    {
        public const int Af001MaxAnimalsPerPen = 4;

        public static int ResolveSlotCapacity(string buildingId, int buildingDbCapacity)
        {
            int cap = Mathf.Max(1, buildingDbCapacity);
            if (string.Equals(
                    buildingId,
                    AnimalFarmSystem.LivestockPenBuildingId,
                    System.StringComparison.OrdinalIgnoreCase))
            {
                return Mathf.Min(cap, Af001MaxAnimalsPerPen);
            }

            return cap;
        }

        public static int CountOccupiedSlots(AnimalPenState pen)
        {
            if (pen?.slots == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < pen.slots.Count; i++)
            {
                AnimalFarmSlotState s = pen.slots[i];
                if (s != null &&
                    !string.IsNullOrWhiteSpace(s.animalDefId) &&
                    s.phase != AnimalFarmSlotPhase.Empty)
                {
                    count++;
                }
            }

            return count;
        }

        public static bool IsPenFull(AnimalPenState pen)
        {
            if (pen?.slots == null)
            {
                return true;
            }

            int max = ResolveSlotCapacity(pen.buildingId, pen.slots.Count);
            return CountOccupiedSlots(pen) >= max;
        }

        public static bool CanAssignToSlot(AnimalPenState pen, int slotIndex)
        {
            if (pen?.slots == null || slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return false;
            }

            int maxSlots = ResolveSlotCapacity(pen.buildingId, pen.slots.Count);
            if (slotIndex >= maxSlots)
            {
                return false;
            }

            AnimalFarmSlotState slot = pen.slots[slotIndex];
            if (slot == null ||
                slot.phase != AnimalFarmSlotPhase.Empty ||
                !string.IsNullOrWhiteSpace(slot.animalDefId))
            {
                return false;
            }

            return CountOccupiedSlots(pen) < maxSlots;
        }
    }
}
