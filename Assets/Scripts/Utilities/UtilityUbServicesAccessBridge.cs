namespace FantasyMerchant.Utilities
{
    /// <summary>Live §U-B service instances (tier from build/save) for cross-system hooks.</summary>
    public static class UtilityUbServicesAccessBridge
    {
        public static WaterService GetWater()
        {
            return UtilityUbServicesRuntimeBridge.GetWaterService();
        }

        public static TransportService GetTransport()
        {
            return UtilityUbServicesRuntimeBridge.GetTransportService();
        }

        public static float GetFarmYieldMultiplier()
        {
            WaterService water = GetWater();
            return water != null ? water.GetFarmYieldMultiplier() : 1f;
        }

        public static float GetLakeLegendaryBonus()
        {
            WaterService water = GetWater();
            return water != null ? water.GetLakeLegendaryBonus() : 0f;
        }

        public static float GetResidentialRevenueMultiplier()
        {
            WaterService water = GetWater();
            return water != null ? water.GetResidentialRevenueMultiplier() : 1f;
        }

        public static float GetTourismMultiplier()
        {
            TransportService transport = GetTransport();
            return transport != null ? transport.GetTourismMultiplier() : 1f;
        }

        public static float GetTradeHarborRevenueMultiplier()
        {
            TransportService transport = GetTransport();
            return transport != null ? transport.GetTradeHarborRevenueMultiplier() : 1f;
        }

        public static float GetPedestrianRespawnSpeedMultiplier()
        {
            TransportService transport = GetTransport();
            return transport != null ? transport.GetPedestrianRespawnSpeedMultiplier() : 1f;
        }
    }
}
