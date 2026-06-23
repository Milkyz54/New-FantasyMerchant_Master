using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Hero-bag livestock candidates for pen slot assignment.</summary>
    public static class FarmAnimalsTabLivestockCandidateRules
    {
        public readonly struct LivestockCandidate
        {
            public readonly string AnimalDefId;
            public readonly string DisplayName;
            public readonly int BagCount;

            public LivestockCandidate(string animalDefId, string displayName, int bagCount)
            {
                AnimalDefId = animalDefId ?? string.Empty;
                DisplayName = displayName ?? string.Empty;
                BagCount = bagCount;
            }

            public string PickerLabel => $"{DisplayName} ×{BagCount}";
        }

        public static List<LivestockCandidate> CollectHeroBagLivestockCandidates()
        {
            ItemDatabase.EnsureLoaded();
            var candidates = new List<LivestockCandidate>(8);
            var seen = new HashSet<string>(StringComparer.Ordinal);

            void TryAdd(AnimalFarmDefJson def)
            {
                if (def == null || string.IsNullOrWhiteSpace(def.id))
                {
                    return;
                }

                string id = def.id.Trim();
                if (!seen.Add(id))
                {
                    return;
                }

                int count = FarmPlotHeroBagBridge.CountItem(id);
                if (count <= 0)
                {
                    return;
                }

                candidates.Add(new LivestockCandidate(
                    id,
                    ItemDatabase.GetAnimalDisplayName(def),
                    count));
            }

            IReadOnlyList<AnimalFarmDefJson> defs = ItemDatabase.GetAnimalDefinitions();
            for (int i = 0; i < defs.Count; i++)
            {
                TryAdd(defs[i]);
            }

            List<ItemDbEntry> items = ItemDatabase.GetAllItemEntriesSnapshot();
            for (int i = 0; i < items.Count; i++)
            {
                ItemDbEntry e = items[i];
                if (e == null ||
                    string.IsNullOrWhiteSpace(e.id) ||
                    !string.Equals(e.category, "animal_livestock", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (FarmPlotHeroBagBridge.CountItem(e.id) <= 0)
                {
                    continue;
                }

                if (ItemDatabase.TryGetAnimalDefinition(e.id, out AnimalFarmDefJson byItem) && byItem != null)
                {
                    TryAdd(byItem);
                }
            }

            candidates.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return candidates;
        }

        public static bool TryAssignToSlot(string penGuid, int slotIndex, string animalDefId, out string placedName)
        {
            placedName = string.Empty;
            if (string.IsNullOrWhiteSpace(animalDefId))
            {
                return false;
            }

            if (AnimalFarmHeroBagBridge.TryAssignAnimalToSlotFromHeroBag(penGuid, slotIndex, animalDefId.Trim()))
            {
                ItemDatabase.EnsureLoaded();
                if (ItemDatabase.TryGetAnimalDefinition(animalDefId, out AnimalFarmDefJson def) && def != null)
                {
                    placedName = ItemDatabase.GetAnimalDisplayName(def);
                }
                else
                {
                    placedName = animalDefId;
                }

                return true;
            }

            return false;
        }

        public static void ShowAssignFailure(string penGuid)
        {
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs != null &&
                afs.TryGetPen(penGuid, out AnimalPenState pen) &&
                LivestockPenCapacityRules.IsPenFull(pen))
            {
                UIManager.Instance?.ShowPrompt(
                    $"Pen full (max {LivestockPenCapacityRules.Af001MaxAnimalsPerPen} animals).");
                return;
            }

            UIManager.Instance?.ShowPrompt("No livestock in bag for this slot (or slot not empty).");
        }
    }
}
