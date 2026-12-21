using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// FarmEnhancement_Design_v1_3 §1.3: a broken tool is repaired at the craft NPC for 20 gold (common) or 60 (rare).
    /// Until 2026-12-21 only worn gear could be repaired, and a new tool bought at the shop came out as broken as the
    /// old one, because wear is kept by item name. The rare tools (B-2b/4b/5b/6b) could be crafted but not held.
    /// </summary>
    public sealed class FarmToolRepairAndRareToolV9Tests
    {
        private static readonly string[] CommonTools = { "WateringCan", "Shovel", "Axe", "Sickle", "Hoe", "FishingRod" };
        private static readonly string[] RareTools = { "RareWateringCan", "RareShovel", "RareAxe", "RareSickle", "RareHoe", "RareFishingRod" };

        private GameObject _host;
        private LedgerSystem _ledger;
        private string _hero;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            DurabilityRepairSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            ActiveFarmToolStore.ResetForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("FarmToolRepairTestHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<DurabilityRepairSystem>().RegisterInstanceForEditModeTests();
            _ledger = EquipmentIntegrationTestHost.AddLedgerWithGold(_host, 5000);
            HeroProgressionDataCatalog.EnsureLoaded();
            ItemDatabase.EnsureLoaded();
            _hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
        }

        [TearDown]
        public void TearDown()
        {
            DurabilityRepairSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            ActiveFarmToolStore.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            EquipmentDurabilitySaveBridge.ClearSaved();
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void EveryBrokenTool_IsRepairedAtTheCraftNpc_ForTheDesignPrice()
        {
            foreach (string tool in CommonTools.Concat(RareTools))
            {
                bool rare = RareTools.Contains(tool);
                Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(_hero, tool, 1), tool);
                EquipmentDurabilityStore.SetCurrent(tool, 0);

                int gold = _ledger.Gold;
                Assert.IsTrue(DurabilityRepairSystem.Instance.TryRepair(tool, out string message), tool + ": " + message);
                Assert.AreEqual(rare ? 60 : 20, gold - _ledger.Gold, tool + " repair price (§1.3)");
                Assert.AreEqual(rare ? 200 : 100, EquipmentDurabilityStore.GetCurrent(tool), tool + " comes back whole");
            }
        }

        [Test]
        public void RareTools_LastTwiceAsLong_AndWornGearStaysAtAHundred()
        {
            Assert.AreEqual(100, EquipmentDurabilityRules.GetMaxDurability("Axe"));
            Assert.AreEqual(200, EquipmentDurabilityRules.GetMaxDurability("RareAxe"));
            Assert.AreEqual(100, EquipmentDurabilityRules.GetMaxDurability("SteelSword"));
            Assert.AreEqual(100, EquipmentDurabilityRules.GetMaxDurability("WP-MC01"));
            Assert.AreEqual(50, DurabilityRepairV12Rules.GetRepairGoldCost("SteelSword", 0), "worn gear keeps its own price");
        }

        [Test]
        public void ANewToolFromTheShop_IsNotBrokenLikeTheOldOne()
        {
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(_hero, "Axe", 1));
            EquipmentDurabilityStore.SetCurrent("Axe", 0);

            int gold = _ledger.Gold;
            Assert.IsTrue(NpcShopPurchaseGrantBridge.TryPurchaseAndGrantHeroBag("Axe", 1, _ledger, InventorySystem.Instance));
            Assert.AreEqual(ItemDatabase.GetNpcBuyPrice("Axe"), gold - _ledger.Gold);
            Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent("Axe"));
        }

        [Test]
        public void TheRepairTab_ListsTools_TheRefineTabDoesNot()
        {
            HeroInventorySystem.Instance.TryAddItem(_hero, "Hoe", 1);
            HeroInventorySystem.Instance.TryAddItem(_hero, "SteelSword", 1);
            HeroInventorySystem.Instance.TryAddItem(_hero, "WoodLog", 3);

            var repair = NpcCraftWorkstationRefineListBridge.CollectAllGearStacks().Select(r => r.itemId).ToList();
            var refine = NpcCraftWorkstationRefineListBridge.CollectRefinableRows().Select(r => r.itemId).ToList();
            CollectionAssert.Contains(repair, "Hoe");
            CollectionAssert.Contains(repair, "SteelSword");
            CollectionAssert.DoesNotContain(repair, "WoodLog");
            CollectionAssert.DoesNotContain(refine, "Hoe", "tools have no upgrade level");
            CollectionAssert.Contains(refine, "SteelSword");
        }

        [Test]
        public void ARareTool_DoesTheWorkOfTheCommonOne()
        {
            foreach ((string rare, string common) in new[] { ("RareAxe", "Axe"), ("RareShovel", "Shovel"), ("RareSickle", "Sickle"), ("RareHoe", "Hoe") })
            {
                Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(rare), rare);
                Assert.AreEqual(FarmGatherOutcome.Success, FarmGatherRules.ResolveEquippedOutcome(rare, common, 1, 200), rare);
                Assert.AreEqual(FarmGatherOutcome.ToolBroken, FarmGatherRules.ResolveEquippedOutcome(rare, common, 1, 0), rare);
            }

            Assert.AreEqual(FarmGatherOutcome.WrongTool, FarmGatherRules.ResolveEquippedOutcome("RareAxe", "Shovel", 1, 200));
            Assert.IsFalse(FarmToolEquipRules.IsEquippableFarmTool("AutoWateringCan"), "the deprecated can stays out");

            HeroInventorySystem.Instance.TryAddItem(_hero, "RareHoe", 1);
            Assert.IsTrue(FarmToolSystem.TryEquipFromHeroBag("RareHoe"));
            Assert.IsTrue(FarmToolSystem.IsEquippedTool("Hoe"));
            EquipmentDurabilityStore.SetCurrent("Hoe", 0);
            Assert.AreEqual(FarmGatherOutcome.Success, FarmToolSystem.ResolveEquippedGatherOutcome("Hoe"),
                "a broken common hoe in the bag says nothing about the rare one in the hand");
        }

        [Test]
        public void RareToolYields_AreTheDesignNumbers()
        {
            Assert.AreEqual(2, FarmGatherRareDropRules.ResolveQuantity("Axe", 2, 0.99f), "common tools are unchanged");
            Assert.AreEqual(4, FarmGatherRareDropRules.ResolveQuantity("RareShovel", 2, 0f), "stone ×2");
            Assert.AreEqual(2, FarmGatherRareDropRules.ResolveQuantity("RareHoe", 1, 0f), "clay 2 a swing");
            Assert.AreEqual(2, FarmGatherRareDropRules.ResolveQuantity("RareAxe", 2, 0f));
            Assert.AreEqual(3, FarmGatherRareDropRules.ResolveQuantity("RareAxe", 2, 0.5f));
            Assert.AreEqual(4, FarmGatherRareDropRules.ResolveQuantity("RareSickle", 2, 0.999f));

            Assert.IsTrue(FarmGatherRareDropRules.TryRollBonus("RareShovel", 0.19f, out string ore));
            Assert.AreEqual("IronOre", ore);
            Assert.IsFalse(FarmGatherRareDropRules.TryRollBonus("RareShovel", 0.20f, out _));
            Assert.IsTrue(FarmGatherRareDropRules.TryRollBonus("RareAxe", 0.14f, out string wood));
            Assert.AreEqual("RareWood", wood);
            Assert.IsFalse(FarmGatherRareDropRules.TryRollBonus("RareAxe", 0.15f, out _));
            Assert.IsTrue(FarmGatherRareDropRules.TryRollBonus("RareSickle", 0.09f, out string fiber));
            Assert.AreEqual("SpecialFiber", fiber);
            Assert.IsFalse(FarmGatherRareDropRules.TryRollBonus("Axe", 0f, out _), "a common axe finds nothing extra");
            foreach (string id in new[] { "IronOre", "RareWood", "SpecialFiber" })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id + " must exist to land in the bag");
            }
        }

        [Test]
        public void TheRareHoe_OpensThreeCellsInARow()
        {
            CollectionAssert.AreEqual(new[] { Vector2Int.zero }, HoeAreaRules.CellsPerSwing("Hoe"));
            CollectionAssert.AreEqual(new[] { Vector2Int.zero, Vector2Int.left, Vector2Int.right }, HoeAreaRules.CellsPerSwing("RareHoe"));
        }

        [Test]
        public void ABrokenWateringCan_DoesNotWater()
        {
            HeroInventorySystem.Instance.TryAddItem(_hero, "WateringCan", 1);
            Assert.IsTrue(FarmToolSystem.TryEquipFromHeroBag("WateringCan"));
            EquipmentDurabilityStore.SetCurrent("WateringCan", 0);

            var go = new GameObject("TileForBrokenCan");
            try
            {
                WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
                tile.Configure(Vector3.one, WorldFarmTileState.Seeded);
                WateringCanChargeRuntime.RefillToMax();
                Assert.IsFalse(WateringCanAction.TryWater(tile), "§1.3: durability 0 = the tool cannot be used");
                Assert.AreEqual(WorldFarmTileState.Seeded, tile.State);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
