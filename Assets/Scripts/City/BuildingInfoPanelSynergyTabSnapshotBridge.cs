using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>§P4-D — refresh synergy runtime state before building detail panel reads it.</summary>
    public static class BuildingInfoPanelSynergyTabSnapshotBridge
    {
        public static void CollectForPanel(
            string buildingId,
            string instanceGuid,
            List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine> outActive,
            List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine> outInactive)
        {
            BuildingSynergySystem system = BuildingSynergySystem.Instance;
            system?.RescanFromBuildingSystem();

            var placements = new List<BuildingSynergyPlacementSnapshot>();
            BuildingSystem bs = UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(
                UnityEngine.FindObjectsInactive.Include);
            if (bs != null)
            {
                IReadOnlyList<BuildingSystem.PlacedBuilding> placed = bs.GetPlacedBuildings();
                for (int i = 0; i < placed.Count; i++)
                {
                    BuildingSystem.PlacedBuilding p = placed[i];
                    if (p == null || string.IsNullOrWhiteSpace(p.instanceGuid))
                    {
                        continue;
                    }

                    placements.Add(new BuildingSynergyPlacementSnapshot(
                        p.instanceGuid, p.buildingId, p.worldX, p.worldY, p.placementSceneName));
                }
            }

            IReadOnlyList<BuildingSynergyActiveEntry> activeEntries =
                system != null ? system.ActiveEntries : System.Array.Empty<BuildingSynergyActiveEntry>();

            BuildingInfoPanelSynergyTabRules.CollectForBuilding(
                buildingId,
                instanceGuid,
                activeEntries,
                placements,
                outActive,
                outInactive);
        }
    }
}
