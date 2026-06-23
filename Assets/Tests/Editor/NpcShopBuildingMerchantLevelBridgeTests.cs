using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcShopBuildingMerchantLevelBridgeTests
    {
        private const string HostName = "__MerchantProgressionHost";

        [SetUp]
        public void SetUp()
        {
            ClearMerchantProgressionHostForTests();
        }

        [TearDown]
        public void TearDown()
        {
            ClearMerchantProgressionHostForTests();
        }

        private static void ClearMerchantProgressionHostForTests()
        {
            MerchantProgressionSystem.ClearInstanceForTests();
            GameObject host = GameObject.Find(HostName);
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void ResolveForBuildingShopGate_UsesMerchantProgressionWhenPresent()
        {
            var go = new UnityEngine.GameObject("MerchantProgressionTest");
            var system = go.AddComponent<MerchantProgressionSystem>();
            system.RegisterInstanceForEditModeTests();
            system.SetTotalExp(930, syncPlayerLevel: false);

            Assert.AreEqual(6, NpcShopBuildingMerchantLevelBridge.ResolveForBuildingShopGate());

            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveForBuildingShopGate_HydratesFromSavedExpWhenRuntimeEmpty()
        {
            MerchantProgressionSaveBridge.ClearForTests();
            PlayerPrefs.SetString(
                MerchantProgressionSaveBridge.PlayerPrefsKey,
                "{\"totalExp\":930}");
            PlayerPrefs.Save();

            var go = new UnityEngine.GameObject("MerchantProgressionHydrateTest");
            var system = go.AddComponent<MerchantProgressionSystem>();
            system.RegisterInstanceForEditModeTests();

            Assert.AreEqual(6, NpcShopBuildingMerchantLevelBridge.ResolveForBuildingShopGate());
            Assert.AreEqual(930, system.GetTotalExp());

            MerchantProgressionSaveBridge.ClearForTests();
            Object.DestroyImmediate(go);
        }
    }
}
