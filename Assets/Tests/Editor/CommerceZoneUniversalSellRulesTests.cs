using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Shop catalogues are one-to-one: an item names a single shop and only that shop takes it. That is
    /// right for seeds, but dungeon materials carry no shop id and no buy price at all, so they could
    /// never pass the catalogue check — there was nowhere to sell a haul. Every commerce-lane merchant
    /// now takes materials.
    /// </summary>
    public class CommerceZoneUniversalSellRulesTests
    {
        [Test]
        public void DungeonMaterials_SellAtAnyMerchant()
        {
            Assert.IsTrue(CommerceZoneUniversalSellRules.IsUniversallySellable("mineral", 45));
            Assert.IsTrue(CommerceZoneUniversalSellRules.IsUniversallySellable("material", 30));
            Assert.IsTrue(CommerceZoneUniversalSellRules.IsUniversallySellable("natural", 20));
        }

        [Test]
        public void CategoryCheck_IsCaseInsensitive()
        {
            Assert.IsTrue(CommerceZoneUniversalSellRules.IsUniversallySellableCategory("Mineral"));
            Assert.IsTrue(CommerceZoneUniversalSellRules.IsUniversallySellableCategory("MATERIAL"));
        }

        [Test]
        public void ShopOwnedGoods_KeepTheirOwnCatalogue()
        {
            Assert.IsFalse(
                CommerceZoneUniversalSellRules.IsUniversallySellable("seed", 5),
                "Seeds belong to the seed shop — this rule must not flatten every catalogue.");
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellable("weapon", 450));
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellable("crop_harvest", 40));
        }

        [Test]
        public void WorthlessItems_DoNotOpenAZeroGoldSale()
        {
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellable("material", 0));
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellable("mineral", -5));
        }

        [Test]
        public void MissingCategory_IsRejected()
        {
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellableCategory(null));
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellableCategory(""));
            Assert.IsFalse(CommerceZoneUniversalSellRules.IsUniversallySellableCategory("   "));
        }
    }
}
