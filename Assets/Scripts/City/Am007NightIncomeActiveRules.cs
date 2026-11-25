using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-C — detects placed AM007 on commercial pads.</summary>
    public static class Am007NightIncomeActiveRules
    {
        public static int CountPlacedAm007()
        {
            if (!Application.isPlaying)
            {
                return 0;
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

                if (string.Equals(tag.BuildingId.Trim(), Am007NightIncomeWindowRules.BuildingId,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            // V9 §21.3 — damaged AM007 copies earn nothing until repaired.
            BuildingSystem buildingSystem = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (buildingSystem != null)
            {
                count -= buildingSystem.CountDamagedForBuildingId(Am007NightIncomeWindowRules.BuildingId);
            }

            return Mathf.Max(0, count);
        }

        public static bool HasActiveAm007()
        {
            return CountPlacedAm007() > 0;
        }
    }
}
