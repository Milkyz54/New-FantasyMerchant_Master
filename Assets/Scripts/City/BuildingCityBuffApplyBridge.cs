using FantasyMerchant.Player;

namespace FantasyMerchant.City
{
    /// <summary>Apply aggregated city buff data to player stats + P2 runtime store.</summary>
    public static class BuildingCityBuffApplyBridge
    {
        public static void ApplyFromPlacements()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            BuildingCityBuffRootJson buffRoot = BuildingDataCatalog.CityBuff;
            PlayerStats ps = PlayerStats.Instance;
            if (bs == null || buffRoot == null || ps == null)
            {
                return;
            }

            if (!BuildingCityBuffAggregateRules.TryCompute(
                    buffRoot,
                    bs.GetCountForBuildingId,
                    out BuildingCityBuffTotals totals))
            {
                return;
            }

            BuildingCityBuffP2RuntimeStore.Set(totals);
            ps.SetCityAmusementBuffs(
                totals.AtkPercent,
                totals.DefPercent,
                totals.CritPercent,
                totals.AllStatsPercent);
        }
    }
}
