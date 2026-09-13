using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilityPlacedBuildingTierSessionTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            UtilityPlacedBuildingSaveBridge.ClearForTests();
        }

        [Test]
        public void ReopenPanel_KeepsTier2_AfterUpgrade()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase2);
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(1);
            UtilityBlueprintRegistry.MarkBuilt("UT001");

            LedgerSystem ledger = new GameObject("Ledger").AddComponent<LedgerSystem>();
            ledger.SetStartingGold(50_000);
            ledger.Initialize();
            Assert.IsTrue(manager.Electricity.TryUpgradeTier(ledger, out _));
            Assert.AreEqual(2, manager.Electricity.Tier);

            UtilitiesManager secondResolve = UtilitiesManager.GetOrCreateForTests();
            Assert.AreEqual(2, secondResolve.Electricity.Tier);
            UtilityTierEntry next = secondResolve.Electricity.GetNextTierEntry();
            Assert.IsNotNull(next);
            Assert.AreEqual(3, next.tier);

            Object.DestroyImmediate(ledger.gameObject);
        }
    }
}
