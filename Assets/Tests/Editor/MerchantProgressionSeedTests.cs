using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class MerchantProgressionSeedTests
    {
        [TearDown]
        public void TearDown()
        {
            MerchantProgressionSystem.ClearInstanceForTests();
            MerchantProgressionSaveBridge.ClearForTests();
        }

        [Test]
        public void ApplyIfUnset_WithZeroExp_StaysLevelOne()
        {
            var host = new GameObject("MerchantProgressionTest");
            MerchantProgressionSystem system = host.AddComponent<MerchantProgressionSystem>();
            system.ResetRuntimeForTests();

            MerchantProgressionSeedBridge.ApplyIfUnset(system);

            Assert.AreEqual(0, system.GetTotalExp());
            Assert.AreEqual(1, system.GetLevel());
            Object.DestroyImmediate(host);
        }

        [Test]
        public void ApplyIfUnset_WithExistingExp_DoesNotChange()
        {
            var host = new GameObject("MerchantProgressionTest");
            MerchantProgressionSystem system = host.AddComponent<MerchantProgressionSystem>();
            system.SetTotalExp(80, syncPlayerLevel: false);

            MerchantProgressionSeedBridge.ApplyIfUnset(system);

            Assert.AreEqual(80, system.GetTotalExp());
            Assert.AreEqual(2, system.GetLevel());
            Object.DestroyImmediate(host);
        }
    }
}
