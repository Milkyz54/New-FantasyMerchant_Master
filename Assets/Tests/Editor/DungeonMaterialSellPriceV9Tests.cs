using FantasyMerchant.Economy;
using NUnit.Framework;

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
        public void C08_DungeonMaterial_SellPrice(string itemId, int expected)
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out ItemDbEntry e), itemId);
            Assert.AreEqual(expected, e.sellPrice, itemId + " sellPrice");
        }
    }
}
