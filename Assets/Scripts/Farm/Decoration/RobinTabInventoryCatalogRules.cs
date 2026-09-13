using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.House;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — unified Tab panel catalog: farm outdoor deco + Robin house furniture.</summary>
    public static class RobinTabInventoryCatalogRules
    {
        public enum EntryKind
        {
            FarmOutdoor = 0,
            HouseFurniture = 1
        }

        public static bool IsHouseFurnitureItem(string itemId) =>
            TryResolveKind(itemId, out EntryKind kind) && kind == EntryKind.HouseFurniture;

        public static bool TryResolveKind(string itemId, out EntryKind kind)
        {
            kind = EntryKind.FarmOutdoor;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();
            if (FarmDecorationItemDbRules.IsFarmDecorationItemId(trimmed))
            {
                kind = EntryKind.FarmOutdoor;
                return true;
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys != null && sys.TryGetDefinition(trimmed, out FurnitureDefinition def) && def != null)
            {
                kind = EntryKind.HouseFurniture;
                return true;
            }

            return false;
        }

        public static List<FarmDecorationPanelCandidateRules.DecorationCandidate> CollectAllOwned()
        {
            var merged = new List<FarmDecorationPanelCandidateRules.DecorationCandidate>(32);
            merged.AddRange(FarmDecorationTabInventoryBridge.CollectTabCandidates());

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys != null)
            {
                Dictionary<string, int> virtualInv = sys.CopyVirtualInventory();
                foreach (KeyValuePair<string, int> kv in virtualInv)
                {
                    if (kv.Value <= 0 || string.IsNullOrWhiteSpace(kv.Key))
                    {
                        continue;
                    }

                    string fid = kv.Key.Trim();
                    if (!sys.TryGetDefinition(fid, out FurnitureDefinition def) || def == null)
                    {
                        continue;
                    }

                    merged.Add(new FarmDecorationPanelCandidateRules.DecorationCandidate(
                        fid,
                        def.nameEn ?? fid,
                        kv.Value,
                        EntryKind.HouseFurniture));
                }
            }

            merged.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return merged;
        }
    }
}
