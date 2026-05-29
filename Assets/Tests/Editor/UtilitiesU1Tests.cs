using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>§U1 checkpoints §U1-0 … §U1-11 (EditMode).</summary>
    public sealed class UtilitiesU1Tests
    {
        private UtilitiesManager manager;
        private UtilityServiceConfig config;

        [SetUp]
        public void SetUp()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            config = UtilityServiceConfig.CreateRuntimeDefaults();
            manager = UtilitiesManager.GetOrCreateForTests();
        }

        [TearDown]
        public void TearDown()
        {
            if (manager != null)
            {
                Object.DestroyImmediate(manager.gameObject);
            }
        }

        [Test]
        public void U1_0_UtilityServiceAbstract_BaseContract()
        {
            Assert.IsTrue(typeof(UtilityService).IsAbstract);
            Assert.IsTrue(typeof(ElectricityService).IsSubclassOf(typeof(UtilityService)));
            Assert.IsTrue(typeof(SanitationService).IsSubclassOf(typeof(UtilityService)));
            Assert.IsNotNull(manager.Electricity);
            Assert.IsNotNull(manager.Sanitation);
            Assert.AreEqual(0, manager.Electricity.GetDailyCost());
        }

        [Test]
        public void U1_1_UtilitiesManager_NoMissingRefs()
        {
            Assert.IsNotNull(manager);
            Assert.AreSame(manager, UtilitiesManager.Instance);
            Assert.IsNotNull(manager.Electricity);
            Assert.IsNotNull(manager.Sanitation);
            Assert.DoesNotThrow(() => manager.InitializeServices());
        }

        [Test]
        public void U1_2_ConfigTierData_MatchesSpec()
        {
            UtilityServiceDefinition elec = config.GetDefinition(UtilityServiceId.Electricity);
            Assert.AreEqual("UT001", elec.buildingCode);
            Assert.AreEqual(50, elec.tiers[0].dailyCostGold);
            Assert.AreEqual(90, elec.tiers[1].dailyCostGold);
            Assert.AreEqual(160, elec.tiers[2].dailyCostGold);

            UtilityServiceDefinition san = config.GetDefinition(UtilityServiceId.Sanitation);
            Assert.AreEqual("UT002", san.buildingCode);
            Assert.AreEqual(35, san.tiers[0].dailyCostGold);
            Assert.AreEqual(65, san.tiers[1].dailyCostGold);
            Assert.AreEqual(120, san.tiers[2].dailyCostGold);
        }

        [Test]
        public void U1_3_Electricity_Tier1_HappinessZero()
        {
            manager.Electricity.SetTierForTesting(1);
            Assert.AreEqual(0, manager.Electricity.GetHappinessContribution());
            Assert.AreEqual(50, manager.Electricity.GetDailyCost());
        }

        [Test]
        public void U1_4_Electricity_Tier2_HappinessPlus5()
        {
            manager.Electricity.SetTierForTesting(2);
            Assert.AreEqual(5, manager.Electricity.GetHappinessContribution());
        }

        [Test]
        public void U1_5_Electricity_Tier3_HappinessPlus12()
        {
            manager.Electricity.SetTierForTesting(3);
            Assert.AreEqual(12, manager.Electricity.GetHappinessContribution());
        }

        [Test]
        public void U1_6_Electricity_Tier0_HappinessMinus10()
        {
            manager.Electricity.SetTierForTesting(0);
            Assert.AreEqual(-10, manager.Electricity.GetHappinessContribution());
        }

        [Test]
        public void U1_7_Sanitation_AllTiers_HappinessCorrect()
        {
            manager.Sanitation.SetTierForTesting(0);
            Assert.AreEqual(-8, manager.Sanitation.GetHappinessContribution());
            manager.Sanitation.SetTierForTesting(1);
            Assert.AreEqual(0, manager.Sanitation.GetHappinessContribution());
            manager.Sanitation.SetTierForTesting(2);
            Assert.AreEqual(5, manager.Sanitation.GetHappinessContribution());
            manager.Sanitation.SetTierForTesting(3);
            Assert.AreEqual(12, manager.Sanitation.GetHappinessContribution());
        }

        [Test]
        public void U1_8_OnDayAdvanced_T1PlusT1_SumZero()
        {
            manager.Electricity.SetTierForTesting(1);
            manager.Sanitation.SetTierForTesting(1);
            manager.OnDayAdvanced(1);
            Assert.AreEqual(0, manager.GetUaHappinessContributionSum());
        }

        [Test]
        public void U1_9_BothTier0_SumMinus18()
        {
            manager.Electricity.SetTierForTesting(0);
            manager.Sanitation.SetTierForTesting(0);
            Assert.AreEqual(-18, manager.GetUaHappinessContributionSum());
        }

        [Test]
        public void U1_10_Tier2Upgrade_BlockedBeforePhase2()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            manager.Electricity.SetTierForTesting(1);
            Assert.IsFalse(manager.Electricity.CanUpgradeTier(out string reason));
            StringAssert.Contains("Phase 2", reason);
        }

        [Test]
        public void U1_11_Tier3Upgrade_BlockedBeforePhase3()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase2);
            manager.Electricity.SetTierForTesting(2);
            Assert.IsFalse(manager.Electricity.CanUpgradeTier(out string reason));
            StringAssert.Contains("Phase 3", reason);
        }

        [Test]
        public void U1_12_Electricity_NightDemand_Plus30Percent()
        {
            manager.Electricity.SetTierForTesting(1);
            Assert.AreEqual(1.3f, manager.Electricity.GetNightElectricityDemandMultiplier(true), 0.001f);
            Assert.AreEqual(1f, manager.Electricity.GetNightElectricityDemandMultiplier(false), 0.001f);

            GameObject clockGo = new GameObject("Clock");
            GameClock clock = clockGo.AddComponent<GameClock>();
            DayNightSystem dayNight = clockGo.AddComponent<DayNightSystem>();
            clock.SetTime(22, 0);
            float cityPassive = dayNight.GetMultiplier(DayNightMultiplierType.CityPassive);
            float adjusted = DayNightElectricityDemandBridge.ApplyToCityPassiveMultiplier(dayNight, cityPassive);
            Assert.AreEqual(cityPassive * 1.3f, adjusted, 0.001f);
            Object.DestroyImmediate(clockGo);
        }

        [Test]
        public void U1_13_Sanitation_Tier3_PedestrianDensity11()
        {
            manager.Sanitation.SetTierForTesting(3);
            Assert.AreEqual(1.1f, manager.Sanitation.GetPedestrianDensityMultiplier(), 0.001f);
            float scaled = FantasyMerchant.Ambient.PedestrianUtilitySanitationScaleRules.ApplySanitationScale(1f);
            Assert.AreEqual(1.1f, scaled, 0.001f);
        }

        [Test]
        public void U1_DailyCostT1_AllFourSpecTotals170()
        {
            UtilityServiceDefinition water = config.GetDefinition(UtilityServiceId.Water);
            UtilityServiceDefinition transport = config.GetDefinition(UtilityServiceId.Transport);
            int total = config.GetDefinition(UtilityServiceId.Electricity).tiers[0].dailyCostGold
                + config.GetDefinition(UtilityServiceId.Sanitation).tiers[0].dailyCostGold
                + water.tiers[0].dailyCostGold
                + transport.tiers[0].dailyCostGold;
            Assert.AreEqual(170, total);
        }
    }
}
