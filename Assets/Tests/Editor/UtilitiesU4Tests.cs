using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilitiesU4Tests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            UtilityUbServicesRuntimeBridge.ResetForTests();
            UtilitiesManager.GetOrCreateForTests();
        }

        [Test]
        public void U4_1_Water_HappinessByTier()
        {
            WaterService water = CreateWater();
            Assert.AreEqual(-6, water.GetHappinessContribution());
            water.SetTierForTesting(1);
            Assert.AreEqual(0, water.GetHappinessContribution());
            water.SetTierForTesting(2);
            Assert.AreEqual(5, water.GetHappinessContribution());
            water.SetTierForTesting(3);
            Assert.AreEqual(12, water.GetHappinessContribution());
        }

        [Test]
        public void U4_7_Water_FarmYield_Tier0_IsPointEight()
        {
            WaterService water = CreateWater();
            Assert.AreEqual(0.8f, water.GetFarmYieldMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_2_3_Water_FarmYield_Tier2And3()
        {
            WaterService water = CreateWater();
            water.SetTierForTesting(2);
            Assert.AreEqual(1.1f, water.GetFarmYieldMultiplier(), 1e-5f);
            water.SetTierForTesting(3);
            Assert.AreEqual(1.2f, water.GetFarmYieldMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_4_Water_LegendaryBonus_Tier3Only()
        {
            WaterService water = CreateWater();
            Assert.AreEqual(0f, water.GetLakeLegendaryBonus(), 1e-5f);
            water.SetTierForTesting(3);
            Assert.AreEqual(0.02f, water.GetLakeLegendaryBonus(), 1e-5f);
        }

        [Test]
        public void U4_5_6_Water_ResidentialRevenueMultipliers()
        {
            WaterService water = CreateWater();
            water.SetTierForTesting(1);
            Assert.AreEqual(1f, water.GetResidentialRevenueMultiplier(), 1e-5f);
            water.SetTierForTesting(2);
            Assert.AreEqual(1.05f, water.GetResidentialRevenueMultiplier(), 1e-5f);
            water.SetTierForTesting(3);
            Assert.AreEqual(1.1f, water.GetResidentialRevenueMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_8_Transport_HappinessByTier()
        {
            TransportService transport = CreateTransport();
            Assert.AreEqual(-5, transport.GetHappinessContribution());
            transport.SetTierForTesting(1);
            Assert.AreEqual(0, transport.GetHappinessContribution());
            transport.SetTierForTesting(2);
            Assert.AreEqual(5, transport.GetHappinessContribution());
            transport.SetTierForTesting(3);
            Assert.AreEqual(12, transport.GetHappinessContribution());
        }

        [Test]
        public void U4_15_Transport_Tier0_PenaltyMultipliers()
        {
            TransportService transport = CreateTransport();
            Assert.AreEqual(0.7f, transport.GetTourismMultiplier(), 1e-5f);
            Assert.AreEqual(0.85f, transport.GetTradeHarborRevenueMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_9_10_Transport_TourismMultipliers()
        {
            TransportService transport = CreateTransport();
            transport.SetTierForTesting(2);
            Assert.AreEqual(1.2f, transport.GetTourismMultiplier(), 1e-5f);
            transport.SetTierForTesting(3);
            Assert.AreEqual(1.5f, transport.GetTourismMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_11_12_Transport_HarborMultipliers()
        {
            TransportService transport = CreateTransport();
            transport.SetTierForTesting(2);
            Assert.AreEqual(1.1f, transport.GetTradeHarborRevenueMultiplier(), 1e-5f);
            transport.SetTierForTesting(3);
            Assert.AreEqual(1.2f, transport.GetTradeHarborRevenueMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_13_14_Transport_PedestrianRespawnMultipliers()
        {
            TransportService transport = CreateTransport();
            transport.SetTierForTesting(2);
            Assert.AreEqual(1.2f, transport.GetPedestrianRespawnSpeedMultiplier(), 1e-5f);
            transport.SetTierForTesting(3);
            Assert.AreEqual(1.4f, transport.GetPedestrianRespawnSpeedMultiplier(), 1e-5f);
        }

        [Test]
        public void U4_16_UbPlacement_BlockedBeforeUaComplete()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT003");
            Assert.IsFalse(
                BuildingPlacementSystem.CanPlaceUtilityBuilding("UT003", out string reason));
            StringAssert.Contains("Power Station", reason);
        }

        [Test]
        public void U4_16_UbPlacement_AllowedAfterUaComplete()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilityBlueprintRegistry.UnlockBlueprint("UT002");
            UtilityBlueprintRegistry.UnlockBlueprint("UT003");
            UtilitiesManager.GetOrCreateForTests().TryBuildUtilityStructure("UT001", null);
            UtilitiesManager.GetOrCreateForTests().TryBuildUtilityStructure("UT002", null);
            Assert.IsTrue(BuildingPlacementSystem.CanPlaceUtilityBuilding("UT003", out _));
        }

        [Test]
        public void U4_17_AllTier1_HappinessSum_IsZero()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(1);
            manager.Sanitation.SetTierForTesting(1);
            UtilityUbServicesRuntimeBridge.GetWaterService().SetTierForTesting(1);
            UtilityUbServicesRuntimeBridge.GetTransportService().SetTierForTesting(1);
            Assert.AreEqual(0, manager.GetAllUtilitiesHappinessSum());
        }

        [Test]
        public void U4_18_AllTier0_HappinessSum_IsMinus29()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(0);
            manager.Sanitation.SetTierForTesting(0);
            UtilityUbServicesRuntimeBridge.GetWaterService().SetTierForTesting(0);
            UtilityUbServicesRuntimeBridge.GetTransportService().SetTierForTesting(0);
            Assert.AreEqual(-29, manager.GetAllUtilitiesHappinessSum());
        }

        [Test]
        public void U4_AccessBridge_FarmYield_UsesLiveWaterTier()
        {
            WaterService water = UtilityUbServicesRuntimeBridge.GetWaterService();
            water.SetTierForTesting(2);
            Assert.AreEqual(1.1f, UtilityUbServicesAccessBridge.GetFarmYieldMultiplier(), 1e-5f);
        }

        private static WaterService CreateWater()
        {
            return new WaterService(UtilityServiceConfig.CreateRuntimeDefaults().GetDefinition(UtilityServiceId.Water));
        }

        private static TransportService CreateTransport()
        {
            return new TransportService(UtilityServiceConfig.CreateRuntimeDefaults().GetDefinition(UtilityServiceId.Transport));
        }
    }
}
