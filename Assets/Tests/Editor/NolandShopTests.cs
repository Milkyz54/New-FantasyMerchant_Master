using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using NUnit.Framework;
using System.Collections.Generic;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NolandShopTests
    {
        [Test]
        public void NolandShopData_HasFiveStockLines()
        {
            Assert.AreEqual(5, NolandShopData.Stock.Length);
        }

        [Test]
        public void NolandStock_PricesMatchItemDatabase()
        {
            ItemDatabase.EnsureLoaded();
            foreach (NolandShopLine line in NolandShopData.Stock)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(line.ItemId, out ItemDbEntry entry), line.ItemId);
                Assert.IsNotNull(entry);
                Assert.AreEqual(
                    line.PriceGold,
                    ItemDatabase.GetNpcBuyPrice(line.ItemId),
                    "npcBuyPrice for " + line.ItemId);
            }
        }

        [Test]
        public void NolandShop_CollectsFiveItemsViaNpcShopTag()
        {
            ItemDatabase.EnsureLoaded();
            var list = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.NolandFishingShop, list);
            Assert.AreEqual(5, list.Count);
        }
    }
}
