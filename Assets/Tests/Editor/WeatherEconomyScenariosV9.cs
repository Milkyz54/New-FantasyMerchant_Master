using FantasyMerchant.Hero;
using FantasyMerchant.Equipment;
using System.Linq;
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
        public void StormFloodProtectsSmallShopsAndCapsLoss()
        {
            Assert.AreEqual(0, StormFlood.LostRevenue(150, SkyKind.Storm));
            Assert.AreEqual(10, StormFlood.LostRevenue(250, SkyKind.Storm));
            Assert.AreEqual(50, StormFlood.LostRevenue(5000, SkyKind.Storm));
            Assert.AreEqual(0, StormFlood.LostRevenue(5000, SkyKind.HeavyRain));
        }

        [Test]
        public void CityDemand_NoCliffOrDoubleDiscount()
        {
            Assert.AreEqual(0, PassiveIncomeSystem.DailyOutletRevenue(0));
            Assert.AreEqual(1200, PassiveIncomeSystem.DailyOutletRevenue(1200));
            Assert.AreEqual(1200, PassiveIncomeSystem.DailyOutletRevenue(1201));
            Assert.AreEqual(1201, PassiveIncomeSystem.DailyOutletRevenue(1202));
            Assert.AreEqual(2100, PassiveIncomeSystem.DailyOutletRevenue(3000));
        }

        [Test]
        public void StarterDebt_NoRunawayFees_NoWriteOffWhenLoading()
        {
            var finance = cityGo.AddComponent<CityFinanceSystem>();
            finance.Initialize(ledger, city, null);
            finance.SetLoansEnabled(true);
            Assert.IsTrue(finance.TryTakeLoan("STARTER_LOAN"));
            Assert.IsTrue(ledger.TryRecordExpense("StressOutflow", ledger.Gold));
            for (int i = 0; i < 40; i++) finance.TickDailyFinance();
            Assert.AreEqual(12000, finance.OutstandingLoanDebt);
            var snapshot = new GameSaveFile();
            finance.PopulateLoanFieldsForSave(snapshot);
            snapshot.activeLoanAmount = 13615;
            finance.ApplyLoanFieldsFromSave(snapshot);
            finance.TickDailyFinance();
            Assert.AreEqual(13615, finance.OutstandingLoanDebt);
            ledger.RecordIncome("Trade", 550);
            finance.TickDailyFinance();
            Assert.AreEqual(13065, finance.OutstandingLoanDebt);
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

        // ---- Dungeon dive model (2026-12-21, sim/dungeon-depth-by-day) ----
        // Every dungeon entry starts on floor 1 (DungeonFloorAscendAuthority.PrepareDungeonEntry) and the
        // stairs open only after every monster on the floor is dead, so a dive to floor N fights floors
        // 1..N in order. The depth is capped by DiveFloorCapForDay and by the profile's dungeon time for
        // the day; whatever was killed before the time ran out is carried home and sold.
        // Not modelled: hero HP and food (a dive never fails, so the half-haul penalty never applies),
        // crafting cost of the weapons, area hits (one target per swing), boss raids.
        private const float DiveSwingSeconds = 0.5f;            // human input at 2 swings/s, below the 2.5/s ceiling
        private const float DiveApproachSecondsPerMonster = 3f; // assumption: walk to the monster and pick up its drop
        private const float DiveStairsSeconds = 10f;            // assumption: walk to the stairs between two floors
        private const float DiveSecondsPerEncounter = 30f;      // a profile's "encounters" x 30 s = its dungeon time a day (18 -> 540 s of the 900 s waking day)
        private const float DiveBaseAttack = 10f;               // PlayerStats.attack default

        private sealed class DiveMonster { public int floor; public string typeId; public int count; public float hp; public int bite; }
        private sealed class DiveDrop { public string itemId; public int min, max; public double chance; }
        private struct DiveResult { public int floor, clearedFloor, kills, hits; public float restSeconds, seconds; }

        // Deepest floor a profile aims for that day: 2 in the first week, 3 -> 6 over days 8-30,
        // 7 -> 10 over days 31-60, then the bottom of the dungeon.
        private static int DiveFloorCapForDay(int day)
        {
            if (day <= 7) return 2;
            if (day <= 30) return 3 + (day - 8) * 3 / 22;
            if (day <= 60) return 7 + (day - 31) * 3 / 29;
            return FantasyMerchant.Combat.Dungeon.DungeonFloorAscendRules.MaxFloor;
        }

        // The hero carries the merchant weapon line from WeaponCraftByHeroData.json: WP-MC01 Common in
        // week one, WP-MC02 Rare from day 8, WP-MC03 Epic from day 31, WP-MC04 Legendary from day 61.
        private static float DiveAttackForDay(int day, int[] weaponBonus)
        {
            int tier = day <= 7 ? 0 : day <= 30 ? 1 : day <= 60 ? 2 : 3;
            return DiveBaseAttack + weaponBonus[tier];
        }

        private static int[] LoadMerchantWeaponBonuses()
        {
            string json = Resources.Load<TextAsset>("Data/WeaponCraftByHeroData").text;
            var bonus = new int[4];
            for (int i = 0; i < bonus.Length; i++)
            {
                var match = System.Text.RegularExpressions.Regex.Match(json,
                    "\"id\"\\s*:\\s*\"WP-MC0" + (i + 1) + "\"[^}]*?\"attackBonus\"\\s*:\\s*(\\d+)");
                Assert.IsTrue(match.Success, "WP-MC0" + (i + 1) + " attackBonus");
                bonus[i] = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            }
            return bonus;
        }

        // Monster mix and count per floor from DungeonFloors.csv; HP from the enemy prefab the row names,
        // times DungeonFloorScaling.csv only on rows that do not skip floor scaling.
        private static System.Collections.Generic.List<DiveMonster> LoadDiveMonsters()
        {
            var hpScale = new System.Collections.Generic.Dictionary<int, float>();
            foreach (string raw in Resources.Load<TextAsset>("Data/DungeonFloorScaling").text.Split('\n'))
            {
                var p = raw.Trim().Split(',');
                if (p.Length > 1 && int.TryParse(p[0], out int f))
                    hpScale[f] = float.Parse(p[1], CultureInfo.InvariantCulture);
            }
            var hpField = typeof(SimpleEnemy).GetField("baseHp", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(hpField);
            var list = new System.Collections.Generic.List<DiveMonster>();
            foreach (string raw in Resources.Load<TextAsset>("Data/DungeonFloors").text.Split('\n'))
            {
                var p = raw.Trim().Split(',');
                if (p.Length < 6 || !int.TryParse(p[0], out int floor)) continue;
                var prefab = Resources.Load<GameObject>("Prefabs/Enemies/" + p[1]);
                Assert.IsNotNull(prefab, p[1]);
                var enemy = prefab.GetComponentInChildren<SimpleEnemy>(true);
                Assert.IsNotNull(enemy, p[1]);
                float hp = (float)hpField.GetValue(enemy);
                if (p[4].Trim() != "1" && hpScale.TryGetValue(floor, out float scale)) hp *= scale;
                list.Add(new DiveMonster { floor = floor, typeId = p[5].Trim(), count = int.Parse(p[2], CultureInfo.InvariantCulture), hp = hp,
                    bite = (int)typeof(SimpleEnemy).GetField("attackDamage", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(enemy) });
            }
            Assert.IsNotEmpty(list);
            return list;
        }

        private static System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<DiveDrop>> LoadDiveDrops()
        {
            var byKey = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<DiveDrop>>();
            foreach (string raw in Resources.Load<TextAsset>("Data/DungeonItemDropTable").text.Split('\n'))
            {
                var p = raw.Trim().Split(',');
                if (p.Length < 6 || !int.TryParse(p[0], out int floor)) continue;
                string key = floor + "|" + p[5].Trim();
                if (!byKey.TryGetValue(key, out var rows)) byKey[key] = rows = new System.Collections.Generic.List<DiveDrop>();
                rows.Add(new DiveDrop
                {
                    itemId = p[1].Trim(),
                    min = int.Parse(p[2], CultureInfo.InvariantCulture),
                    max = int.Parse(p[3], CultureInfo.InvariantCulture),
                    chance = double.Parse(p[4], CultureInfo.InvariantCulture)
                });
            }
            return byKey;
        }

        // One dive from floor 1 down to the day's cap. Stamina is 1 per landed hit; when it runs short the
        // hero sits and rests (HeroSitRestRules: stamina per tick, seconds per tick), which costs time.
        private static DiveResult Dive(int day, float secondsAvailable, ref float stamina, float attack,
            System.Collections.Generic.List<DiveMonster> monsters,
            System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<DiveDrop>> drops,
            System.Random rng, InventorySystem inventory, System.Collections.Generic.SortedSet<string> carried, ref int loot)
        {
            var result = new DiveResult();
            if (secondsAvailable <= 0f) return result;
            float perTick = FantasyMerchant.Hero.HeroSitRestRules.GetStaminaPerTick();
            float tickSeconds = FantasyMerchant.Hero.HeroSitRestRules.GetTickIntervalSeconds();
            int cap = DiveFloorCapForDay(day);
            for (int floor = 1; floor <= cap; floor++)
            {
                if (floor > 1)
                {
                    if (result.seconds + DiveStairsSeconds > secondsAvailable) break;
                    result.seconds += DiveStairsSeconds;
                }
                bool cleared = true;
                foreach (var monster in monsters)
                {
                    if (monster.floor != floor) continue;
                    int hits = Mathf.Max(1, Mathf.CeilToInt(monster.hp / attack));
                    drops.TryGetValue(floor + "|" + monster.typeId, out var rows);
                    for (int i = 0; i < monster.count; i++)
                    {
                        int ticks = stamina >= hits ? 0 : Mathf.CeilToInt((hits - stamina) / perTick);
                        float cost = DiveApproachSecondsPerMonster + hits * DiveSwingSeconds + ticks * tickSeconds;
                        if (result.seconds + cost > secondsAvailable) { cleared = false; break; }
                        stamina += ticks * perTick - hits;
                        result.restSeconds += ticks * tickSeconds;
                        result.seconds += cost;
                        result.hits += hits;
                        result.kills++;
                        result.floor = floor;
                        if (rows == null) continue;
                        foreach (var drop in rows)
                        {
                            if (rng.NextDouble() >= drop.chance) continue;
                            int amount = rng.Next(drop.min, drop.max + 1);
                            inventory.AddItem(drop.itemId, amount);
                            carried.Add(drop.itemId);
                            loot += amount;
                        }
                    }
                    if (!cleared) break;
                }
                if (!cleared) break;
                result.clearedFloor = floor;
            }
            return result;
        }

        private static int CountCarried(InventorySystem inventory, System.Collections.Generic.SortedSet<string> carried)
        {
            int total = 0;
            foreach (string id in carried) total += inventory.GetCount(id);
            return total;
        }

        [Test]
        public void LateDragonKnight_GroupedDiveBudget_AllTenP2Floors()
        {
            // Feasibility envelope, separate from merchant earnings. Pull at most three
            // identical monsters together; count only direct hits, no burn or healing.
            var heroes = HeroProgressionDataCatalog.HeroRoster.heroes;
            int attack = 10 + HeroStatsAndRingsRules.AttackExtra(heroes.First(h => h.id == "HR006"),
                heroes.First(h => h.id == "HR000"), HeroProgressionDataCatalog.HeroProgression.maxLevel);
            Assert.IsTrue(WeaponCraftByHeroCatalog.TryGetItem("WP-DK04", out var spear));
            attack += EquipmentUpgradeRules.ComputeAttackBonus(spear.attackBonus, 5);
            int kills = 0, swings = 0, groups = 0;
            float seconds = 0;
            var rows = LoadDiveMonsters();
            for (int floor = 1; floor <= 10; floor++)
            {
                int start = kills;
                if (floor > 1) seconds += DiveStairsSeconds;
                foreach (var m in rows.Where(m => m.floor == floor))
                {
                    int hits = Mathf.CeilToInt(m.hp / attack);
                    for (int i = 0; i < m.count; i += 3)
                    {
                        int targets = Mathf.Min(3, m.count - i);
                        kills += targets;
                        groups++;
                        swings += hits;
                        seconds += DiveApproachSecondsPerMonster + hits * DiveSwingSeconds;
                        // First swing is immediate. Confirm each group dies before its first bite.
                        Assert.Less((hits - 1) * DiveSwingSeconds,
                            SimpleEnemy.ContactDelay(m.bite));
                    }
                }
                Assert.AreEqual(10 + 2 * floor, kills - start);
            }
            int rest = Mathf.CeilToInt(Mathf.Max(0, swings - 100) / (float)HeroSitRestRules.GetStaminaPerTick());
            seconds += rest * HeroSitRestRules.GetTickIntervalSeconds();
            int wear = swings * EquipmentDurabilityCombatWearRules.GetWeaponAttackWear();
            Assert.LessOrEqual(wear, EquipmentDurabilityRules.DefaultMaxDurability * 2);
            Assert.AreEqual(210, kills);
            Assert.LessOrEqual(seconds, 18 * DiveSecondsPerEncounter);
            Debug.Log($"[P2Dive] attack={attack} groups={groups} kills={kills} swings={swings} wear={wear} seconds={seconds}");
        }

        private static IEnumerable EconomyLayouts()
        {
            // Each scenario uses the same input schedule in all three comparisons.
            string[] profiles = {
                "Farmer|12|0|AM004 SE001 RS001 SV003",
                "FarmerApple|12|0|AM004 SE001 RS001 SV003|Apple",
                "FarmerRedBean|12|0|AM004 SE001 RS001 SV003|RedBean",
                "Merchant|8|4|AM001 EC001 EC002 EC003 EC001",
                "Investor|6|4|EC003 EC002 RS001 SV003 EC003 EC002 EC003 EC002",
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
            var priorWeather = FungusWeatherDayTracker.PreviousDayEndWeather;
            var crop = ScriptableObject.CreateInstance<CropData>();
            var report = new System.Text.StringBuilder();
            var clock = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var fields = plan.Split('|');
                string profile = fields[0];
                int plots = int.Parse(fields[1]), encounters = int.Parse(fields[2]);
                string[] queue = fields[3].Split(' ');
                Rect previousPlot = default;
                float previousX = 0;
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
                Assert.IsTrue(CropCatalog.TryGetByCropId(fields.Length > 4 ? fields[4] : "Cucumber", out var def));
                Wire(crop, "cropId", def.CropId);
                Wire(crop, "harvestItemId", def.HarvestItemId);
                Wire(crop, "yieldCount", def.YieldCount);
                Wire(crop, "growDays", def.GrowDays);
                var tile = cityGo.AddComponent<FarmTile>();
                int seed = FantasyMerchant.Hero.HeroStatsAndRingsRules.ShopPrice(ItemDatabase.GetNpcBuyPrice(def.SeedItemId), "HR000");
                Assert.Greater(seed, 0);
                int next = 0, xp = 0, batch = 0;
                // Everything the run harvests or loots is tracked and sold; loot ids join as they first drop.
                var carried = new System.Collections.Generic.SortedSet<string> { def.HarvestItemId };
                foreach (var round in BuildingProduction.All) carried.Add(round.ItemId);
                int carry = CountCarried(inventory, carried);
                string damaged = null;
                // Dive from floor 1 each day, deeper as the days go (DiveFloorCapForDay). No floor-clear gold
                // (DungeonFloorClearRewardPolicy): the income is the drops carried home.
                var diveMonsters = LoadDiveMonsters();
                var diveDrops = LoadDiveDrops();
                int[] weaponBonus = LoadMerchantWeaponBonuses();
                float diveSeconds = encounters * DiveSecondsPerEncounter;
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
                            // Keep the same routes, but leave room for each actual footprint.
                            bool far = mode.EndsWith("Far");
                            float left = BuildingRoom.Plot(id, Vector2.zero).xMin;
                            float x = next == 0 ? 0 : Mathf.Max(previousX + (far ? 8 : 4),
                                previousPlot.xMax - left + (far ? 2f : 0f));
                            Rect plot = BuildingRoom.Plot(id, new Vector2(x, 0));
                            if (next > 0) Assert.IsFalse(BuildingRoom.Share(previousPlot, plot), id);
                            Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(x, 0, 0)));
                            previousPlot = plot;
                            previousX = x;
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
                    int loot = 0;
                    float attack = DiveAttackForDay(day, weaponBonus);
                    var dive = Dive(day, diveSeconds, ref stamina, attack, diveMonsters, diveDrops, rng, inventory, carried, ref loot);
                    Assert.LessOrEqual(dive.seconds, diveSeconds);
                    // The Mac's floor-10 target went with its 65-monster floors; at the integration on 2026-12-21 the owner
                    // kept P2 (12 on floor 1, +2 a floor). The same 540 s dive then clears floor 5 from day 61, or floor 4 on
                    // a wet Far day (slower walk before the dive). A regression floor for P2, not a design target.
                    if (profile == "Adventurer" && day >= 61)
                        Assert.GreaterOrEqual(dive.clearedFloor, 4, $"Day {day}: reached {dive.floor}, {dive.seconds}s");
                    int sold = 0, sales = 0;
                    // Keep a daily stall open so the city receives qualifying trade on restock days too.
                    foreach (string id in new System.Collections.Generic.List<string>(carried))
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
                    Assert.AreEqual(carry, CountCarried(inventory, carried));
                    xp += MerchantExpRules.SleepExpPerDay + MerchantExpRules.GetExpFromSaleGold(sales);
                    int beforeDebt = finance.OutstandingLoanDebt;
                    int due = finance.ActiveLoanDailyInstallment;
                    FungusWeatherDayTracker.CaptureBeforeWeatherRoll(w);
                    var result = DailySettlementCoordinator.Settle(day, passive, building, finance);
                    Assert.IsTrue(result.settled);
                    // The stall sells last night's goods alongside the next day's harvest and loot.
                    carry += result.goodsProduced;
                    Assert.AreEqual(carry, CountCarried(inventory, carried), $"Workshop stock on day {day}");
                    int balanceAfter = ledger.Gold;
                    Assert.IsFalse(DailySettlementCoordinator.Settle(day, passive, building, finance).settled);
                    Assert.AreEqual(balanceAfter, ledger.Gold);
                    ClosedDayTotals.Resolve(day, out int gross, out _, out _);
                    int passiveGold = gross - sales;
                    Assert.AreEqual(sales >= ActivePlayDayTracker.ActiveDayIncomeThreshold, result.realPlayDay);
                    Assert.GreaterOrEqual(balanceAfter, 0);
                    // §24.3 on the standard Near route, after allowing for a 5k reserve.
                    if (day == 90 && mode == "Near" && profile == "Balanced")
                        Assert.Less(balanceAfter - finance.OutstandingLoanDebt - finance.UnpaidMaintenanceDebt, 105000);
                    if (day == 120 && mode == "Near")
                    {
                        // Reserve starting cash after covering both upgrades for full-time farmers,
                        // or the first upgrade for the capital-intensive automation route.
                        int available = balanceAfter - finance.OutstandingLoanDebt - finance.UnpaidMaintenanceDebt - 5000;
                        if (profile == "Adventurer" || profile == "MinMax")
                            Assert.That(balanceAfter, Is.InRange(150000, 300000), profile);
                        if (profile == "Balanced" || profile == "Investor" || profile == "Merchant" || profile.StartsWith("Farmer", System.StringComparison.Ordinal))
                            Assert.GreaterOrEqual(available, 100000, profile);
                        if (profile == "Automation")
                        {
                            Assert.AreEqual(queue.Length, next);
                            Assert.GreaterOrEqual(available, 30000, profile);
                        }
                    }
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
                    report.AppendLine($"[V9SIM]{profile},{mode},{day},{season.CurrentSeason},{w},{balanceAfter},{sales},{passiveGold},{pnl},{debt},{finance.UnpaidMaintenanceDebt},{finance.DelinquentDays},{seedCost},{harvested},{loot},{sold},{level},{xp},{next},{synergy.ActiveEntries.Count},{regen},{capital},{repair},{loan},{installment},{result.opexCharged},{result.opexUnpaidRecordedAsDebt},{other},{clock.ElapsedMilliseconds},{carry},{score.GetLastNetCarbon()},{Mathf.RoundToInt(score.GetLastSentimentScore()*100f)},{building.GetDamagedPlacedGuids().Count},{weatherSeed},{dive.floor},{dive.kills},{dive.hits},{Mathf.RoundToInt(dive.restSeconds)},{Mathf.RoundToInt(dive.seconds)},{Mathf.RoundToInt(attack)},{dive.clearedFloor}");
                }
                Debug.Log(report.ToString());
            }
            finally
            {
                FungusWeatherDayTracker.ResetForLoad(priorWeather);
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
