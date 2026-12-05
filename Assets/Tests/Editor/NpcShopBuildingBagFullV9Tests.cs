using System.Collections.Generic;
using System.IO;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Building shop — a full hero bag must refuse the purchase in silence no longer.
    ///
    /// <para>A bought building goes to the hero bag, and <c>BuildingSystem.TryBuyFromNpc</c> checks for
    /// room before it charges anything. That part was right. What was missing was any sign of it on
    /// screen: the row's Buy button stayed live, the click did nothing, and the only explanation was a
    /// console line the player never sees - so the honest refusal read as "the shop ate my gold".</para>
    ///
    /// <para>Items bought in the same panel have toasted for this all along; buildings took the other
    /// branch, which returned the bool straight to the caller and dropped it.</para>
    /// </summary>
    public sealed class NpcShopBuildingBagFullV9Tests
    {
        /// <summary>SV001 Tavern — unlockLevel 1, the cheapest building a new player can reach.</summary>
        private const string TargetBuildingId = "SV001";

        private const string PanelPath = "Assets/Scripts/UI/NpcShopPanel.cs";

        private GameObject ledgerGo, invGo, buildingGo, heroGo;

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            foreach (GameObject go in new[] { buildingGo, invGo, ledgerGo, heroGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        [Test]
        public void AFullHeroBag_RefusesTheBuilding_WithoutTakingAnyGold()
        {
            BuildingSystem buildings = BuildSystems(out LedgerSystem ledger);
            FillEveryBagSlotExcept(TargetBuildingId);

            Assert.IsFalse(
                HeroInventoryBagSpaceRules.CanFit(HeroProgressionRules.MerchantHeroId, TargetBuildingId, 1),
                "Test setup failed to fill the bag - the rest of this proves nothing.");

            int goldBefore = ledger.Gold;
            Assert.IsFalse(
                buildings.TryBuyFromNpc(TargetBuildingId),
                "A building was handed over with nowhere to put it.");
            Assert.AreEqual(
                goldBefore,
                ledger.Gold,
                "Gold moved on a refused purchase. The bag check must stay ahead of TryRecordExpense.");
        }

        [Test]
        public void AnEmptyHeroBag_HasRoom_ForTheSameBuilding()
        {
            // The other half of the pair: without it, a refusal for some unrelated reason would look
            // like a pass above.
            BuildSystems(out _);

            Assert.IsTrue(
                HeroInventoryBagSpaceRules.CanFit(HeroProgressionRules.MerchantHeroId, TargetBuildingId, 1),
                $"An empty hero bag has no room for {TargetBuildingId}; the full-bag test above is "
                + "then passing for the wrong reason.");
        }

        [Test]
        public void TheShopPanel_SaysSomething_WhenTheBagIsFull()
        {
            string src = File.ReadAllText(PanelPath);
            int at = src.IndexOf("private static bool TryPurchase", System.StringComparison.Ordinal);
            Assert.Greater(at, -1, $"TryPurchase is gone from {PanelPath}; this test needs updating.");
            int end = src.IndexOf("private void SetBuySellMode", System.StringComparison.Ordinal);
            Assert.Greater(end, at, $"Could not find the end of TryPurchase in {PanelPath}.");
            string tryPurchase = src.Substring(at, end - at);

            int guard = tryPurchase.IndexOf("HeroInventoryBagSpaceRules.CanFit", System.StringComparison.Ordinal);
            Assert.Greater(
                guard,
                -1,
                "The building branch no longer checks for bag room, so a full bag refuses the purchase "
                + "with nothing on screen - the click looks like the shop took the gold and gave "
                + "nothing back.");

            int buy = tryPurchase.IndexOf("TryPurchaseBuildingFromNpc", System.StringComparison.Ordinal);
            Assert.Greater(
                buy,
                guard,
                "The bag check has to run before the purchase call, not after it.");
            StringAssert.Contains(
                "ErrorToastBridge.ShowBagFull()",
                tryPurchase.Substring(guard, buy - guard),
                "The bag check no longer tells the player anything.");
        }

        private BuildingSystem BuildSystems(out LedgerSystem ledger)
        {
            BuildingDataCatalog.EnsureLoaded();

            ledgerGo = new GameObject("__BagFullTest_Ledger");
            invGo = new GameObject("__BagFullTest_Inventory");
            buildingGo = new GameObject("__BagFullTest_Buildings");
            heroGo = new GameObject("__BagFullTest_HeroBag");

            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(5000);
            ledger.Initialize();

            invGo.AddComponent<InventorySystem>();

            HeroInventorySystem heroInv = heroGo.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();

            return buildingGo.AddComponent<BuildingSystem>();
        }

        /// <summary>
        /// Fills every slot with a different building id. Different on purpose: a repeat of the target
        /// would stack into a slot that is already taken and leave the bag able to accept one more.
        /// </summary>
        private static void FillEveryBagSlotExcept(string keepOut)
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            List<string> ids = new List<string>();
            BuildingEntryJson[] all = BuildingDataCatalog.Database?.buildings;
            Assert.IsNotNull(all, "BuildingDB.json did not load.");
            for (int i = 0; i < all.Length && ids.Count < HeroInventoryRules.SlotsPerHero; i++)
            {
                if (all[i] != null && !string.Equals(all[i].id, keepOut))
                {
                    ids.Add(all[i].id);
                }
            }

            Assert.AreEqual(
                HeroInventoryRules.SlotsPerHero,
                ids.Count,
                "BuildingDB.json no longer has enough distinct entries to fill a hero bag.");

            for (int i = 0; i < ids.Count; i++)
            {
                Assert.IsTrue(
                    heroInv.TryAddItem(HeroProgressionRules.MerchantHeroId, ids[i], 1),
                    $"Could not put '{ids[i]}' in the bag while filling it.");
            }
        }
    }
}
