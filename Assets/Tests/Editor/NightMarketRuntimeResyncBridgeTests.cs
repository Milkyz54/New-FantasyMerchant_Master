using FantasyMerchant.Environment;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NightMarketRuntimeResyncBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            if (UtilitiesManager.Instance != null)
            {
                Object.DestroyImmediate(UtilitiesManager.Instance.gameObject);
            }

            DestroyStrayClockHosts();
            UtilitiesManager.GetOrCreateForTests();
        }

        private static void DestroyStrayClockHosts()
        {
            GameClockRuntimeHost[] hosts = Object.FindObjectsByType<GameClockRuntimeHost>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < hosts.Length; i++)
            {
                if (hosts[i] != null)
                {
                    Object.DestroyImmediate(hosts[i].gameObject);
                }
            }

            GameClock[] clocks = Object.FindObjectsByType<GameClock>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < clocks.Length; i++)
            {
                if (clocks[i] != null)
                {
                    Object.DestroyImmediate(clocks[i].gameObject);
                }
            }

            GameObject runtimeRoot = GameObject.Find("NightMarketRuntimeRoot");
            if (runtimeRoot != null)
            {
                Object.DestroyImmediate(runtimeRoot);
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (UtilitiesManager.Instance != null)
            {
                Object.DestroyImmediate(UtilitiesManager.Instance.gameObject);
            }
        }

        [Test]
        public void Resync_OpensMarketWhenElectricityTierRestoredAtNight()
        {
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();

            var clockGo = new GameObject("ClockResyncTest");
            GameClock clock = clockGo.AddComponent<GameClock>();
            clock.SetTime(22, 0);
            NightMarketController controller = clockGo.AddComponent<NightMarketController>();
            controller.Initialize();

            manager.Electricity.SetTierForTesting(0);
            controller.SyncFromClock();
            Assert.IsFalse(controller.IsNightMarketOpen);

            manager.Electricity.SetTierForTesting(1);
            controller.SyncFromClock();
            Assert.IsTrue(
                controller.IsNightMarketOpen,
                "Market opens at night when electricity tier >= 1 (logic applied by Resync.SyncFromClock on CityIndoor).");

            Object.DestroyImmediate(clockGo);
        }
    }
}
