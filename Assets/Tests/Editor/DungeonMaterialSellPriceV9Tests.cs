using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 C08 (§7.3): dungeon material sell prices in ItemDB.json.</summary>
    public sealed class DungeonMaterialSellPriceV9Tests
    {
        [TestCase("WoodLog", 6)]
        [TestCase("MT009", 10)] // Bone (ItemDB id is MT009)
        [TestCase("Coal", 15)]
        [TestCase("IronOre", 20)]
        [TestCase("SilverOre", 45)]
        [TestCase("BrassGear", 60)]
        [TestCase("Crystal", 120)]
        [TestCase("AnimalFur", 12)]
        public void C08_DungeonMaterial_SellPrice(string itemId, int expected)
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out ItemDbEntry e), itemId);
            Assert.AreEqual(expected, e.sellPrice, itemId + " sellPrice");
        }

        [Test]
        public void B2_Bone_IsSingleItem_MT009()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("MT009", out ItemDbEntry bone));
            Assert.AreEqual("Bone", bone.nameEn);
            Assert.IsFalse(ItemDatabase.TryGetItem("Bone", out _), "no duplicate Bone item");
        }

        [Test]
        public void B2_EveryDungeonDropItemId_ExistsInItemDb()
        {
            ItemDatabase.EnsureLoaded();
            TextAsset csv = Resources.Load<TextAsset>("Data/DungeonItemDropTable");
            Assert.IsNotNull(csv);
            string[] lines = csv.text.Split('\n');
            int checkedRows = 0;
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string itemId = line.Split(',')[1].Trim();
                Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out _), "drop item missing from ItemDB: " + itemId);
                checkedRows++;
            }

            Assert.Greater(checkedRows, 0);
        }
    }
}
