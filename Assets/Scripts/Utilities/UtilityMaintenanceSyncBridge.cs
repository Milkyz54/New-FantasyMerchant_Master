namespace FantasyMerchant.Utilities
{
    /// <summary>§U6-A — sync built utility tiers into <see cref="MaintenanceSystem"/> for daily ledger + dashboard.</summary>
    public static class UtilityMaintenanceSyncBridge
    {
        public static void SyncFromRegistry(UtilitiesManager manager)
        {
            MaintenanceSystem maintenance = MaintenanceSystem.EnsureInstance();
            maintenance.ClearUtilityBuildings();

            if (manager == null)
            {
                return;
            }

            TryRegisterBuilt(manager.Electricity);
            TryRegisterBuilt(manager.Sanitation);
            TryRegisterBuilt(UtilityUbServicesAccessBridge.GetWater());
            TryRegisterBuilt(UtilityUbServicesAccessBridge.GetTransport());
        }

        private static void TryRegisterBuilt(UtilityService service)
        {
            if (service == null || service.Tier < 1)
            {
                return;
            }

            string code = service.BuildingCode;
            if (string.IsNullOrWhiteSpace(code) || !UtilityBlueprintRegistry.IsBuilt(code))
            {
                return;
            }

            MaintenanceSystem.EnsureInstance().RegisterUtilityBuilding(
                code,
                service.DisplayName,
                service.Tier,
                service.GetDailyCostGold());
        }
    }
}
