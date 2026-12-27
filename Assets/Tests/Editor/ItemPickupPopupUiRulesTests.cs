using System.Collections.Generic;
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
        public void SeveralNotices_CoverNoneOfTheOthers_AsLongAsTheyAreThere()
        {
            float small = ItemPickupPopupLayoutRules.NormalPopupSize.y, special = ItemPickupPopupLayoutRules.SpecialPopupSize.y, buttons = ItemPickupPopupLayoutRules.ButtonPopupSize.y;
            // when it comes, how high it is, how long it stays: small and large ones, quick and slow ones, some while others are leaving
            var coming = new Queue<(float when, float height, float stays)>(new[]
            {
                (0f, small, 1.5f), (.1f, small, 1.2f), (.3f, buttons, 4f), (.4f, small, 1.2f), (1.4f, small, 1.2f), (1.7f, buttons, 4f), (2f, special, 3f), (2.9f, small, 1.2f),
                (4.2f, small, 1.2f), (4.4f, special, 3f), (5.6f, buttons, 4f), (5.7f, small, 1.5f),
            });
            var there = new List<(float at, float since, float height, float stays)>();
            float Low((float at, float since, float height, float stays) one, float now) => one.at + ItemPickupPopupLayoutRules.Rise * (now - one.since) / one.stays;

            for (float now = 0f; now < 11f; now += .02f)
            {
                there.RemoveAll(one => now >= one.since + one.stays);
                while (coming.Count > 0 && coming.Peek().when <= now)
                {
                    (float _, float height, float stays) = coming.Dequeue();
                    there.Add((ItemPickupPopupUiRules.FreePlace(height, stays, there.ConvertAll(one => (Low(one, now), one.height, one.stays, one.since + one.stays - now))), now, height, stays));
                }

                for (int i = 0; i < there.Count; i++)
                    for (int k = 0; k < i; k++)
                        Assert.IsTrue(Low(there[i], now) >= Low(there[k], now) + there[k].height || Low(there[k], now) >= Low(there[i], now) + there[i].height,
                            $"after {now:0.00} s the notice that came at {there[i].since:0.0} s lies on the one that came at {there[k].since:0.0} s");
            }

            Assert.AreEqual(0f, ItemPickupPopupUiRules.FreePlace(small, 1.5f, new (float, float, float, float)[0]), "the first one stands right over the hero");
        }

        [Test]
        public void ANoticeWithButtons_HasARowForEachOfItsParts()
        {
            Vector2 head = ItemPickupPopupLayoutRules.HeadRow, words = ItemPickupPopupLayoutRules.WordsRow, buttons = ItemPickupPopupLayoutRules.ButtonRow;
            float high = ItemPickupPopupLayoutRules.ButtonPopupSize.y;
            Assert.IsTrue(buttons.x > 0f && buttons.y <= words.x && words.y <= head.x && head.y <= 1f, "one row reaches into the next");
            Assert.GreaterOrEqual((buttons.y - buttons.x) * high, 30f, "the words of the buttons have no room");
            Assert.GreaterOrEqual((words.y - words.x) * high, 48f, "two lines have no room");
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
