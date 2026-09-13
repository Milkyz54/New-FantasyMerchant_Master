namespace FantasyMerchant.Utilities
{
    /// <summary>§U-B runtime services (UT003 Water · UT004 Transport) without extending <see cref="UtilitiesManager"/> §U-A wiring.</summary>
    public static class UtilityUbServicesRuntimeBridge
    {
        private static WaterService water;
        private static TransportService transport;
        private static bool initialized;

        public static bool IsUbBuildingCode(string buildingCode)
        {
            return string.Equals(buildingCode, "UT003", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(buildingCode, "UT004", System.StringComparison.OrdinalIgnoreCase);
        }

        public static WaterService GetWaterService()
        {
            EnsureInitialized();
            return water;
        }

        public static TransportService GetTransportService()
        {
            EnsureInitialized();
            return transport;
        }

        public static void ResetForTests()
        {
            water = null;
            transport = null;
            initialized = false;
        }

        public static UtilityService GetService(string buildingCode)
        {
            EnsureInitialized();
            if (string.Equals(buildingCode, "UT003", System.StringComparison.OrdinalIgnoreCase))
            {
                return water;
            }

            if (string.Equals(buildingCode, "UT004", System.StringComparison.OrdinalIgnoreCase))
            {
                return transport;
            }

            return null;
        }

        public static bool TryBuildStructure(string buildingCode)
        {
            if (!UtilityBlueprintRegistry.IsUnlocked(buildingCode))
            {
                return false;
            }

            UtilityService service = GetService(buildingCode);
            if (service == null)
            {
                return false;
            }

            if (service.Tier < 1)
            {
                service.SetTierForTesting(1);
            }

            UtilityBlueprintRegistry.MarkBuilt(buildingCode);
            return true;
        }

        private static void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            UtilityServiceConfig config = UtilityServiceConfig.LoadFromResources();
            water = new WaterService(config.GetDefinition(UtilityServiceId.Water));
            transport = new TransportService(config.GetDefinition(UtilityServiceId.Transport));
            initialized = true;
        }
    }
}
