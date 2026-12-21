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
            if (bs == null || buffRoot == null)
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

            var caps = buffRoot.caps;
            totals.AtkPercent = UnityEngine.Mathf.Min(caps.atkPercent, totals.AtkPercent + BuildingSynergyRuntimeStore.Attack);
            totals.HappinessFlat = UnityEngine.Mathf.Min(caps.happinessFlat, totals.HappinessFlat + BuildingSynergyRuntimeStore.Happiness);
            totals.TourismPercent = UnityEngine.Mathf.Min(caps.tourismPercent, totals.TourismPercent + BuildingSynergyRuntimeStore.Tourism);
            BuildingCityBuffP2RuntimeStore.Set(totals);
            if (ps != null) ps.SetCityAmusementBuffs(
                totals.AtkPercent,
                totals.DefPercent,
                totals.CritPercent,
                totals.AllStatsPercent);
        }
    }
}
