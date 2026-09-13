using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-9: NPC shop tags for farm tools, fishing rod, and Robin tier-1 decoration.</summary>
    public sealed class FarmEquipmentFe9NpcShopTests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void Fe9_MaterialShop_HasFiveCommonFarmTools()
        {
            var shop = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, shop);
            AssertContains(shop, FarmToolItemDbRules.WateringCanCommonId, 120);
            AssertContains(shop, FarmToolItemDbRules.ShovelCommonId, 100);
            AssertContains(shop, FarmToolItemDbRules.AxeCommonId, 110);
            AssertContains(shop, FarmToolItemDbRules.SickleCommonId, 90);
            AssertContains(shop, FarmToolItemDbRules.HoeCommonId, 95);
        }

        [Test]
        public void Fe9_NolandShop_IncludesFishingRod()
        {
            var shop = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.NolandFishingShop, shop);
            Assert.AreEqual(6, shop.Count);
            AssertContains(shop, FarmFishingRodItemDbRules.CommonRodId, 80);
        }

        [Test]
        public void Fe9_RobinShop_HasSevenTierOneDecorations()
        {
            var shop = new List<ItemDbEntry>();
            FarmEquipmentRobinDecorationShopRules.CollectShopInventory(shop);
            Assert.AreEqual(7, shop.Count);
            foreach (string docId in FarmDecorationItemDbRules.TierOneDocIds)
            {
                Assert.IsTrue(TryFindByDocId(shop, docId, out ItemDbEntry entry), docId);
                Assert.AreEqual(FarmDecorationItemDbRules.RobinFarmDecorationShopTag, entry.npcShopId);
            }
        }

        [Test]
        public void Fe9_FarmPlot_NotBuyableFromBuildingShop()
        {
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("FP001", out BuildingEntryJson fp));
            Assert.AreEqual(0, fp.npcBuyPrice);
        }

        [Test]
        public void Fe9_DeprecatedAutoWater_NotInMaterialShop()
        {
            var shop = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, shop);
            for (int i = 0; i < shop.Count; i++)
            {
                Assert.AreNotEqual(FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId, shop[i].id);
            }
        }

        private static void AssertContains(List<ItemDbEntry> shop, string itemId, int buyPrice)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry), itemId);
            Assert.AreEqual(buyPrice, entry.npcBuyPrice, itemId);
            bool found = false;
            for (int i = 0; i < shop.Count; i++)
            {
                if (string.Equals(shop[i].id, itemId, System.StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }

            Assert.IsTrue(found, itemId + " in shop list");
        }

        private static bool TryFindByDocId(List<ItemDbEntry> shop, string docId, out ItemDbEntry entry)
        {
            for (int i = 0; i < shop.Count; i++)
            {
                ItemDbEntry row = shop[i];
                if (row != null && string.Equals(row.docId, docId, System.StringComparison.OrdinalIgnoreCase))
                {
                    entry = row;
                    return true;
                }
            }

            entry = null;
            return false;
        }
    }
}
