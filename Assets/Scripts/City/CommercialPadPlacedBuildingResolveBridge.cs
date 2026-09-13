using System;
using System.Collections.Generic;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingResolveBridge
    {
        public static bool TryResolveInstanceGuid(string guidSuffix, out string instanceGuid)
        {
            instanceGuid = string.Empty;
            if (string.IsNullOrWhiteSpace(guidSuffix))
            {
                return false;
            }

            BuildingSystem bs = BuildingSystemResolver();
            if (bs == null)
            {
                return false;
            }

            string suffix = guidSuffix.Trim();
            IReadOnlyList<BuildingSystem.PlacedBuilding> list = bs.GetPlacedBuildings();
            for (int i = 0; i < list.Count; i++)
            {
                BuildingSystem.PlacedBuilding pb = list[i];
                if (pb == null || string.IsNullOrWhiteSpace(pb.instanceGuid))
                {
                    continue;
                }

                string guid = pb.instanceGuid.Trim();
                if (string.Equals(guid, suffix, StringComparison.OrdinalIgnoreCase)
                    || (suffix.Length >= 4 && guid.StartsWith(suffix, StringComparison.OrdinalIgnoreCase)))
                {
                    instanceGuid = guid;
                    return true;
                }
            }

            return false;
        }

        private static BuildingSystem BuildingSystemResolver()
        {
            return UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(UnityEngine.FindObjectsInactive.Include);
        }
    }
}
