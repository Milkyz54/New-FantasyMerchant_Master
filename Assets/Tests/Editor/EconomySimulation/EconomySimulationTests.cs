using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor.Simulation
{
    /// <summary>
    /// Plan §16.3: eight players, 7 / 30 / 90 days. The long run is [Explicit], it writes the tables that
    /// Doc/Dev/Economy_Simulation_16_3.md is made from; the two short tests keep the simulator itself honest.
    /// </summary>
    public sealed class EconomySimulationTests
    {
        private const int Days = 90, Seeds = 3;
        private bool logs;

        [SetUp]
        public void SetUp()
        {
            logs = Debug.unityLogger.logEnabled;
            Debug.unityLogger.logEnabled = false;                              // the settlement writes a line per building per day
        }

        [TearDown]
        public void TearDown()
        {
            Debug.unityLogger.logEnabled = logs;
        }

        [TestCase(9f, 1f, false, 0f)]
        [TestCase(10f, 1f, true, 10f)]
        [TestCase(25f, 0f, false, 20f)]
        public void FishingOnlyPaysForACompletedCatch(float time, float chance, bool expected, float used)
        {
            Assert.AreEqual(expected, EconomySimulator.TryLandFish(new System.Random(1), time, 10f, chance, out float elapsed));
            Assert.AreEqual(used, elapsed);
        }

        [Test]
        public void TheSameSeed_PlaysTheSameGame()
        {
            string first = Play(1);
            Assert.AreEqual(first, Play(1));
            Assert.AreNotEqual(first, Play(2));
            string DebtRun()
            {
                using (var sim = new EconomySimulator(Persona.All.Single(p => p.Name == "Poor Management"), Pace.Normal, 1))
                {
                    sim.Run(90);
                    return string.Join(",", sim.Rows.Select(r => $"{r.Gold}/{r.Debt}"));
                }
            }
            Assert.AreEqual(DebtRun(), DebtRun(), "Overdue loan damage must replay with the same seed.");
        }

        [Test]
        public void EveryCoin_IsAccountedFor()
        {
            foreach (Persona who in Persona.All)
            {
                using (var sim = new EconomySimulator(who, Pace.Normal, 1))
                {
                    sim.Run(12);
                    long gold = 5000 + sim.Rows.Sum(r => (long)r.Earned - r.Spent) + sim.Loans * 10000L;
                    Assert.AreEqual(gold, sim.Ledger.Gold, who.Name + ": earned minus spent is not what is in the purse.");
                    Assert.AreEqual("", sim.Problem, who.Name);
                }
            }
        }

        /// <summary>The game as it is, and the same game played by people with other habits.</summary>
        private static IEnumerable<Tuning> Variants()
        {
            yield return new Tuning();
            yield return new Tuning { Name = "Intensive control", Intensive = true };
            yield return new Tuning { Name = "No craft to sell", NoCraftToSell = true };
            yield return new Tuning { Name = "20 buildings at most", MostBuildings = 20 };
        }

        private static string Play(int seed)
        {
            using (var sim = new EconomySimulator(Persona.All.First(p => p.Name == "Balanced"), Pace.Normal, seed))
            {
                return string.Join(",", sim.Run(10).Rows.Select(r => r.Gold));
            }
        }

        [Test]
        [Explicit("Several minutes of simulation; run it by name.")]
        public void Simulate_7_30_90_Days()
        {
            string folder = Folder();
            var daily = new StringBuilder("variant,persona,pace,seed,day,gold,earned,active,passive,spent,invested,merchant_lv,hero_lv,buildings,tiles,overdue,debt,seconds_left\n");
            var items = new StringBuilder("variant,persona,pace,item,gold,pieces\n");
            var runs = new StringBuilder("variant,persona,pace,seed,loans,deaths,deepest_floor,problem\n");
            foreach (Tuning tuning in Variants())
            {
                foreach (Persona who in Persona.All)
                {
                    foreach (Pace pace in Pace.All)
                    {
                        var earned = new Dictionary<string, long>();
                        var sold = new Dictionary<string, int>();
                        for (int seed = 1; seed <= Seeds; seed++)
                        {
                            using (var sim = new EconomySimulator(who, pace, seed, tuning))
                            {
                                sim.Run(Days);
                                string key = $"{tuning.Name},{who.Name},{pace.Name}";
                                foreach (DayRow r in sim.Rows)
                                {
                                    daily.Append(string.Join(",", key, seed, r.Day, r.Gold, r.Earned, r.Active, r.Passive, r.Spent, r.Invested,
                                        r.MerchantLevel, r.HeroLevel, r.Buildings, r.Tiles, r.Overdue, r.Debt,
                                        r.SecondsLeft.ToString("0", CultureInfo.InvariantCulture))).Append('\n');
                                }

                                runs.Append($"{key},{seed},{sim.Loans},{sim.Deaths},{sim.DeepestFloor},{sim.Problem}\n");
                                foreach (KeyValuePair<string, long> e in sim.EarnedByItem)
                                {
                                    earned.TryGetValue(e.Key, out long g);
                                    earned[e.Key] = g + e.Value;
                                    sold.TryGetValue(e.Key, out int n);
                                    sold[e.Key] = n + sim.SoldByItem[e.Key];
                                }
                            }
                        }

                        foreach (KeyValuePair<string, long> e in earned.OrderByDescending(e => e.Value))
                        {
                            items.Append($"{tuning.Name},{who.Name},{pace.Name},{e.Key},{e.Value / Seeds},{sold[e.Key] / Seeds}\n");
                        }
                    }
                }
            }

            File.WriteAllText(Path.Combine(folder, "daily.csv"), daily.ToString());
            File.WriteAllText(Path.Combine(folder, "items.csv"), items.ToString());
            File.WriteAllText(Path.Combine(folder, "runs.csv"), runs.ToString());
        }

        /// <summary>The "Stress" row of §16.3 and LP3-LP5 of §24.8.</summary>
        [Test]
        [Explicit("Writes a table; run it by name.")]
        public void Stress()
        {
            var text = new StringBuilder();
            var idle = new Persona { Name = "Nobody", IdleDayChance = 1f };
            string[] town = { "SV001", "SV002", "SV003", "EC001", "SE001", "SV001", "SV002", "EC001" };
            foreach (int gold in new[] { 5000, 2000 })
            {
                using (var sim = new EconomySimulator(idle, Pace.Normal, 1, null, gold))
                {
                    town.ToList().ForEach(id => sim.BuyBuilding(id));
                    int left = sim.Ledger.Gold;
                    sim.Run(30);
                    text.Append($"AFK 30 days, {town.Length} buildings, {left} gold left: gold {sim.Ledger.Gold}, ")
                        .Append($"income {sim.Rows.Sum(r => r.Earned)}, upkeep a day {sim.Rows[5].Spent}, ")
                        .Append($"overdue {sim.Finance.DelinquentDays}, debt {sim.Finance.UnpaidMaintenanceDebt}\n");
                }
            }

            foreach (Persona who in Persona.All.Where(p => p.Name == "Farmer" || p.Name == "Adventurer"))
            {
                foreach (Pace pace in new[] { Pace.Casual, Pace.Normal })
                {
                    FromNothing(who, pace, text);
                    LoanAllSpent(who, pace, text, emergency: false);
                    LoanAllSpent(who, pace, text);
                    LoanAllSpent(who, pace, text, sellBack: true);
                }
            }

            // One trade and nothing else, the gold kept: what is a whole day of it worth? A fifth of the day is the shop.
            foreach (Persona one in new[]
            {
                new Persona { Name = "Fishing, sold grilled", Fish = .8f, CraftsToSell = true },
                new Persona { Name = "Fishing, sold raw", Fish = .8f },
                new Persona { Name = "Gathering", Gather = .8f }
            })
            {
                foreach (Pace pace in Pace.All)
                {
                    using (var sim = new EconomySimulator(one, pace, 1))
                    {
                        sim.Run(30);
                        text.Append($"{one.Name} all day, {pace.Name}: earned less spent a day, days 2-7 ")
                            .Append($"{sim.Rows.Where(r => r.Day > 1 && r.Day <= 7).Average(r => r.Earned - r.Spent):0}, days 8-30 ")
                            .Append($"{sim.Rows.Where(r => r.Day > 7).Average(r => r.Earned - r.Spent):0}\n");
                    }
                }
            }

            string[] utilities = { "UT001", "UT002", "UT003", "UT004" };
            foreach (string[] city in new[]
            {
                utilities, new[] { "RS001" }, new[] { "PR001", "PR001" }, Enumerable.Repeat("SV003", 6).ToArray(),
                utilities.Concat(Enumerable.Repeat("RS001", 6)).ToArray(), utilities.Concat(Enumerable.Repeat("RS001", 20)).ToArray(),
                utilities.Concat(Enumerable.Repeat("SV003", 6)).ToArray(), utilities.Concat(Enumerable.Repeat("EC003", 6)).ToArray(),
                utilities.Concat(Enumerable.Repeat("SV001", 6)).ToArray()
            })
            {
                using (var sim = new EconomySimulator(idle, Pace.Normal, 1))
                {
                    city.ToList().ForEach(sim.PlaceForFree);
                    text.Append("City of " + string.Join(" + ", city.GroupBy(id => id).Select(g => g.Key + "x" + g.Count())))
                        .Append($": mood {sim.Score.GetLastSentimentScore():0.0}, income x{sim.Score.GetPassiveIncomeMultiplier():0.0}, ")
                        .Append($"riot {sim.Score.BlocksProduction()}\n");
                }
            }

            using (var sim = new EconomySimulator(idle, Pace.Normal, 1))
            {
                FloorTable(sim, text);
                int loops = 0;
                foreach (ItemDbEntry e in ItemDatabase.GetAllItemEntriesSnapshot().Where(e => e.npcBuyPrice > 0))
                {
                    int basePrice = e.sellPrice > 0 ? e.sellPrice : e.npcBuyPrice;
                    int cheapest = FantasyMerchant.Hero.HeroStatsAndRingsRules.ShopPrice(e.npcBuyPrice, "HR000", 5);
                    foreach (var channel in new[] { MarketSellChannel.NpcShop, MarketSellChannel.Market })
                        if (sim.Market.QuoteSellTotal(e.id, 1, basePrice, channel) > cheapest) loops++;
                }

                Assert.Zero(loops);
                text.Append($"Profitable discounted resale quotes across both channels: {loops}\n");
            }

            File.WriteAllText(Path.Combine(Folder(), "stress.txt"), text.ToString());
        }

        private static void FromNothing(Persona who, Pace pace, StringBuilder text)
        {
            using (var sim = new EconomySimulator(who, pace, 1, new Tuning { NoCraftToSell = true }, 0))
            {
                sim.Run(15);
                text.Append($"From 0 gold, {who.Name} {pace.Name}: {string.Join(" ", sim.Rows.Select(r => r.Gold))}\n");
            }
        }

        private static void LoanAllSpent(Persona who, Pace pace, StringBuilder text, bool sellBack = false, bool emergency = true)
        {
            using (var sim = new EconomySimulator(who, pace, 1, new Tuning { NoCraftToSell = true, EmergencyTrading = emergency, Intensive = true }, 0))
            {
                if (!emergency) text.Append("Control without recovery route: ");
                Assert.IsTrue(sim.Finance.TryTakeLoan("STARTER_LOAN"));
                new List<string> { "RS001", "EC003", "EC003", "SE003" }.ForEach(id => sim.BuyBuilding(id));
                if (sellBack)
                {
                    // Same liabilities, but recover some working capital using the actual sell-back command.
                    var center = sim.Buildings.GetPlacedBuildings().Single(b => b.buildingId == "SE003");
                    Assert.IsTrue(sim.Buildings.TrySellBackPlaced(center.instanceGuid));
                    text.Append($"After selling SE003 (cash {sim.Ledger.Gold}) ");
                }
                sim.Run(40);
                text.Append($"STARTER_LOAN all spent, {who.Name} {pace.Name}: worst {sim.Rows.Max(r => r.Overdue)} days late, ")
                    .Append($"damaged {sim.Buildings.GetPlacedBuildings().Count(b => b.isDamaged)}, debt day 10/20/30/40 ")
                    .Append($"{sim.Rows[9].Debt}/{sim.Rows[19].Debt}/{sim.Rows[29].Debt}/{sim.Rows[39].Debt}, gold {sim.Ledger.Gold}\n");
            }
        }

        private static void FloorTable(EconomySimulator sim, StringBuilder text)
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                sim.Weigh(floor, "", 0, "", "", out _, out float bare, out _);
                sim.Weigh(floor, "WP-MC01", 5, "AR-MC02", "AR-MC01", out float slow, out float early, out double loot);
                sim.Weigh(floor, "WP-MC03", 5, "AR-MC03", "AR-MC01", out float fast, out float late, out _);
                text.Append($"Floor {floor}: HP lost bare {bare:0} / staff 01 +5, armor 02 {early:0} / staff 03 +5, armor 03 {late:0} of 130, ")
                    .Append($"seconds {slow:0} / {fast:0}, drops {loot:0} gold\n");
            }
        }

        private static string Folder()
        {
            // Not Temp: Unity empties that when it closes.
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/EconomySimulation"));
            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
