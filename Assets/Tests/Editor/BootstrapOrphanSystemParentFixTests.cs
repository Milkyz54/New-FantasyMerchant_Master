using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BootstrapOrphanSystemParentFixTests
    {
        [Test]
        public void ReparentSpawnedSystemsUnderBootstrap_ParentsRootLedgerUnderBootstrap()
        {
            ClearGameBootstrapperInstance();

            var bootstrapGo = new GameObject("GameBootstrapper");
            var bootstrapper = bootstrapGo.AddComponent<GameBootstrapper>();
            AssignGameBootstrapperInstance(bootstrapper);

            var ledgerGo = new GameObject("LedgerSystem");
            ledgerGo.AddComponent<LedgerSystem>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreEqual(bootstrapGo.transform, ledgerGo.transform.parent);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(bootstrapGo);
            ClearGameBootstrapperInstance();
        }

        private static void AssignGameBootstrapperInstance(GameBootstrapper bootstrapper)
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(inst, "GameBootstrapper.Instance property missing.");
            inst.SetValue(null, bootstrapper);
        }

        private static void ClearGameBootstrapperInstance()
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);

            GameBootstrapper[] boots = Object.FindObjectsByType<GameBootstrapper>(FindObjectsSortMode.None);
            for (int i = 0; i < boots.Length; i++)
            {
                if (boots[i] != null)
                {
                    Object.DestroyImmediate(boots[i].gameObject);
                }
            }
        }
    }
}
