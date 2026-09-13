using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Resolves placement services when singleton Instance is unset after scene/bootstrap churn.</summary>
    public static class BuildingPlacementRuntimeResolver
    {
        public static BuildingSystem ResolveBuildingSystem()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs != null)
            {
                return bs;
            }

            return Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
        }

        public static InventorySystem ResolveInventory()
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv != null)
            {
                return inv;
            }

            return Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
        }

        public static void EnsureBuildingSystemExists()
        {
            if (ResolveBuildingSystem() != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(BuildingSystem));
            go.AddComponent<BuildingSystem>();
        }
    }
}
