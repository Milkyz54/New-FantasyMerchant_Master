using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-1: farm gather materials registered in ItemDB with spec docIds and sell prices.</summary>
    public sealed class FarmEquipmentMaterialItemDbTests
    {
        private static readonly string[] CoreMineralIds =
        {
            "IronOre", "IronBar", "SilverOre", "SteelBar", "Coal", "Crystal", "BrassGear", "WoodLog"
        };

        [Test]
        public void Fe1_GatherMaterials_MatchSpecDocIdsAndSellPrices()
        {
            ItemDatabase.EnsureLoaded();
            AssertMaterial("GatherStone", "MT-ST01", 8, null);
            AssertMaterial("WildGrass", "MT-GR01", 3, null);
            AssertMaterial("Clay", "MT-CL01", 10, null);
            AssertMaterial("RareWood", "MT-WD02", 120, "Rare");
            AssertMaterial("SpecialFiber", "MT-FB01", 80, "Rare");
        }

        [Test]
        public void Fe1_GatherMaterials_AreNotNpcBuyable()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in new[] { "GatherStone", "WildGrass", "Clay", "RareWood", "SpecialFiber" })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.AreEqual(0, e.npcBuyPrice, id + " should not be buyable");
            }
        }

        [Test]
        public void Fe1_Mt001ThroughMt008_EntriesStillPresent()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in CoreMineralIds)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.IsNotNull(e);
            }

            Assert.AreEqual("MT001", ItemDatabase.TryGetItem("IronOre", out ItemDbEntry iron) ? iron.docId : null);
            Assert.AreEqual("MT008", ItemDatabase.TryGetItem("WoodLog", out ItemDbEntry wood) ? wood.docId : null);
        }

        private static void AssertMaterial(string id, string docId, int sellPrice, string rarity)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
            Assert.AreEqual(docId, e.docId, id + " docId");
            Assert.AreEqual("natural", e.category, id + " category");
            Assert.AreEqual(sellPrice, e.sellPrice, id + " sellPrice");
            if (rarity != null)
            {
                Assert.AreEqual(rarity, e.rarity, id + " rarity");
            }
        }
    }
}
