using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardProgressionBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            EconomyDashboard[] dashboards = Object.FindObjectsByType<EconomyDashboard>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < dashboards.Length; i++)
            {
                if (dashboards[i] != null)
                {
                    Object.DestroyImmediate(dashboards[i].gameObject);
                }
            }
        }

        [Test]
        public void ApplyPhase_Phase3_ActivatesDashboardHost()
        {
            EconomyDashboardProgressionBridge.Subscribe();

            GameObject host = new GameObject("__EconomyDashboardHost_Test");
            host.SetActive(false);
            host.AddComponent<EconomyDashboard>();

            GamePhaseManager.SetPhase(GamePhase.Phase3);

            Assert.IsTrue(host.activeSelf, "Progression bridge should activate dashboard when phase is 3");
            Object.DestroyImmediate(host);
        }
    }
}
