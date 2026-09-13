using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 — mirror slot affection into <see cref="GameSaveFile.animalAffection"/> without touching SaveSystem.</summary>
    public static class AnimalAffectionSaveBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            file.animalAffection = farm == null ? Array.Empty<AnimalAffectionSnapshot>() : BuildFlatSnapshots(farm);
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file?.animalAffection == null || file.animalAffection.Length == 0)
            {
                return;
            }

            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            if (farm == null)
            {
                return;
            }

            MergeFlatSnapshotsIntoRuntime(farm, file.animalAffection);
        }

        public static AnimalAffectionSnapshot[] BuildFlatSnapshots(AnimalFarmSystem farm)
        {
            if (farm == null)
            {
                return Array.Empty<AnimalAffectionSnapshot>();
            }

            var rows = new List<AnimalAffectionSnapshot>(16);
            IReadOnlyDictionary<string, AnimalPenState> pens = farm.GetPensReadOnly();
            foreach (KeyValuePair<string, AnimalPenState> pair in pens)
            {
                AnimalPenState pen = pair.Value;
                if (pen?.slots == null || string.IsNullOrWhiteSpace(pen.instanceGuid))
                {
                    continue;
                }

                for (int i = 0; i < pen.slots.Count; i++)
                {
                    AnimalFarmSlotState slot = pen.slots[i];
                    if (slot == null ||
                        string.IsNullOrWhiteSpace(slot.animalDefId) ||
                        slot.phase == AnimalFarmSlotPhase.Empty)
                    {
                        continue;
                    }

                    rows.Add(new AnimalAffectionSnapshot
                    {
                        penInstanceGuid = pen.instanceGuid,
                        slotIndex = i,
                        affection = AnimalAffectionRules.ClampAffection(slot.affection)
                    });
                }
            }

            return rows.ToArray();
        }

        public static void MergeFlatSnapshotsIntoRuntime(
            AnimalFarmSystem farm,
            AnimalAffectionSnapshot[] rows)
        {
            if (farm == null || rows == null || rows.Length == 0)
            {
                return;
            }

            for (int r = 0; r < rows.Length; r++)
            {
                AnimalAffectionSnapshot row = rows[r];
                if (row == null || string.IsNullOrWhiteSpace(row.penInstanceGuid))
                {
                    continue;
                }

                if (!farm.TryGetPen(row.penInstanceGuid.Trim(), out AnimalPenState pen) ||
                    row.slotIndex < 0 ||
                    row.slotIndex >= pen.slots.Count)
                {
                    continue;
                }

                AnimalFarmSlotState slot = pen.slots[row.slotIndex];
                if (slot == null ||
                    string.IsNullOrWhiteSpace(slot.animalDefId) ||
                    slot.phase == AnimalFarmSlotPhase.Empty)
                {
                    continue;
                }

                int merged = Mathf.Max(slot.affection, row.affection);
                slot.affection = AnimalAffectionRules.ClampAffection(merged);
            }
        }
    }
}
