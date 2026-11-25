using FantasyMerchant.Farm;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §21.2 + owner Q3 (rev 63) — which placed BuildingDB buildings the Ape may hit:
    /// buildings that have income or opex in BuildingDB, excluding the farm plot (FP001) and livestock pen (AF001).
    /// Heart-unlocked CityBuildingSystem buildings are always eligible (owner Q5).
    /// </summary>
    public static class LoanApeSabotageTargetRules
    {
        public static bool IsEligibleBuildingDbTarget(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string id = buildingId.Trim();
            if (string.Equals(id, FarmPlotWorldInteract.FarmPlotBuildingId, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, AnimalFarmSystem.LivestockPenBuildingId, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson def)
                && def != null
                && (def.incomePerHour > 0 || def.opexGold > 0);
        }
    }
}
