using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-4: fishing rods TL-FR01/TL-FR02 in ItemDB.</summary>
    public sealed class FarmEquipmentFishingRodItemDbTests
    {
        [Test]
        public void Fe4_CommonRod_MatchesSpec()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(FarmFishingRodItemDbRules.CommonRodId, out ItemDbEntry e));
            Assert.AreEqual("TL-FR01", e.docId);
            Assert.AreEqual("Common", e.rarity);
            Assert.AreEqual(40, e.sellPrice);
            Assert.AreEqual(80, e.npcBuyPrice);
            Assert.AreEqual(100, e.maxDurability);
            Assert.AreEqual(20, e.repairCost);
            Assert.IsTrue(FarmFishingRodItemDbRules.HasFarmToolMetadata(e));
        }

        [Test]
        public void Fe4_RareRod_MatchesSpecAndIsCraftOnly()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(FarmFishingRodItemDbRules.RareRodId, out ItemDbEntry e));
            Assert.AreEqual("TL-FR02", e.docId);
            Assert.AreEqual("Rare", e.rarity);
            Assert.AreEqual(350, e.sellPrice);
            Assert.AreEqual(0, e.npcBuyPrice);
            Assert.AreEqual(200, e.maxDurability);
            Assert.AreEqual(60, e.repairCost);
            Assert.IsTrue(FarmFishingRodItemDbRules.HasFarmToolMetadata(e));
        }

        [Test]
        public void Fe4_Rods_SubTypeMapsViaItemTypeRules()
        {
            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType(FarmFishingRodItemDbRules.CommonRodId, out FarmToolSubType sub));
            Assert.AreEqual(FarmToolSubType.FishingRod, sub);
            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType(FarmFishingRodItemDbRules.RareRodId, out sub));
            Assert.AreEqual(FarmToolSubType.FishingRod, sub);
        }

        [Test]
        public void Fe4_NolandShopInventory_IncludesFishingRod()
        {
            ItemDatabase.EnsureLoaded();
            var list = new System.Collections.Generic.List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.NolandFishingShop, list);
            Assert.AreEqual(6, list.Count);
            Assert.IsTrue(list.Exists(e => e.id == FarmFishingRodItemDbRules.CommonRodId));
        }
    }
}
