using System.Collections.Generic;
using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// FT-1 data foundation: Common farm tools + gathered raw materials are registered in ItemDB.
    /// Tools must be NPC-buyable at the MaterialShop; gathered materials are sell-only (no shop).
    /// </summary>
    public sealed class FarmToolItemDbTests
    {
        private static readonly string[] CommonTools = { "Shovel", "Axe", "Sickle", "Hoe" };
        private static readonly string[] GatheredMaterials = { "WildGrass", "Clay", "RareWood", "SpecialFiber" };

        [Test]
        public void CommonFarmTools_AreRegisteredAsCommonTools()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in CommonTools)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.IsNotNull(e, id);
                Assert.AreEqual("tool", e.category, id + " category");
                Assert.AreEqual("Common", e.rarity, id + " rarity");
            }
        }

        [Test]
        public void CommonFarmTools_AreBuyableAtMaterialShop()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in CommonTools)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.Greater(e.npcBuyPrice, 0, id + " npcBuyPrice");
                Assert.AreEqual("MaterialShop", e.npcShopId, id + " npcShopId");
            }
        }

        [Test]
        public void MaterialShopInventory_IncludesEveryCommonFarmTool()
        {
            ItemDatabase.EnsureLoaded();
            var list = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, list);

            foreach (string id in CommonTools)
            {
                Assert.IsTrue(list.Exists(e => e != null && e.id == id), id + " missing from MaterialShop inventory");
            }
        }

        [Test]
        public void GatheredMaterials_AreRegisteredAndNotSoldInShops()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in GatheredMaterials)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.IsNotNull(e, id);
                Assert.AreEqual("natural", e.category, id + " category");
                Assert.Greater(e.sellPrice, 0, id + " sellPrice");
                // Gathered from the world, not purchasable.
                Assert.AreEqual(0, e.npcBuyPrice, id + " should not be buyable");
            }
        }

        [Test]
        public void GatheredMaterials_DoNotCollideWithExistingGrassCrop()
        {
            ItemDatabase.EnsureLoaded();
            // Existing crop "Grass" (AG001 = Morning Dew Grass) must remain its own entry.
            Assert.IsTrue(ItemDatabase.TryGetItem("Grass", out ItemDbEntry crop));
            Assert.AreEqual("crop_harvest", crop.category);

            Assert.IsTrue(ItemDatabase.TryGetItem("WildGrass", out ItemDbEntry material));
            Assert.AreEqual("natural", material.category);
            Assert.AreNotEqual(crop.docId, material.docId);
        }
    }
}
