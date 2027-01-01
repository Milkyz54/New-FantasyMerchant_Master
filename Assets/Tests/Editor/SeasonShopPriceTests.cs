using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What shops and the market pay follows the season (plan §4.1, step 3), by a tenth at most (plan §24.6), and is the same wherever the hero sells.</summary>
    public sealed class SeasonShopPriceTests
    {
        /// <summary>A day in the middle of each season, so that the gentler prices of the first week play no part.</summary>
        private static readonly (SeasonType season, int day)[] Year = { (SeasonType.Summer, 20), (SeasonType.Rainy, 60), (SeasonType.Winter, 100) };

        private static readonly Dictionary<SeasonType, Dictionary<string, float>> Moved = new()
        {
            [SeasonType.Summer] = new() { ["Tomato"] = .9f, ["Chili"] = .9f, ["BellPepper"] = .9f, ["Grape"] = .9f },
            [SeasonType.Rainy] = new() { ["Cucumber"] = .9f, ["RedBean"] = .9f, ["Lettuce"] = .92f },
            [SeasonType.Winter] = new() { ["Lettuce"] = 1.1f, ["Apple"] = 1.1f, ["FishMeat"] = 1.1f, ["Pork"] = 1.1f, ["ChickenMeat"] = 1.1f, ["Milk"] = 1.1f }
        };

        private GameObject host;
        private GamePhase phase;

        private static void Live(DailyCycleSystem days) => typeof(DailyCycleSystem).GetProperty("Instance").GetSetMethod(true).Invoke(null, new object[] { days });

        [SetUp]
        public void Begin()
        {
            phase = GamePhaseManager.Current;
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            MarketDemandState.ResetForTests();
            host = new GameObject("a year of prices");
            var days = host.AddComponent<DailyCycleSystem>();
            typeof(DailyCycleSystem).GetField("seasonSystem", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(days, host.AddComponent<SeasonSystem>());
            Live(days);
        }

        [TearDown]
        public void End()
        {
            Live(null);
            Object.DestroyImmediate(host);
            MarketDemandState.ResetForTests();
            GamePhaseManager.SetPhase(phase);
        }

        private static void GoTo((SeasonType season, int day) time)
        {
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(time.day - 1);
            Assert.AreEqual(time.season, SeasonalPriceRules.ResolveCurrentSeason());
        }

        private static List<string> Goods => ItemDatabase.GetAllItemEntriesSnapshot().Select(one => one.id).Where(id => NpcShopHeroBagSellBridge.GetDisplaySellUnitPrice(id) > 0).ToList();

        private static float Expected(SeasonType season, string id) => Moved[season].TryGetValue(id, out float factor) ? factor : 1f;

        /// <summary>The price without the season, after the rules that stay as they are: demand, the shop's twentieth, and the cap on what the shops sell themselves.</summary>
        private static long Plain(string id, double factor) => MarketPriceRules.QuoteTotal(NpcShopHeroBagSellBridge.GetDisplaySellUnitPrice(id), 1, MarketDemandState.GetQ(id), factor, 1.0, 1.0,
            MarketChannelRules.Multiplier(MarketSellChannel.NpcShop), MarketPriceRules.ResolveShopBuyBackCap(id));

        [Test]
        public void NothingMovesByMoreThanATenth_AndOnlyWhatTheTableNames()
        {
            Assert.Greater(Goods.Count, 100);
            foreach (var time in Year)
            {
                GoTo(time);
                foreach (string id in Moved[time.season].Keys) CollectionAssert.Contains(Goods, id);
                foreach (string id in Goods) Assert.AreEqual(Expected(time.season, id), SeasonalPriceRules.Paid(id), 1e-4f, id + " in " + time.season);
            }
        }

        [Test]
        public void TheMarketAndTheShopBehindADoor_PayTheSameAndByTheSeason()
        {
            foreach (var time in Year)
            {
                GoTo(time);
                var market = host.AddComponent<MarketSystem>();
                Dictionary<string, int> outside = Goods.ToDictionary(id => id, NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice);
                Object.DestroyImmediate(market);                                    // the market lives in the first scene only
                foreach (string id in outside.Keys)
                {
                    Assert.AreEqual(outside[id], NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id), id + " in " + time.season + " behind a door");
                    Assert.AreEqual(Plain(id, System.Math.Round(Expected(time.season, id), 2)), outside[id], id + " in " + time.season);
                }
            }
        }

        [Test]
        public void PhaseThree_CapsTheSeasonBeforeCsv_AndKeepsTheRawTrend()
        {
            GoTo(Year[2]);
            GamePhaseManager.SetPhase(GamePhase.Phase3);
            var pricing = host.AddComponent<PriceVolatilitySystem>();
            pricing.Initialize();
            Assert.AreEqual(1.30f, pricing.GetMultiplier("FishMeat"), .0001f);
            var market = host.AddComponent<MarketSystem>();
            Assert.AreEqual(Plain("FishMeat", 1.10), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("FishMeat"));
            Assert.AreEqual(Plain("Lettuce", 1.10 * 1.10), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("Lettuce"));
            Object.DestroyImmediate(market);
            Assert.AreEqual(Plain("Lettuce", 1.10 * 1.10), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("Lettuce"));
        }

        [Test]
        public void FirstWeek_CapsCsvAndSeason_AtBothCounters()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase3);
            var pricing = host.AddComponent<PriceVolatilitySystem>();
            pricing.Initialize();
            foreach (int day in new[] { 7, 8 })
            {
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day - 1);
                double factor = day == 7 ? 1.10 : 1.45 * 1.05;
                var market = host.AddComponent<MarketSystem>();
                long expected = MarketPriceRules.QuoteTotal(100, 1, MarketDemandState.GetQ("Crystal"), factor, 1, 1,
                    MarketChannelRules.Multiplier(MarketSellChannel.Market), MarketPriceRules.ResolveShopBuyBackCap("Crystal"));
                Assert.AreEqual(expected, market.QuoteSellTotal("Crystal", 1, 100));
                Assert.AreEqual(Plain("Crystal", factor), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("Crystal"));
                Object.DestroyImmediate(market);
                Assert.AreEqual(Plain("Crystal", factor), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("Crystal"));
            }
        }

        [Test]
        public void Summer_PhaseThree_ReplacesTheTrendForTwoCropsOnly()
        {
            GoTo(Year[0]);
            GamePhaseManager.SetPhase(GamePhase.Phase3);
            host.AddComponent<PriceVolatilitySystem>().Initialize();
            var market = host.AddComponent<MarketSystem>();
            foreach (var pair in new[] { ("Apple", 1.20 * 1.07), ("Cucumber", 1.05 * 1.06), ("Tomato", 1.05 * .90), ("WoodLog", .95 * 1.05) })
            {
                long expected = MarketPriceRules.QuoteTotal(100, 1, MarketDemandState.GetQ(pair.Item1), pair.Item2, 1, 1,
                    MarketChannelRules.Multiplier(MarketSellChannel.Market), MarketPriceRules.ResolveShopBuyBackCap(pair.Item1));
                Assert.AreEqual(expected, market.QuoteSellTotal(pair.Item1, 1, 100), pair.Item1);
            }
        }

        [Test]
        public void ThePlayerNoticesIt()
        {
            int Price(string id, int season)
            {
                GoTo(Year[season]);
                return NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id);
            }

            Assert.Less(Price("Tomato", 0), Price("Tomato", 1), "tomatoes are not cheap in summer");
            Assert.Less(Price("Cucumber", 1), Price("Cucumber", 0), "cucumbers are not cheap in the rain");
            foreach (string id in new[] { "Milk", "Pork", "ChickenMeat", "FishMeat", "Apple" }) Assert.Greater(Price(id, 2), Price(id, 0), id + " is not dear in winter");
        }

        /// <summary>Plan §4.3: what a shop sells never comes back to it with a gain, in no season.</summary>
        [Test]
        public void NothingIsBoughtInAShopAndSoldWithAGain()
        {
            foreach (var time in Year)
            {
                GoTo(time);
                foreach (ItemDbEntry one in ItemDatabase.GetAllItemEntriesSnapshot().Where(one => one.npcBuyPrice > 0))
                    Assert.LessOrEqual(NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(one.id), Mathf.FloorToInt(one.npcBuyPrice * .95f + .0001f), one.id + " in " + time.season);
            }
        }
    }
}
