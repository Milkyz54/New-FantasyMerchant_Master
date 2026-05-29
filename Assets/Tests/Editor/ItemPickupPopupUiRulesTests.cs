using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ItemPickupPopupUiRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void GetTitleColor_CommonRareLegendary_AreDistinct()
        {
            Color common = ItemPickupPopupUiRules.GetTitleColor("Common");
            Color rare = ItemPickupPopupUiRules.GetTitleColor("Rare");
            Color legendary = ItemPickupPopupUiRules.GetTitleColor("Legendary");

            Assert.AreNotEqual(common, rare);
            Assert.AreNotEqual(rare, legendary);
            Assert.Greater(legendary.r, common.r);
        }

        [Test]
        public void ResolvePresentationKind_BossHeart_IsNotNormal()
        {
            var kind = ItemPickupPopupUiRules.ResolvePresentationKind(
                ZincraeBossHeartUseBridge.BossHeartItemId,
                false);

            Assert.AreEqual(ItemPickupPopupUiRules.ItemPickupPresentationKind.BossHeart, kind);
            Assert.IsTrue(ItemPickupPopupUiRules.IsBossHeartItem(ZincraeBossHeartUseBridge.BossHeartItemId));
        }

        [Test]
        public void ResolvePresentationKind_BagFull_IsNotNormalPickup()
        {
            var kind = ItemPickupPopupUiRules.ResolvePresentationKind("IronOre", true);

            Assert.AreEqual(ItemPickupPopupUiRules.ItemPickupPresentationKind.BagFull, kind);
            Assert.AreNotEqual(ItemPickupPopupUiRules.ItemPickupPresentationKind.Normal, kind);
        }

        [Test]
        public void GetStackYOffset_MultipleEntries_DoNotOverlap()
        {
            float a = ItemPickupPopupUiRules.GetStackYOffset(0);
            float b = ItemPickupPopupUiRules.GetStackYOffset(1);
            float c = ItemPickupPopupUiRules.GetStackYOffset(2);

            Assert.IsFalse(ItemPickupPopupUiRules.StacksOverlap(a, b));
            Assert.IsFalse(ItemPickupPopupUiRules.StacksOverlap(b, c));
            Assert.Greater(b, a);
            Assert.Greater(c, b);
        }

        [Test]
        public void ShouldBlockHeroBagPickup_WhenNoEmptySlots_ReturnsTrue()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsFalse(HeroInventoryBagSpaceRules.CanFit(heroId, "NonStackableTestItem_X", 1));
            Assert.IsTrue(ItemPickupPopupUiRules.ShouldBlockHeroBagPickup(heroId, "NonStackableTestItem_X", 1));
        }

        [Test]
        public void NormalizeRarity_UsesItemDbWhenPresent()
        {
            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem("IronOre", out ItemDbEntry entry) || entry == null)
            {
                Assert.Ignore("IronOre not in ItemDB for this test run.");
            }

            string rarity = ItemPickupPopupUiRules.NormalizeRarity("IronOre");
            Assert.IsFalse(string.IsNullOrWhiteSpace(rarity));
        }
    }
}
