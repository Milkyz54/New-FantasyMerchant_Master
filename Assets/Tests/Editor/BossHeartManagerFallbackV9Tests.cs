using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 round 6 step 0 #6 — a runtime-created BossHeartManager (no serialized loader/calculator) can still drop hearts.</summary>
    public class BossHeartManagerFallbackV9Tests
    {
        [Test]
        public void RuntimeCreatedManager_ResolvesLoaderAndCalculator_FirstHeartDrops()
        {
            var go = new GameObject("BossHeartManager");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inv");
            try
            {
                var manager = go.AddComponent<BossHeartManager>(); // like GameBootstrapper.EnsureComponent
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                var inventory = invGo.AddComponent<InventorySystem>();
                ledger.Initialize();
                inventory.Initialize();
                manager.Initialize(ledger, inventory);

                Assert.IsNotNull(go.GetComponent<BossHeartTableLoader>());
                Assert.IsNotNull(go.GetComponent<BossHeartDropCalculator>());
                Assert.IsTrue(manager.TryRollAndGrant("BOSS_T1", new DropContext(), "test"), "first heart is guaranteed");
                Assert.AreEqual(1, inventory.GetCount("HEART_T1"), "row BOSS_T1 → HEART_T1 from BossHeartDropTable.csv");
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(ledgerGo);
                Object.DestroyImmediate(invGo);
            }
        }
    }
}
