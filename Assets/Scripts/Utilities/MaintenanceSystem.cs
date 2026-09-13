using System.Collections.Generic;

namespace FantasyMerchant.Utilities
{
    public sealed class UtilityMaintenanceEntry
    {
        public string BuildingCode;
        public string DisplayName;
        public int Tier;
        public int DailyCostGold;
    }

    public sealed class MaintenanceSystem
    {
        public static MaintenanceSystem Instance { get; private set; }

        private readonly List<UtilityMaintenanceEntry> utilityBuildings = new List<UtilityMaintenanceEntry>(4);

        public static MaintenanceSystem EnsureInstance()
        {
            Instance ??= new MaintenanceSystem();
            return Instance;
        }

        public void RegisterUtilityBuilding(string buildingCode, string displayName, int tier, int dailyCostGold)
        {
            EnsureInstance();
            for (int i = 0; i < utilityBuildings.Count; i++)
            {
                UtilityMaintenanceEntry entry = utilityBuildings[i];
                if (entry != null && entry.BuildingCode == buildingCode)
                {
                    entry.DisplayName = displayName;
                    entry.Tier = tier;
                    entry.DailyCostGold = dailyCostGold;
                    return;
                }
            }

            utilityBuildings.Add(new UtilityMaintenanceEntry
            {
                BuildingCode = buildingCode,
                DisplayName = displayName,
                Tier = tier,
                DailyCostGold = dailyCostGold
            });
        }

        public void ClearUtilityBuildings()
        {
            utilityBuildings.Clear();
        }

        public int GetTotalUtilityDailyCost()
        {
            int total = 0;
            for (int i = 0; i < utilityBuildings.Count; i++)
            {
                UtilityMaintenanceEntry entry = utilityBuildings[i];
                if (entry != null)
                {
                    total += entry.DailyCostGold;
                }
            }

            return total;
        }

        public IReadOnlyList<UtilityMaintenanceEntry> GetUtilityBreakdown()
        {
            return utilityBuildings;
        }
    }
}
