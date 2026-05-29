using FantasyMerchant.City;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilitiesU6Tests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            MaintenanceSystem.EnsureInstance().ClearUtilityBuildings();
        }

        [Test]
        public void U6_2_UT001_T1_DailyCost_Is50()
        {
            ElectricityService service = CreateElectricity();
            service.SetTierForTesting(1);
            Assert.AreEqual(50, service.GetDailyCostGold());
        }

        [Test]
        public void U6_3_UT001_T2_T3_DailyCosts()
        {
            ElectricityService service = CreateElectricity();
            service.SetTierForTesting(2);
            Assert.AreEqual(90, service.GetDailyCostGold());
            service.SetTierForTesting(3);
            Assert.AreEqual(160, service.GetDailyCostGold());
        }

        [Test]
        public void U6_7_AllT2_UtilityMaintenanceTotal_Is315()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            UtilityBlueprintRegistry.MarkBuilt("UT003");
            UtilityBlueprintRegistry.MarkBuilt("UT004");

            manager.Electricity.SetTierForTesting(2);
            manager.Sanitation.SetTierForTesting(2);
            UtilityUbServicesRuntimeBridge.GetWaterService().SetTierForTesting(2);
            UtilityUbServicesRuntimeBridge.GetTransportService().SetTierForTesting(2);

            UtilityMaintenanceSyncBridge.SyncFromRegistry(manager);
            Assert.AreEqual(315, MaintenanceSystem.EnsureInstance().GetTotalUtilityDailyCost());
        }

        [Test]
        public void U6_11_AllT2_UtilityHappiness_Is20()
        {
            ConfigureAllBuiltT2();
            Assert.AreEqual(20, UtilityUbHappinessAggregateBridge.GetFourServiceHappinessSum(UtilitiesManager.Instance));
        }

        [Test]
        public void U6_12_AllT3_UtilityHappiness_Is48()
        {
            ConfigureAllBuiltT3();
            Assert.AreEqual(48, UtilityUbHappinessAggregateBridge.GetFourServiceHappinessSum(UtilitiesManager.Instance));
        }

        [Test]
        public void U6_13_SetUtilityHappiness_OverwritesPreviousDay()
        {
            CityScoreManager scores = CreateIsolatedCityScoreManager();
            scores.SetUtilityHappiness(99);
            scores.SetUtilityHappiness(12);
            Assert.AreEqual(12, scores.UtilityHappiness);
            TearDownCityScoreManager(scores);
        }

        [Test]
        public void U6_20_UT001_Tier0_NightMarketCannotOpen()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(0);
            Assert.IsFalse(UtilityNightMarketPowerRules.CanOpenNightMarket());
        }

        [Test]
        public void U6_21_UT001_Tier1_NightMarketCanOpen()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(1);
            Assert.IsTrue(UtilityNightMarketPowerRules.CanOpenNightMarket());
        }

        [Test]
        public void U6_M4_NoticeRules_EmitsBlockedOncePerWindow()
        {
            bool blocked = false;
            bool open = false;
            Assert.AreEqual(
                UtilityNightMarketNoticeRules.BlockedMessage,
                UtilityNightMarketNoticeRules.TryConsumeNotice(true, false, ref blocked, ref open));
            Assert.IsTrue(blocked);
            Assert.IsNull(UtilityNightMarketNoticeRules.TryConsumeNotice(true, false, ref blocked, ref open));
        }

        [Test]
        public void U6_M5_NoticeRules_EmitsOpenOncePerWindow()
        {
            bool blocked = false;
            bool open = false;
            Assert.AreEqual(
                UtilityNightMarketNoticeRules.OpenMessage,
                UtilityNightMarketNoticeRules.TryConsumeNotice(true, true, ref blocked, ref open));
            Assert.IsTrue(open);
            Assert.IsNull(UtilityNightMarketNoticeRules.TryConsumeNotice(true, true, ref blocked, ref open));
        }

        [Test]
        public void U6_NoticeRules_ResetWhenScheduleCloses()
        {
            bool blocked = true;
            bool open = true;
            Assert.IsNull(UtilityNightMarketNoticeRules.TryConsumeNotice(false, true, ref blocked, ref open));
            Assert.IsFalse(blocked);
            Assert.IsFalse(open);
        }

        [Test]
        public void U6_8_CommercialPlusUtilityT2_EstTotal_Is455()
        {
            int utility = 315;
            int commercial = EconomyDashboardCommercialMaintenanceRules.GetCommercialDistrictDailyGold();
            Assert.AreEqual(455, utility + commercial);
        }

        private static ElectricityService CreateElectricity()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            return manager.Electricity;
        }

        private static void ConfigureAllBuiltT2()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            UtilityBlueprintRegistry.MarkBuilt("UT003");
            UtilityBlueprintRegistry.MarkBuilt("UT004");
            manager.Electricity.SetTierForTesting(2);
            manager.Sanitation.SetTierForTesting(2);
            UtilityUbServicesRuntimeBridge.GetWaterService().SetTierForTesting(2);
            UtilityUbServicesRuntimeBridge.GetTransportService().SetTierForTesting(2);
        }

        private static void ConfigureAllBuiltT3()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            UtilityBlueprintRegistry.MarkBuilt("UT003");
            UtilityBlueprintRegistry.MarkBuilt("UT004");
            manager.Electricity.SetTierForTesting(3);
            manager.Sanitation.SetTierForTesting(3);
            UtilityUbServicesRuntimeBridge.GetWaterService().SetTierForTesting(3);
            UtilityUbServicesRuntimeBridge.GetTransportService().SetTierForTesting(3);
        }

        private static CityScoreManager CreateIsolatedCityScoreManager()
        {
            if (CityScoreManager.Instance != null)
            {
                Object.DestroyImmediate(CityScoreManager.Instance.gameObject);
            }

            GameObject scoresGo = new GameObject("CityScoreManager_Test");
            return scoresGo.AddComponent<CityScoreManager>();
        }

        private static void TearDownCityScoreManager(CityScoreManager scores)
        {
            if (scores != null)
            {
                Object.DestroyImmediate(scores.gameObject);
            }
        }
    }
}
