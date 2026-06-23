using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-5 — livestock products stay in merchant warehouse until Take (I).</summary>
    public static class WarehouseStoragePersistRules
    {
        private static HashSet<string> livestockProductIds;

        public static bool ShouldRemainInMerchantWarehouse(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            EnsureLivestockProductIds();
            return livestockProductIds.Contains(itemId.Trim());
        }

        private static void EnsureLivestockProductIds()
        {
            if (livestockProductIds != null)
            {
                return;
            }

            livestockProductIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            ItemDatabase.EnsureLoaded();
            IReadOnlyList<AnimalFarmDefJson> animals = ItemDatabase.GetAnimalDefinitions();
            for (int i = 0; i < animals.Count; i++)
            {
                AnimalFarmDefJson def = animals[i];
                if (def == null || string.IsNullOrWhiteSpace(def.productItemId))
                {
                    continue;
                }

                livestockProductIds.Add(def.productItemId.Trim());
            }
        }
    }
}
