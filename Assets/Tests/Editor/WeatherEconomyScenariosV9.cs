using System.Collections;
using System.Globalization;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public partial class PassiveIncomeCityWiringV9Tests
    {
        private static void Wire(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        private static void Bind<T>(T value)
        {
            typeof(T).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                .GetSetMethod(true).Invoke(null, new object[] { value });
        }

        [Test]
        public void WeatherEconomy_MissedInstallmentPenaltySurvivesOriginalTermAndReload()
        {
            var finance = cityGo.AddComponent<CityFinanceSystem>();
            finance.Initialize(ledger, city, null);
            finance.SetLoansEnabled(true);
            Assert.IsTrue(finance.TryTakeLoan("STARTER_LOAN"));
            Assert.IsTrue(ledger.TryRecordExpense("StressOutflow", ledger.Gold));
            finance.TickDailyFinance();
            Assert.AreEqual(11055, finance.OutstandingLoanDebt);
            ledger.RecordIncome("MarketSell", 11055);
            for (int i = 0; i < 20; i++) finance.TickDailyFinance();
            Assert.AreEqual(55, ledger.Gold);
            Assert.AreEqual(55, finance.OutstandingLoanDebt, "Unpaid penalty was forgiven at the end of the original term.");
            var snapshot = new GameSaveFile();
            finance.PopulateLoanFieldsForSave(snapshot);
            Assert.AreEqual(1, snapshot.loanDueDay);
            snapshot.loanDueDay = 0;
            snapshot.loanDailyInstallment = 0;
            finance.ApplyLoanFieldsFromSave(snapshot);
            Assert.AreEqual(550, finance.ActiveLoanDailyInstallment);
            Assert.AreEqual(55, finance.OutstandingLoanDebt);
            finance.TickDailyFinance();
            Assert.AreEqual(0, ledger.Gold);
            Assert.IsFalse(finance.HasActiveLoan);
        }

        [Test]
        public void WeatherEconomy_CityBuffsReachHeroTourismAndCarbon_AndRespectCaps()
        {
            var oldHero = PlayerStats.Instance;
            var oldSynergy = BuildingSynergySystem.Instance;
            var synergy = buildingGo.AddComponent<BuildingSynergySystem>();
            var hero = buildingGo.AddComponent<PlayerStats>();
            var score = cityGo.AddComponent<CityScoreManager>();
            try
            {
                Bind(building);
                Bind(hero);
                synergy.RegisterInstanceForEditModeTests();
                void Place(string id, int x)
                {
                    inventory.AddItem(id, 1);
                    Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(x, 0, 0)));
                    synergy.RescanFromBuildingSystem();
                }
                Place("AM003", 0);
                Place("AM006", 4);
                float paired = hero.Attack;
                string guid = building.GetPlacedBuildings()[0].instanceGuid;
                building.SetPlacedDamaged(guid, true);
                synergy.RescanFromBuildingSystem();
                Assert.Greater(hero.Attack, 0);
                Assert.AreEqual(hero.Attack * 1.05f, paired, .001f);
                building.SetPlacedDamaged(guid, false);
                synergy.RescanFromBuildingSystem();
                Assert.AreEqual(paired, hero.Attack, .001f);
                Place("AM005", 12);
                Place("SV004", 16);
                Assert.AreEqual(1.15f, BuildingCityBuffTourismBridge.GetTourismMultiplier(), .001f);
                Place("AM007", 24);
                Place("AM007", 32);
                Assert.AreEqual(1.30f, BuildingCityBuffTourismBridge.GetTourismMultiplier(), .001f);
                Place("WT003", 40);
                Place("AM004", 44);
                Place("SE001", 48);
                Assert.AreEqual(10, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
                Assert.AreEqual(3, BuildingSynergyRuntimeStore.Happiness);
                typeof(CityScoreManager).GetMethod("RecomputeCache", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(score, null);
                Assert.AreEqual(-105, score.GetLastNetCarbon());
                for (int i = 0; i < 4; i++) Place("AM002", 60 + i * 8);
                Assert.AreEqual(25, BuildingCityBuffP2RuntimeStore.AtkPercent);
                for (int i = 0; i < 8; i++) Place("AM001", 110 + i * 8);
                Assert.AreEqual(40, BuildingCityBuffP2RuntimeStore.HappinessFlat);
            }
            finally
            {
                Bind(oldHero);
                ResetSingleton(typeof(BuildingSystem));
                BuildingSynergySystem.ClearInstanceForTests();
                if (oldSynergy != null) oldSynergy.RegisterInstanceForEditModeTests();
                BuildingSynergyRuntimeStore.ClearForTests();
                BuildingSynergyBrokenPlacementRegistry.ClearForTests();
                BuildingCityBuffP2RuntimeStore.ClearForTests();
            }
        }

        [TestCase(0, 0)]
        [TestCase(200, 7)]
        public void WeatherEconomy_AutoPayoffClearsOnlyFullySettledOverdue(int maintenance, int expectedOverdue)
        {
            var finance = cityGo.AddComponent<CityFinanceSystem>();
            finance.Initialize(ledger, city, null);
            finance.ApplyLoanFieldsFromSave(new GameSaveFile
            {
                isLoanActive = true, loanPlanId = "STARTER_LOAN", activeLoanAmount = 55,
                loanDailyInstallment = 550, loanDueDay = 1, loanDelinquentDays = 8,
                loanUnpaidMaintenanceDebt = maintenance
            });
            ledger.RecordIncome("MarketSell", 55);
            finance.TickDailyFinance();
            Assert.AreEqual(0, finance.OutstandingLoanDebt);
            Assert.AreEqual(maintenance, finance.UnpaidMaintenanceDebt);
            Assert.AreEqual(expectedOverdue, finance.DelinquentDays);
        }

        private static IEnumerable EconomyLayouts()
        {
            // Each scenario uses the same input schedule in all three comparisons.
            string[] profiles = {
                "Farmer|12|0|AM004 SE001 RS001 SV003",
                "Merchant|8|4|AM001 EC001 EC002 EC003",
                "Investor|6|4|EC003 EC002 RS001 SV003",
                "Adventurer|3|18|AM004 SE001 AM003 AM006",
                "Automation|10|2|PR003 SE003 PR002 WT002",
                "Balanced|8|6|AM004 SE001 AM002 SV002 EC003 EC002",
                "PoorManagement|2|1|EC003 EC002 PR002 WT002",
                "MinMax|16|10|EC003 EC002 RS001 SV003 AM002 SV002 RS002 RS003"
            };
            foreach (string profile in profiles)
            foreach (int weatherSeed in new[] { 1337, 2026, 4517 })
            foreach (string mode in new[] { "Far", "Near", "Sunny", "SunnyFar" })
                yield return new TestCaseData(profile, mode, weatherSeed).SetName("WeatherEconomy_" + profile.Split('|')[0] + "_" + mode + "_" + weatherSeed);
        }

        [TestCaseSource(nameof(EconomyLayouts))]
        public void WeatherEconomySeasonalSettlement(string plan, string mode, int weatherSeed)
        {
            var oldPhase = GamePhaseManager.Current;
            var oldRandom = Random.state;
            var previousCycle = DailyCycleSystem.Instance;
            var previousSynergy = BuildingSynergySystem.Instance;
            var crop = ScriptableObject.CreateInstance<CropData>();
            var report = new System.Text.StringBuilder();
            var clock = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var fields = plan.Split('|');
                string profile = fields[0];
                int plots = int.Parse(fields[1]), encounters = int.Parse(fields[2]);
                string[] queue = fields[3].Split(' ');
                var rng = new System.Random(1337);
                Random.InitState(1337);
                var score = cityGo.AddComponent<CityScoreManager>();
                Bind(score);
                var season = cityGo.AddComponent<SeasonSystem>();
                var weather = cityGo.AddComponent<WeatherSystem>();
                var cycle = cityGo.AddComponent<DailyCycleSystem>();
                Wire(weather, "randomSeed", weatherSeed);
                Wire(cycle, "seasonSystem", season);
                Wire(cycle, "weatherSystem", weather);
                Bind(cycle);
                cycle.Initialize();
                Bind(building);
                Bind(ledger);
                Bind(inventory);
                var synergy = buildingGo.AddComponent<BuildingSynergySystem>();
                synergy.RegisterInstanceForEditModeTests();
                var market = cityGo.AddComponent<MarketSystem>();
                var pricing = cityGo.AddComponent<PriceVolatilitySystem>();
                var finance = cityGo.AddComponent<CityFinanceSystem>();
                GamePhaseManager.SetPhase(GamePhase.Phase1);
                pricing.Initialize();
                market.Initialize(ledger, inventory);
                Assert.AreEqual(1f, pricing.GetMultiplier("Cucumber"));
                GamePhaseManager.SetPhase(GamePhase.Phase3);
                finance.Initialize(ledger, city, null);
                finance.SetLoansEnabled(true);
                ledger.SetStartingGold(5000);
                ledger.Initialize();
                LedgerOperatingIncomeTracker.ResetSessionForTests();
                ClosedDayTotals.Clear();
                MarketDemandState.ResetForTests();
                TransactionReplayGuard.ResetForTests();
                Assert.IsTrue(CropCatalog.TryGetByCropId("Cucumber", out var def));
                Wire(crop, "cropId", def.CropId);
                Wire(crop, "harvestItemId", def.HarvestItemId);
                Wire(crop, "yieldCount", def.YieldCount);
                Wire(crop, "growDays", def.GrowDays);
                var tile = cityGo.AddComponent<FarmTile>();
                int seed = ItemDatabase.GetNpcBuyPrice(def.SeedItemId);
                Assert.Greater(seed, 0);
                int next = 0, xp = 0, batch = 0;
                int carry = inventory.GetCount("Cucumber") + inventory.GetCount("WoodLog") + inventory.GetCount("IronOre");
                string damaged = null;
                // Sample the floor 2 / MS002 drop table. No floor-clear gold.
                var drops = Resources.Load<TextAsset>("Data/DungeonItemDropTable").text.Split('\n');
                for (int day = 1; day <= 120; day++)
                {
                    cycle.ApplyLoadedTotalDaysElapsed(day - 1);
                    weather.RollWeather(day, season.CurrentSeason);
                    if (mode.StartsWith("Sunny")) weather.RestoreSavedWeather(WeatherType.Sunny);
                    var w = weather.CurrentWeather;
                    float cucumberSeason = season.CurrentSeason == SeasonType.Rainy ? 0.90f : season.GetMarketMultiplier();
                    Assert.AreEqual(1.05f * cucumberSeason, pricing.GetMultiplier("Cucumber"), .0001f);
                    if (day == 81)
                    {
                        Assert.AreEqual(1.30f, pricing.GetMultiplier("FishMeat"), .0001f);
                        Assert.AreEqual(1f, pricing.GetMultiplier("IceFish"), .0001f);
                    }
                    if (day == 1)
                    {
                        int buy = ItemDatabase.GetNpcBuyPrice("CucumberSeed");
                        Assert.LessOrEqual(market.QuoteSellTotal("CucumberSeed", 1000, buy), 1000L * buy);
                    }
                    if (day == 81)
                    {
                        market.SetVolatilityEnabled(false);
                        long neutral = market.QuoteSellTotal("Cucumber", 10, 40);
                        market.SetVolatilityEnabled(true);
                        Assert.Greater(market.QuoteSellTotal("Cucumber", 10, 40), neutral);
                    }
                    int start = ledger.Gold, capital = 0, seedCost = 0, repair = 0, loan = 0;
                    int level = MerchantProgressionRules.GetLevelFromTotalExp(xp);
                    if (day == 8 && (profile == "Investor" || profile == "PoorManagement"))
                    {
                        int before = ledger.Gold;
                        Assert.IsTrue(finance.TryTakeLoan("STARTER_LOAN"));
                        loan = ledger.Gold - before;
                        Assert.AreEqual(550, finance.ActiveLoanDailyInstallment);
                    }
                    if (day == 9 && profile == "PoorManagement")
                    {
                        capital = ledger.Gold; // deliberate zero-cash stress, not a normal purchase
                        Assert.IsTrue(ledger.TryRecordExpense("StressOutflow", capital));
                    }
                    if (next < queue.Length && !finance.IsActionBlocked)
                    {
                        string id = queue[next];
                        Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out var entry));
                        if (level >= entry.unlockLevel && ledger.Gold >= entry.npcBuyPrice + 300)
                        {
                            Assert.IsTrue(ledger.TryRecordExpense("BuildingBuy", entry.npcBuyPrice));
                            capital += entry.npcBuyPrice;
                            inventory.AddItem(id, 1);
                            Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(next * (mode.EndsWith("Far") ? 8 : 4), 0, 0)));
                            next++;
                        }
                    }
                    if (day == 46 && next > 0)
                    {
                        damaged = building.GetPlacedBuildings()[0].instanceGuid;
                        // A loan default can have damaged the first building before the raid.
                        if (!building.IsPlacedDamaged(damaged)) Assert.IsTrue(building.SetPlacedDamaged(damaged, true));
                        Assert.IsTrue(building.IsPlacedDamaged(damaged));
                    }
                    if (day >= 49 && damaged != null && building.TryGetPlacedRepairCost(damaged, out int cost) && ledger.Gold >= cost)
                    {
                        Assert.IsTrue(building.TryRepairPlaced(damaged));
                        repair = cost;
                        damaged = null;
                    }
                    synergy.RescanFromBuildingSystem();
                    typeof(CityScoreManager).GetMethod("RecomputeCache", BindingFlags.NonPublic | BindingFlags.Instance)
                        .Invoke(score, null);
                    int regen = BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus();
                    float stamina = 100 + Mathf.Min(30, building.GetCountForBuildingId("AM004") * 10 + regen);
                    float action = WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(w, true);
                    bool shortage = day >= 42 && day <= 44;
                    if (tile.Crop == null)
                    {
                        batch = Mathf.Min(plots * (day <= 7 ? 1 : day <= 30 ? 2 : 3), ledger.Gold / seed,
                            Mathf.FloorToInt(stamina / (2 * action)));
                        if (batch > 0)
                        {
                            seedCost = batch * seed;
                            Assert.IsTrue(ledger.TryRecordExpense("SeedBuy", seedCost));
                            tile.Plant(crop);
                            stamina -= action * batch;
                        }
                    }
                    int harvested = 0;
                    if (tile.Crop != null)
                    {
                        if (!shortage && !SeasonalWateringRules.WeatherAutoWaters(w) && stamina >= action * batch)
                        {
                            tile.Water();
                            stamina -= action * batch;
                        }
                        tile.AdvanceDaySeasonal(cycle.GetGrowthMultiplier(), season.CurrentSeason, w);
                        if (tile.IsReady && stamina >= batch * action)
                        {
                            harvested = tile.Harvest() * batch;
                            inventory.AddItem(def.HarvestItemId, harvested);
                            stamina -= batch * action;
                        }
                    }
                    int kills = stamina >= 30 ? Mathf.Min(encounters, Mathf.FloorToInt(stamina - 30)) : 0;
                    int loot = 0;
                    foreach (string line in drops)
                    {
                        if (!line.StartsWith("2,") || !line.Trim().EndsWith(",MS002")) continue;
                        var parts = line.Trim().Split(',');
                        double chance = double.Parse(parts[4], CultureInfo.InvariantCulture);
                        for (int k = 0; k < kills; k++)
                            if (rng.NextDouble() < chance)
                            {
                                int amount = rng.Next(int.Parse(parts[2]), int.Parse(parts[3]) + 1);
                                inventory.AddItem(parts[1], amount);
                                loot += amount;
                            }
                    }
                    int sold = 0, sales = 0;
                    if (profile != "Merchant" || day % 3 == 0)
                    foreach (string id in new[] { "Cucumber", "WoodLog", "IronOre" })
                    {
                        int count = inventory.GetCount(id);
                        if (count == 0) continue;
                        int price = ItemDatabase.GetSuggestedSellPrice(id);
                        var tx = TransactionReplayGuard.Next(MarketSystem.ReplayOwner, day - 1);
                        Assert.IsTrue(market.SellItem(id, count, price, tx, out int paid, out bool retry));
                        Assert.IsFalse(retry);
                        int balance = ledger.Gold;
                        Assert.IsTrue(market.SellItem(id, count, price, tx, out _, out bool repeated));
                        Assert.IsTrue(repeated);
                        Assert.AreEqual(balance, ledger.Gold);
                        Assert.AreEqual(0, inventory.GetCount(id));
                        sold += count;
                        sales += paid;
                    }
                    carry += harvested + loot - sold;
                    Assert.AreEqual(carry, inventory.GetCount("Cucumber") + inventory.GetCount("WoodLog") + inventory.GetCount("IronOre"));
                    xp += MerchantExpRules.SleepExpPerDay + MerchantExpRules.GetExpFromSaleGold(sales);
                    int beforeDebt = finance.OutstandingLoanDebt;
                    int due = finance.ActiveLoanDailyInstallment;
                    var result = DailySettlementCoordinator.Settle(day, passive, building, finance);
                    Assert.IsTrue(result.settled);
                    int balanceAfter = ledger.Gold;
                    Assert.IsFalse(DailySettlementCoordinator.Settle(day, passive, building, finance).settled);
                    Assert.AreEqual(balanceAfter, ledger.Gold);
                    ClosedDayTotals.Resolve(day, out int gross, out _, out _);
                    int passiveGold = gross - sales;
                    Assert.AreEqual(sales >= ActivePlayDayTracker.ActiveDayIncomeThreshold, result.realPlayDay);
                    Assert.GreaterOrEqual(balanceAfter, 0);
                    Assert.GreaterOrEqual(passiveGold, 0);
                    if (!result.realPlayDay) Assert.AreEqual(0, passiveGold);
                    int pnl = gross - seedCost - repair - result.opexCharged - result.opexUnpaidRecordedAsDebt;
                    int debt = finance.OutstandingLoanDebt;
                    if (beforeDebt > 0 && debt == 0 && finance.UnpaidMaintenanceDebt == 0)
                    {
                        Assert.Zero(finance.DelinquentDays);
                        Assert.IsFalse(finance.IsActionBlocked);
                    }
                    int installment = Mathf.Min(due, Mathf.Max(0, beforeDebt - debt));
                    int other = start + gross + loan - capital - repair - seedCost - result.opexCharged - installment - balanceAfter;
                    Assert.GreaterOrEqual(other, 0);
                    if (day == 30 || day == 80 || day == 120)
                    {
                        MarketDemandState.Capture(out var itemIds, out var q, out int last);
                        MarketDemandState.ResetForTests();
                        MarketDemandState.Restore(itemIds, q, last);
                        var snapshot = new GameSaveFile();
                        finance.PopulateLoanFieldsForSave(snapshot);
                        finance.ApplyLoanFieldsFromSave(snapshot);
                        Assert.AreEqual(debt, finance.OutstandingLoanDebt);
                        int savedWeather = WeatherSaveBridge.CaptureOrdinalForSave();
                        weather.RestoreSavedWeather(WeatherType.Storm);
                        WeatherSaveBridge.ApplyAfterLoad(cycle, savedWeather);
                        Assert.AreEqual(w, weather.CurrentWeather);
                        var stock = inventory.CaptureInventoryForSave();
                        inventory.RestoreInventoryFromSave(stock);
                        Assert.AreEqual(last, MarketDemandState.LastDecayDayIndex);
                        synergy.RescanFromBuildingSystem();
                    }
                    report.AppendLine($"[V9SIM]{profile},{mode},{day},{season.CurrentSeason},{w},{balanceAfter},{sales},{passiveGold},{pnl},{debt},{finance.UnpaidMaintenanceDebt},{finance.DelinquentDays},{seedCost},{harvested},{loot},{sold},{level},{xp},{next},{synergy.ActiveEntries.Count},{regen},{capital},{repair},{loan},{installment},{result.opexCharged},{result.opexUnpaidRecordedAsDebt},{other},{clock.ElapsedMilliseconds},{carry},{score.GetLastNetCarbon()},{Mathf.RoundToInt(score.GetLastSentimentScore()*100f)},{building.GetDamagedPlacedGuids().Count},{weatherSeed}");
                }
                Debug.Log(report.ToString());
            }
            finally
            {
                Object.DestroyImmediate(crop);
                GamePhaseManager.SetPhase(oldPhase);
                Random.state = oldRandom;
                Bind(previousCycle);
                ResetSingleton(typeof(CityScoreManager));
                ResetSingleton(typeof(BuildingSystem));
                ResetSingleton(typeof(LedgerSystem));
                ResetSingleton(typeof(InventorySystem));
                BuildingSynergySystem.ClearInstanceForTests();
                if (previousSynergy != null) previousSynergy.RegisterInstanceForEditModeTests();
                BuildingSynergyRuntimeStore.ClearForTests();
                BuildingSynergyBrokenPlacementRegistry.ClearForTests();
                BuildingCityBuffP2RuntimeStore.ClearForTests();
                MarketDemandState.ResetForTests();
                TransactionReplayGuard.ResetForTests();
                LedgerOperatingIncomeTracker.ResetSessionForTests();
                ClosedDayTotals.Clear();
            }
        }
    }
}
