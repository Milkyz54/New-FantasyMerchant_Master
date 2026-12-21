using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §5.1, §5.2 and §6.2 base sell prices, and the §6.1 TRADE rule they exist to satisfy.
    ///
    /// The plan set these targets and none of them had reached the data. The slow crops earned
    /// roughly a tenth of what the fast ones did per day, so there was no reason to plant them, and
    /// Tomato Sauce sold for 100 while consuming 250 of tomatoes - a 60% loss on every craft.
    ///
    /// The sauce prices and the crop prices have to move together: raising Chili to 35 without
    /// raising Chili Sauce would put it at 175 of inputs against a 100 sale, turning the one
    /// profitable sauce into a loss.
    /// </summary>
    public sealed class CropAnimalSauceBalanceV9Tests
    {
        private static int SellPrice(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry), itemId);
            return entry.sellPrice;
        }

        [TestCase("Chili", 35)]
        [TestCase("BellPepper", 60)]
        [TestCase("Lettuce", 75)]
        [TestCase("Apple", 100)]
        public void SlowCrops_UseThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §5.1");
        }

        [TestCase("Milk", 80)]
        [TestCase("Pork", 85)]
        public void AnimalProduce_UsesThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §5.2");
        }

        [TestCase("TomatoSauce", 300)]
        [TestCase("ChiliSauce", 210)]
        [TestCase("AppleVinegar", 480)]
        public void Sauces_UseThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §6.2");
        }

        [Test]
        public void EverySauceClearsTheTradeRule()
        {
            // §6.1: a TRADE craft sells for 1.15-1.50 times what its inputs are worth. Below 1.15 the
            // player is better off selling the raw crop; above 1.50 crafting outruns everything else.
            var recipes = new Dictionary<string, (string input, int count)>
            {
                { "TomatoSauce", ("Tomato", 5) },
                { "ChiliSauce", ("Chili", 5) },
                { "AppleVinegar", ("Apple", 4) },
            };

            foreach (KeyValuePair<string, (string input, int count)> pair in recipes)
            {
                int raw = SellPrice(pair.Value.input) * pair.Value.count;
                int sold = SellPrice(pair.Key);
                float ratio = sold / (float)raw;

                Assert.GreaterOrEqual(
                    ratio, 1.15f,
                    $"{pair.Key}: {raw} of {pair.Value.input} into a {sold} sale is not worth the day it takes.");
                Assert.LessOrEqual(
                    ratio, 1.50f,
                    $"{pair.Key}: {ratio:0.00}x would make crafting beat every other use of the crop.");
            }
        }

        private static float DailyMargin(string id)
        {
            Assert.IsTrue(CropCatalog.TryGetByCropId(id, out var crop));
            int seed = ItemDatabase.GetNpcBuyPrice(crop.SeedItemId);
            Assert.Greater(seed, 0);
            return (crop.YieldCount * SellPrice(crop.HarvestItemId) - seed) / (float)crop.GrowDays;
        }

        [Test]
        public void OrdinaryCropDailyMarginsStayInRange()
        {
            foreach (string id in new[] { "Grass", "Cucumber", "Tomato", "RedBean", "Catnip",
                                         "Grape", "Chili", "BellPepper", "Lettuce", "Apple" })
                Assert.That(DailyMargin(id), Is.InRange(30f, 57f), id);
            Assert.Less(DailyMargin("Chili"), DailyMargin("RedBean"));
            Assert.Less(DailyMargin("Apple"), DailyMargin("Lettuce"));
            Assert.IsTrue(CropCatalog.TryGetByCropId("Apple", out var apple));
            Assert.AreEqual(1, apple.YieldCount);
        }
    }
}
