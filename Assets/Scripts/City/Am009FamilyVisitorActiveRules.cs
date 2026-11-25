using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-D — detects placed AM009 on commercial pads.</summary>
    public static class Am009FamilyVisitorActiveRules
    {
        public static int CountPlacedAm009()
        {
            if (!Application.isPlaying)
            {
                return 0;
            }

            // V9 §21.3 — damaged AM009 copies earn nothing until repaired.
            BuildingSystem buildingSystem = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            int damaged = buildingSystem != null
                ? buildingSystem.CountDamagedForBuildingId(Am009FamilyVisitorWindowRules.BuildingId)
                : 0;
            return Mathf.Max(0, CountPlacedAm009IncludingDamaged() - damaged);
        }

        private static int CountPlacedAm009IncludingDamaged()
        {
            int fromPlaced = CountFromBuildingSystem();
            if (fromPlaced > 0)
            {
                return fromPlaced;
            }

            CommercialPadPlacedBuildingMarkerTag[] tags =
                Object.FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(
                    FindObjectsInactive.Exclude,
                    FindObjectsSortMode.None);
            if (tags == null || tags.Length == 0)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < tags.Length; i++)
            {
                CommercialPadPlacedBuildingMarkerTag tag = tags[i];
                if (tag == null || string.IsNullOrWhiteSpace(tag.BuildingId))
                {
                    continue;
                }

                if (string.Equals(tag.BuildingId.Trim(), Am009FamilyVisitorWindowRules.BuildingId,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        public static bool HasActiveAm009()
        {
            return CountPlacedAm009() > 0;
        }

        private static int CountFromBuildingSystem()
        {
            BuildingSystem buildingSystem = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (buildingSystem == null)
            {
                return 0;
            }

            int fromCounter = buildingSystem.GetCountForBuildingId(Am009FamilyVisitorWindowRules.BuildingId);
            if (fromCounter > 0)
            {
                return fromCounter;
            }

            System.Collections.Generic.IReadOnlyList<BuildingSystem.PlacedBuilding> placed =
                buildingSystem.GetPlacedBuildings();
            if (placed == null || placed.Count == 0)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding entry = placed[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.buildingId))
                {
                    continue;
                }

                if (string.Equals(entry.buildingId.Trim(), Am009FamilyVisitorWindowRules.BuildingId,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
