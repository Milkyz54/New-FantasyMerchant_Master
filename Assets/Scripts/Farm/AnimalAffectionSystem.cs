using System.Collections.Generic;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 affection mutations — pet +1, unfed streak decay, feed reset.</summary>
    public static class AnimalAffectionSystem
    {
        public static bool TryPetSlot(string penGuid, int slotIndex)
        {
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            if (farm == null ||
                !farm.TryGetPen(penGuid, out AnimalPenState pen) ||
                slotIndex < 0 ||
                slotIndex >= pen.slots.Count)
            {
                return false;
            }

            AnimalFarmSlotState slot = pen.slots[slotIndex];
            if (slot == null ||
                string.IsNullOrWhiteSpace(slot.animalDefId) ||
                slot.phase == AnimalFarmSlotPhase.Empty)
            {
                return false;
            }

            slot.affection = AnimalAffectionRules.ClampAffection(slot.affection + AnimalAffectionRules.PetGain);
            return true;
        }

        public static void NotifyFed(AnimalFarmSlotState slot)
        {
            if (slot == null)
            {
                return;
            }

            slot.consecutiveUnfedDays = 0;
        }

        public static void ResetSlotAffection(AnimalFarmSlotState slot)
        {
            if (slot == null)
            {
                return;
            }

            slot.affection = 0;
            slot.consecutiveUnfedDays = 0;
        }

        public static void ApplyMorningTick(AnimalFarmSystem farm, int totalDaysElapsed)
        {
            if (farm == null)
            {
                return;
            }

            IReadOnlyDictionary<string, AnimalPenState> pens = farm.GetPensReadOnly();
            foreach (KeyValuePair<string, AnimalPenState> pair in pens)
            {
                AnimalPenState pen = pair.Value;
                if (pen?.slots == null)
                {
                    continue;
                }

                for (int i = 0; i < pen.slots.Count; i++)
                {
                    ApplyMorningTickForSlot(pen.slots[i], totalDaysElapsed);
                }
            }
        }

        public static void ApplyMorningTickForSlot(AnimalFarmSlotState slot, int totalDaysElapsed)
        {
            if (slot == null ||
                string.IsNullOrWhiteSpace(slot.animalDefId) ||
                slot.phase == AnimalFarmSlotPhase.Empty)
            {
                return;
            }

            int yesterday = totalDaysElapsed - 1;
            if (slot.lastFedDayIndex == yesterday)
            {
                slot.consecutiveUnfedDays = 0;
                slot.affection = AnimalAffectionRules.ClampAffection(slot.affection);
                return;
            }

            int beforeAffection = slot.affection;
            slot.consecutiveUnfedDays = UnityEngine.Mathf.Max(0, slot.consecutiveUnfedDays + 1);
            if (slot.consecutiveUnfedDays == AnimalAffectionRules.UnfedDaysBeforeDecay)
            {
                AnimalAffectionDailySummaryBridge.RecordUnfedStreakWarning(slot.animalDefId, slot.consecutiveUnfedDays);
            }

            if (AnimalAffectionRules.ShouldApplyUnfedDecay(slot.consecutiveUnfedDays))
            {
                slot.affection = AnimalAffectionRules.ApplyUnfedDecay(slot.affection);
                if (slot.affection < beforeAffection)
                {
                    AnimalAffectionDailySummaryBridge.RecordUnfedDecay(
                        slot.animalDefId,
                        beforeAffection,
                        slot.affection,
                        slot.consecutiveUnfedDays);
                }
            }
            else
            {
                slot.affection = AnimalAffectionRules.ClampAffection(slot.affection);
            }
        }
    }
}
