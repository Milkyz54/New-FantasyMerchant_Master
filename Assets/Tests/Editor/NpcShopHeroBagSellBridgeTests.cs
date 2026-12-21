using FantasyMerchant.Farm;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class NpcShopHeroBagSellBridgeTests
    {
        [Test]
        public void ForestLoot_PurchaseFailureNeverDebitsHero()
        {
            var go = new GameObject("shop_full");
            try
            {
                var ledger = go.AddComponent<LedgerSystem>();
                var inv = go.AddComponent<InventorySystem>();
                ledger.SetStartingGold(100);
                ledger.Initialize();
                HeroInventorySystem.ClearInstanceForTests();
                bool Buy(int n) => NpcShopPurchaseGrantBridge.TryPurchaseAndGrantHeroBag("FlowerFeed", n, ledger, inv);
                Assert.IsFalse(Buy(1));
                Assert.AreEqual(100, ledger.Gold, "No hero bag");
                var bag = go.AddComponent<HeroInventorySystem>();
                bag.RegisterInstanceForEditModeTests();
                var hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                Assert.IsFalse(Buy(536870913)); // 8 * n would wrap to 8
                Assert.IsFalse(Buy(20));
                Assert.Zero(bag.CountItem(hero, "FlowerFeed"));
                int slots = bag.GetSlotCount(hero);
                var fill = ItemDatabase.GetAllItemEntriesSnapshot().FindAll(e => e.id != "FlowerFeed");
                for (int i = 0; i < slots; i++)
                    Assert.IsTrue(bag.TryAddItem(hero, fill[i].id, 1));
                Assert.IsFalse(Buy(1));
                Assert.AreEqual(100, ledger.Gold, "Full hero bag");
                Assert.IsTrue(bag.TryRemoveItem(hero, fill[0].id, 1));
                Assert.IsTrue(Buy(2));
                Assert.IsFalse(Buy(2));
                Assert.AreEqual(84, ledger.Gold);
                Assert.AreEqual(2, bag.CountItem(hero, "FlowerFeed"));
            }
            finally
            {
                WildMushroomWorldState.ClearAll();
                WinterForestWorldState.ClearAll();
                Object.DestroyImmediate(go);
                HeroInventorySystem.ClearInstanceForTests();
            }
        }

        [TestCase("FD-NEW01")]
        [TestCase("FD-NEW02")]
        [TestCase("FD-NEW03")]
        [TestCase("FD-NEW04")]
        public void ForestLoot_CraftingCommitsOnlyCompleteRecipe(string id)
        {
            var go = new GameObject("forest_food");
            try
            {
                var bag = go.AddComponent<HeroInventorySystem>();
                bag.RegisterInstanceForEditModeTests();
                var hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                var inv = go.AddComponent<InventorySystem>();
                var recipes = go.AddComponent<FoodCraftRecipeSystem>();
                recipes.RegisterInstanceForEditModeTests();
                Assert.IsTrue(recipes.TryGetRecipe(id, out var recipe));
                // Integration 2026-12-21: the owner kept the season plan's §13 recipes, which take two or three parts and
                // up to two of one part; every part gets one more than the recipe needs, so one of each is left after.
                var parts = recipe.inputs;
                var last = parts[parts.Length - 1];
                for (int p = 0; p < parts.Length - 1; p++) Assert.IsTrue(bag.TryAddItem(hero, parts[p].itemId, parts[p].qty + 1));
                Assert.IsFalse(recipes.TryCraft(id, inv), "a missing part spends nothing");
                for (int p = 0; p < parts.Length - 1; p++) Assert.AreEqual(parts[p].qty + 1, bag.CountItem(hero, parts[p].itemId));
                Assert.IsTrue(bag.TryAddItem(hero, last.itemId, last.qty + 1));
                var fill = ItemDatabase.GetAllItemEntriesSnapshot().FindAll(e => !System.Array.Exists(parts, q => q.itemId == e.id) && e.id != recipe.outputItemId);
                for (int i = 0; i < bag.GetSlotCount(hero) - parts.Length; i++) Assert.IsTrue(bag.TryAddItem(hero, fill[i].id, 1));
                Assert.IsFalse(recipes.TryCraft(id, inv), "a full bag spends nothing");
                Assert.AreEqual(last.qty + 1, bag.CountItem(hero, last.itemId));
                Assert.IsTrue(bag.TryRemoveItem(hero, fill[0].id, 1));
                Assert.IsTrue(recipes.CanCraft(id, inv));
                Assert.IsTrue(recipes.TryCraft(id, inv));
                foreach (var part in parts) Assert.AreEqual(1, bag.CountItem(hero, part.itemId), part.itemId);
                Assert.AreEqual(1, bag.CountItem(hero, recipe.outputItemId));
                int cost = 0;                                  // parts at what they sell for; salt only at what it costs (plan §6.1)
                foreach (var part in parts)
                {
                    Assert.IsTrue(ItemDatabase.TryGetItem(part.itemId, out ItemDbEntry e), part.itemId);
                    cost += (e.sellPrice > 0 ? e.sellPrice : e.npcBuyPrice) * part.qty;
                }
                Assert.That(ItemDatabase.GetSuggestedSellPrice(recipe.outputItemId) / (float)cost, Is.InRange(1.15f, 1.50f));
            }
            finally
            {
                Object.DestroyImmediate(go);
                HeroInventorySystem.ClearInstanceForTests();
                FoodCraftRecipeSystem.ClearInstanceForTests();
            }
        }

        // Integration 2026-12-21 (owner): a picked SHR001/002/004 lands in the bag as Common/Forest/Golden Mushroom.
        [TestCase("SHR001", "CommonMushroom")]
        [TestCase("SHR002", "ForestMushroom")]
        [TestCase("SHR004", "GoldenMushroom")]
        [TestCase("WinterMushroom", "WinterMushroom")]
        [TestCase("IceFish", "IceFish")]
        [TestCase("FishMeat", "FishMeat")]
        [TestCase("DeerMeat", "DeerMeat")]
        public void ForestLoot_PickupAndSalePaysDisplayedQuote(string spawnId, string bagId)
        {
            string id = bagId;
            var go = new GameObject("forest_sale");
            try
            {
                var bag = go.AddComponent<HeroInventorySystem>();
                bag.RegisterInstanceForEditModeTests();
                var ledger = go.AddComponent<LedgerSystem>();
                ledger.Initialize();
                int start = ledger.Gold;
                string hero = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
                const string key = "test_pickup";
                if (spawnId.StartsWith("SHR"))
                {
                    WildMushroomWorldState.AddBatch(new[] { new WildMushroomSpawnEntry { entryId = key, itemId = spawnId } });
                    Assert.IsTrue(WildMushroomWorldState.TryCollect(key));
                    Assert.IsFalse(WildMushroomWorldState.TryCollect(key));
                }
                else
                {
                    var kind = id switch {
                        "DeerMeat" => WinterForestSpawnKind.Deer,
                        "IceFish" => WinterForestSpawnKind.IceFish,
                        "FishMeat" => WinterForestSpawnKind.CommonFish,
                        _ => WinterForestSpawnKind.WinterMushroom
                    };
                    WinterForestWorldState.AddBatch(new[] { new WinterForestSpawnEntry { entryId = key, spawnKind = kind } });
                    Assert.IsTrue(WinterForestWorldState.TryCollect(key));
                    Assert.IsFalse(WinterForestWorldState.TryCollect(key));
                }
                Assert.AreEqual(1, bag.CountItem(hero, id));
                int quote = NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id);
                Assert.Greater(quote, 0);
                Assert.IsTrue(NpcShopHeroBagSellBridge.TrySellOneFromHeroBag(id));
                Assert.AreEqual(start + quote, ledger.Gold);
                Assert.AreEqual(0, bag.CountItem(hero, id));
                Assert.IsFalse(NpcShopHeroBagSellBridge.TrySellOneFromHeroBag(id));
                Assert.AreEqual(start + quote, ledger.Gold);
            }
            finally
            {
                WildMushroomWorldState.ClearAll();
                WinterForestWorldState.ClearAll();
                Object.DestroyImmediate(go);
                HeroInventorySystem.ClearInstanceForTests();
            }
        }

        [Test]
        public void TrySellOneFromHeroBag_RemovesStackAndCreditsLedger()
        {
            ItemDatabase.EnsureLoaded();
            var heroGo = new GameObject("hero_inv");
            var ledGo = new GameObject("led");
            HeroInventorySystem heroInv = heroGo.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            LedgerSystem led = ledGo.AddComponent<LedgerSystem>();
            led.Initialize();
            string heroId = HeroProgressionRules.MerchantHeroId;

            Assert.IsTrue(heroInv.TryAddItem(heroId, "FlowerFeed", 2));
            Assert.IsTrue(NpcShopHeroBagSellBridge.TrySellOneFromHeroBag("FlowerFeed"));
            Assert.AreEqual(1, heroInv.CountItem(heroId, "FlowerFeed"));
            // V9 §4.3 — a shop-bought item sells back for at most floor(npcBuyPrice x 0.95),
            // so FlowerFeed at a buy price of 8 returns 7. Pre-rule this test expected 8.
            Assert.AreEqual(7, led.Gold);

            Object.DestroyImmediate(heroGo);
            Object.DestroyImmediate(ledGo);
            HeroInventorySystem.ClearInstanceForTests();
        }
    }
}
