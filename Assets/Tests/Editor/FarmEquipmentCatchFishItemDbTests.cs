using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-2: farm catch fish FI-CM01/RA01/LE01 in ItemDB.</summary>
    public sealed class FarmEquipmentCatchFishItemDbTests
    {
        [Test]
        public void Fe2_CatchFish_MatchSpecDocIdsPricesAndRarity()
        {
            ItemDatabase.EnsureLoaded();
            AssertCatchFish("CatchFishCommon", "FI-CM01", 15, "Common", 20);
            AssertCatchFish("CatchFishRare", "FI-RA01", 80, "Rare", 0);
            AssertCatchFish("CatchFishLegendary", "FI-LE01", 300, "Legendary", 0);
        }

        [Test]
        public void Fe2_CommonFish_IsEdibleDualTypeFishAndConsumable()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(FarmCatchFishItemRules.CommonFishId, out ItemDbEntry entry));
            Assert.IsTrue(FarmCatchFishItemRules.IsEdibleCatchFish(entry));
            Assert.IsTrue(HeroFoodRecoveryRules.HasRecoveryBonus(entry));
            Assert.AreEqual(20, entry.hpBonus);
        }

        [Test]
        public void Fe2_LegendaryFish_IsSellOnly()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(FarmCatchFishItemRules.LegendaryFishId, out ItemDbEntry entry));
            Assert.IsTrue(FarmCatchFishItemRules.IsSellOnlyCatchFish(entry));
            Assert.IsFalse(HeroFoodRecoveryRules.HasRecoveryBonus(entry));
        }

        [Test]
        public void Fe2_CatchFish_AreNotNpcBuyable()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in new[]
                     {
                         FarmCatchFishItemRules.CommonFishId,
                         FarmCatchFishItemRules.RareFishId,
                         FarmCatchFishItemRules.LegendaryFishId
                     })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
                Assert.AreEqual(0, e.npcBuyPrice, id + " should not be buyable");
            }
        }

        [Test]
        public void Fe2_LakeFishEntries_StillPresentUnchanged()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("fish_red", out ItemDbEntry red));
            Assert.AreEqual("LZ-F01", red.docId);
            Assert.AreEqual(9, red.sellPrice);
            Assert.IsTrue(ItemDatabase.TryGetItem("fish_dragon", out ItemDbEntry lakeDragon));
            Assert.AreEqual("LZ-F05", lakeDragon.docId);
            Assert.AreEqual(270, lakeDragon.sellPrice);
        }

        private static void AssertCatchFish(
            string id,
            string docId,
            int sellPrice,
            string rarity,
            int hpBonus)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
            Assert.AreEqual(docId, e.docId, id + " docId");
            Assert.AreEqual("fish", e.category, id + " category");
            Assert.AreEqual(sellPrice, e.sellPrice, id + " sellPrice");
            Assert.AreEqual(rarity, e.rarity, id + " rarity");
            Assert.AreEqual(hpBonus, e.hpBonus, id + " hpBonus");
        }
    }
}
