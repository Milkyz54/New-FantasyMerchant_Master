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
                string a = recipe.inputs[0].itemId, b = recipe.inputs[1].itemId;
                Assert.IsTrue(bag.TryAddItem(hero, a, 2));
                Assert.IsFalse(recipes.TryCraft(id, inv));
                Assert.AreEqual(2, bag.CountItem(hero, a));
                Assert.IsTrue(bag.TryAddItem(hero, b, 2));
                var fill = ItemDatabase.GetAllItemEntriesSnapshot().FindAll(e => e.id != a && e.id != b && e.id != recipe.outputItemId);
                for (int i = 0; i < bag.GetSlotCount(hero) - 2; i++) Assert.IsTrue(bag.TryAddItem(hero, fill[i].id, 1));
                Assert.IsFalse(recipes.TryCraft(id, inv));
                Assert.AreEqual(2, bag.CountItem(hero, b));
                Assert.IsTrue(bag.TryRemoveItem(hero, fill[0].id, 1));
                Assert.IsTrue(recipes.CanCraft(id, inv));
                Assert.IsTrue(recipes.TryCraft(id, inv));
                Assert.AreEqual(1, bag.CountItem(hero, a));
                Assert.AreEqual(1, bag.CountItem(hero, b));
                Assert.AreEqual(1, bag.CountItem(hero, recipe.outputItemId));
                int cost = ItemDatabase.GetSuggestedSellPrice(a) + ItemDatabase.GetSuggestedSellPrice(b);
                Assert.That(ItemDatabase.GetSuggestedSellPrice(recipe.outputItemId) / (float)cost, Is.InRange(1.15f, 1.50f));
            }
            finally
            {
                Object.DestroyImmediate(go);
                HeroInventorySystem.ClearInstanceForTests();
                FoodCraftRecipeSystem.ClearInstanceForTests();
            }
        }

        [TestCase("SHR001")]
        [TestCase("SHR002")]
        [TestCase("SHR004")]
        [TestCase("WinterMushroom")]
        [TestCase("IceFish")]
        [TestCase("FishMeat")]
        [TestCase("DeerMeat")]
        public void ForestLoot_PickupAndSalePaysDisplayedQuote(string id)
        {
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
                if (id.StartsWith("SHR"))
                {
                    WildMushroomWorldState.AddBatch(new[] { new WildMushroomSpawnEntry { entryId = key, itemId = id } });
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
