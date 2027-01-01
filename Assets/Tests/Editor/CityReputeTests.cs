using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What the towns beyond the city make of its happiness and its air.</summary>
    public class CityReputeTests
    {
        [Test]
        public void TheBands_OfTheDataFile_DecideTheFactor()
        {
            foreach (var (happiness, times) in new[] { (0, .9f), (9, .9f), (10, .9f), (49, .9f), (50, 1f), (79, 1f), (80, 1.1f), (100, 1.1f) })
                Assert.AreEqual(times, CityRepute.Mood(happiness).Times, .0001f, $"happiness {happiness}");
            foreach (var (carbon, times) in new[] { (-40, 1f), (0, 1f), (50, 1f), (51, .95f), (100, .95f), (101, .9f), (900, .9f) })
                Assert.AreEqual(times, CityRepute.Air(carbon).Times, .0001f, $"carbon {carbon}");
            Assert.IsTrue(BuildingDataCatalog.Rules.carbonBands.All(b => b.traderPriceMultiplier > 0f), "a band without its number counts as 1 in silence");
        }

        [Test]
        public void ACityWithoutHouses_KeepsThePricesAsTheyWere()
        {
            Assert.IsFalse(CityScoreManager.Instance, "another test left its city behind");
            Assert.AreEqual(1f, CityRepute.Factor);
            Assert.AreEqual(75, CityRepute.Pays(75));
            Assert.AreEqual(string.Empty, CityRepute.News("\n"));
            Assert.AreEqual(8, CityRepute.Out(8));
        }

        [Test]
        public void TheCounters_SayWhatChangesThePrices()
        {
            Assert.AreEqual("Amberlake / Happy +10%", CityRepute.News(90, 0, " / "));
            Assert.AreEqual("Amberlake / Unhappy -10% / Polluted -5%", CityRepute.News(30, 70, " / "));
            Assert.AreEqual("Amberlake / Riot -10% / Crisis -10%", CityRepute.News(0, 101, " / "));
            Assert.AreEqual("Amberlake / Crisis -10%", CityRepute.News(60, 101, " / "));
        }

        [Test]
        public void Gold_IsNeverNothing_AndFollowsTheFactor()
        {
            Assert.AreEqual(1, CityRepute.Pays(1, .81f));
            Assert.AreEqual(0, CityRepute.Pays(0, 1.1f));
            Assert.AreEqual(165, CityRepute.Pays(150, 1.1f));
            Assert.AreEqual(1215, CityRepute.Pays(1500, .81f));
        }

        [Test]
        public void FewerPeople_AndDullerWater_TheWorseItIs()
        {
            Assert.AreEqual((10, 7, 7, 5), (CityRepute.Out(10, 1f, 100), CityRepute.Out(10, .9f, 0), CityRepute.Out(10, 1f, 101), CityRepute.Out(10, .9f, 101)));
            Assert.AreEqual(10, CityRepute.Out(10, 1.1f, 0));
            Assert.Greater(CityRepute.Out(1, .9f, 101), 0, "an empty town");
            foreach (var (carbon, clear) in new[] { (50, 1f), (100, .7f), (101, .45f) }) Assert.AreEqual(clear, CityRepute.Clear(carbon));
            Assert.AreEqual(Color.white, SeaRules.Murk(50));
        }

        [Test]
        public void NothingFromTheNightMarket_IsSoldToOldBao_WithAGain()
        {
            var requests = (string[][])typeof(FarlightVisit).GetField("Requests", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            int both = 0;
            foreach (var goods in LanternFair.Stock)
            {
                Assert.AreEqual(FinalRewards.Price(goods.price), LanternFair.Asks(goods.item), goods.item);
                if (!requests.Any(row => row.Contains(goods.item))) continue;
                both++;
                // The cheapest it can ever be: five in a hundred less for a friend, ten less for the Merchant with the rings.
                int friend = goods.fixedPrice ? goods.price : (goods.price * 95 + 50) / 100;
                int cheapest = goods.fixedPrice ? friend : HeroStatsAndRingsRules.ShopPrice(friend, "HR000", 99);
                int dearest = Mathf.RoundToInt(ItemDatabase.GetSuggestedSellPrice(goods.item) * 3 / 2 * 1.15f * 1.15f * 1.1f);
                Assert.Less(Mathf.Min(dearest, LanternFair.Asks(goods.item) * 95 / 100), cheapest, goods.item);
            }
            Assert.Greater(both, 0);
            Assert.AreEqual(0, LanternFair.Asks("Tomato"));
        }

        [Test]
        public void TheMerchant_PaysLess_AndOnlyTheMerchant()
        {
            Assert.AreEqual((57, 60), (HeroStatsAndRingsRules.ShopPrice(60, "HR000"), HeroStatsAndRingsRules.ShopPrice(60, "HR001")));
            Assert.IsFalse(HeroSwapContextRules.IsRiding());
        }
    }
}
