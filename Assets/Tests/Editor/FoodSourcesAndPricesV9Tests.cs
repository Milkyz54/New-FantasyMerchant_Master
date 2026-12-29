using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// 2026-12-21 audit: 11 dishes could never be cooked (chicken meat, salmon and water came from nowhere) and grilled
    /// fish sold for 4.5 times its parts. Owner: food sells for no more than 1.5 times what goes into it (plan §6.1).
    /// </summary>
    public sealed class FoodSourcesAndPricesV9Tests
    {
        private static readonly string[] Gear = { "SteelSword", "MagicShield" };

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void NoDish_SellsForMoreThanOneAndAHalfTimesItsParts()
        {
            foreach (FoodCraftRecipeJson recipe in Recipes().Where(r => !Gear.Contains(r.outputItemId)))
            {
                int parts = recipe.inputs.Sum(i => PartValue(i.itemId) * i.qty);
                int price = Item(recipe.outputItemId).sellPrice;
                Assert.LessOrEqual(price, parts * 1.5f, $"{recipe.id} {recipe.outputItemId}: {price} from {parts} of parts");
            }
        }

        [Test]
        public void EveryDish_CanBeMadeFromWhatTheGameGives()
        {
            var have = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (string line in Resources.Load<TextAsset>("Data/CropData").text.Split('\n').Skip(1))
            {
                string[] c = line.Trim().Split(',');
                if (c.Length > 2 && !line.StartsWith("#"))
                {
                    have.Add(c[2]);
                }
            }

            foreach (string line in Resources.Load<TextAsset>("Data/DungeonItemDropTable").text.Split('\n').Skip(1))
            {
                string[] c = line.Trim().Split(',');                     // Floor,ItemId,MinAmount,MaxAmount,DropRate,MonsterTypeId
                if (c.Length > 1)
                {
                    have.Add(c[1]);
                }
            }

            have.Add("BossHeart");                                      // RaidBossEnemy.bossDropItemId

            foreach (ItemDbEntry e in ItemDatabase.GetAllItemEntriesSnapshot().Where(e => e.npcBuyPrice > 0 && !string.IsNullOrWhiteSpace(e.npcShopId)))
            {
                have.Add(e.id);
            }

            foreach (string animal in new[] { "AN001", "AN002", "AN-NEW01", "AN-NEW02" })
            {
                Assert.IsTrue(ItemDatabase.TryGetAnimalDefinition(animal, out AnimalFarmDefJson def), animal);
                have.Add(def.productItemId);
                if (!string.IsNullOrWhiteSpace(def.byproductItemId))
                {
                    have.Add(def.byproductItemId);
                }
            }

            foreach (string lake in new[] { "fish_red", "fish_carp", "fish_gold", "fish_marlin", "fish_dragon", "fish_sword" })
            {
                have.Add(FishingLakeCatchIdRules.MapLakeRollToFarmCatchId(lake));
            }

            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                have.Add(FarmGatherRules.GetSpec(kind).OutputItemId);
            }

            have.UnionWith(FantasyMerchant.Sea.SeaFish.All.Select(fish => fish.Id));     // The Long Blue
            have.UnionWith(new[] { FarmGatherRareDropRules.IronOreId, FarmGatherRareDropRules.RareWoodId, FarmGatherRareDropRules.SpecialFiberId });

            for (int roll = 0; roll < 100; roll++)                       // rainy-season mushrooms, as they land in the bag
            {
                string spawn = WildMushroomSpawnRules.RollMushroomItemId(roll);
                if (WildMushroomSpawnRules.IsValidPickup(spawn))
                {
                    have.Add(WildMushroomSpawnRules.ResolveBagItemId(spawn));
                }
            }

            foreach (WinterForestSpawnKind kind in System.Enum.GetValues(typeof(WinterForestSpawnKind)))
            {
                string winterItem = WinterForestSpawnRules.ResolveItemId(kind);
                if (!string.IsNullOrEmpty(winterItem))
                {
                    have.Add(winterItem);
                }
            }

            have.Add(WinterForestSpawnRules.DeerMeatId);                 // WinterForestDeerInteract

            List<FoodCraftRecipeJson> left = Recipes().ToList();
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (FoodCraftRecipeJson r in left.ToList())
                {
                    if (r.inputs.All(i => have.Contains(i.itemId)))
                    {
                        have.Add(r.outputItemId);
                        left.Remove(r);
                        grew = true;
                    }
                }
            }

            CollectionAssert.IsEmpty(left.Select(r => r.id + " " + r.outputItemId + " needs " +
                string.Join("+", r.inputs.Where(i => !have.Contains(i.itemId)).Select(i => i.itemId))));
        }

        [Test]
        public void TheChicken_GivesItsMeatWithTheEgg()
        {
            var go = new GameObject("ChickenMeatInventory");
            try
            {
                InventorySystem inventory = go.AddComponent<InventorySystem>();
                inventory.Initialize();
                Assert.IsTrue(ItemDatabase.TryGetAnimalDefinition("AN002", out AnimalFarmDefJson chicken));
                Assert.AreEqual("ChickenEgg", chicken.productItemId);
                Assert.AreEqual("Collected Chicken Meat x1", AnimalAffectionProductionBridge.GrantByproduct(inventory, chicken));
                Assert.AreEqual(1, inventory.GetCount("ChickenMeat"));
                Assert.IsTrue(ItemDatabase.TryGetAnimalDefinition("AN001", out AnimalFarmDefJson bee));
                Assert.IsNull(AnimalAffectionProductionBridge.GrantByproduct(inventory, bee), "the bee gives honey and nothing more");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Water_IsSoldAtTheMaterialShop_AndDoesNotPayToSellBack()
        {
            ItemDbEntry water = Item("Water");
            Assert.AreEqual("MaterialShop", water.npcShopId);
            Assert.AreEqual(10, water.npcBuyPrice);
            Assert.Less(water.sellPrice * 0.95f * 1.30f, water.npcBuyPrice);
        }

        private static IEnumerable<FoodCraftRecipeJson> Recipes()
        {
            foreach (string file in new[] { "Data/FoodCraftRecipes", "Data/FoodCraftRecipesBuff_v1" })
            {
                foreach (FoodCraftRecipeJson r in JsonUtility.FromJson<FoodCraftRecipeListJson>(Resources.Load<TextAsset>(file).text).recipes)
                {
                    yield return r;
                }
            }
        }

        /// <summary>Plan §6.1 counts what the parts sell for; salt and water only come from the shop, so at what they cost.</summary>
        private static int PartValue(string itemId)
        {
            if (FantasyMerchant.Sea.SeaFish.Of(itemId) is { } fish) return fish.Price;     // only Noland buys these, and he has his own list
            ItemDbEntry e = Item(itemId);
            return e.sellPrice > 0 && itemId != "Water" ? e.sellPrice : e.npcBuyPrice;
        }

        private static ItemDbEntry Item(string id)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id + " is not in ItemDB");
            return e;
        }
    }
}
