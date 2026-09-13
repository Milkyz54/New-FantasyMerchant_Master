using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-3: farm tools 5×2 tier in ItemDB with durability/repair/metadata.</summary>
    public sealed class FarmEquipmentFarmToolItemDbTests
    {
        private static readonly (string id, string docId, int sell, int buy, int maxDur, int repair, string rarity)[] CommonTools =
        {
            (FarmToolItemDbRules.WateringCanCommonId, "TL-WC01", 60, 120, 100, 20, "Common"),
            (FarmToolItemDbRules.ShovelCommonId, "TL-SH01", 50, 100, 100, 20, "Common"),
            (FarmToolItemDbRules.AxeCommonId, "TL-AX01", 55, 110, 100, 20, "Common"),
            (FarmToolItemDbRules.SickleCommonId, "TL-SK01", 45, 90, 100, 20, "Common"),
            (FarmToolItemDbRules.HoeCommonId, "TL-HO01", 47, 95, 100, 20, "Common"),
        };

        private static readonly (string id, string docId, int sell, int maxDur, int repair)[] RareTools =
        {
            (FarmToolItemDbRules.WateringCanRareId, "TL-WC02", 480, 200, 60),
            (FarmToolItemDbRules.ShovelRareId, "TL-SH02", 420, 200, 60),
            (FarmToolItemDbRules.AxeRareId, "TL-AX02", 400, 200, 60),
            (FarmToolItemDbRules.SickleRareId, "TL-SK02", 360, 200, 60),
            (FarmToolItemDbRules.HoeRareId, "TL-HO02", 380, 200, 60),
        };

        [Test]
        public void Fe3_CommonTools_MatchSpecPricesDurabilityAndMetadata()
        {
            ItemDatabase.EnsureLoaded();
            foreach ((string id, string docId, int sell, int buy, int maxDur, int repair, string rarity) row in CommonTools)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(row.id, out ItemDbEntry e), row.id);
                Assert.AreEqual(row.docId, e.docId, row.id);
                Assert.AreEqual(row.sell, e.sellPrice, row.id);
                Assert.AreEqual(row.buy, e.npcBuyPrice, row.id);
                Assert.AreEqual("MaterialShop", e.npcShopId, row.id);
                Assert.AreEqual(row.rarity, e.rarity, row.id);
                Assert.AreEqual(row.maxDur, e.maxDurability, row.id);
                Assert.AreEqual(row.repair, e.repairCost, row.id);
                Assert.IsTrue(FarmToolItemDbRules.HasFarmToolMetadata(e), row.id);
            }
        }

        [Test]
        public void Fe3_RareTools_MatchSpecAndAreCraftOnly()
        {
            ItemDatabase.EnsureLoaded();
            foreach ((string id, string docId, int sell, int maxDur, int repair) row in RareTools)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(row.id, out ItemDbEntry e), row.id);
                Assert.AreEqual(row.docId, e.docId, row.id);
                Assert.AreEqual("Rare", e.rarity, row.id);
                Assert.AreEqual(row.sell, e.sellPrice, row.id);
                Assert.AreEqual(row.maxDur, e.maxDurability, row.id);
                Assert.AreEqual(row.repair, e.repairCost, row.id);
                Assert.AreEqual(0, e.npcBuyPrice, row.id + " npcBuyPrice");
                Assert.IsTrue(FarmToolItemDbRules.HasFarmToolMetadata(e), row.id);
            }
        }

        [Test]
        public void Fe3_AllTools_SubTypeMapsViaItemTypeRules()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType(FarmToolItemDbRules.HoeCommonId, out _));
            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType(FarmToolItemDbRules.HoeRareId, out _));
            Assert.IsTrue(ItemDatabase.TryGetItem(FarmToolItemDbRules.ShovelCommonId, out ItemDbEntry shovel));
            Assert.AreEqual(ItemType.FarmTool, ItemTypeRules.ResolveItemType(shovel));
        }

        [Test]
        public void Fe8_AutoWateringCan_StillExistsMarkedDeprecated()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("AutoWateringCan", out ItemDbEntry e));
            Assert.AreEqual("TL001", e.docId);
            StringAssert.Contains("[Deprecated]", e.nameEn);
        }
    }
}
