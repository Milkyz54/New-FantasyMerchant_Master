using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor.Simulation
{
    public sealed class DayRow
    {
        public int Day, Gold, Active, Passive, Spent, Invested, MerchantLevel, HeroLevel, Buildings, Tiles, Overdue, Debt;
        public float SecondsLeft;

        /// <summary>What the plan calls gold per day: everything earned that day, loans and refunds left out.</summary>
        public int Earned => Active + Passive;
    }

    /// <summary>
    /// Plan §16.3. The market, the day's settlement, the city's mood and tiers, loans, crop growth, weather, recipes,
    /// prices, levels, monsters and drops are the game's own code and data, not a copy of them. What is written here
    /// is only a player: what he does with the day and how fast his hands are.
    /// </summary>
    public sealed class EconomySimulator : IDisposable
    {
        public const int WakingSeconds = 18 * 50;   // 06:00-24:00 at GameBootstrapper.secondsPerHour
        private const string MerchantHero = "HR000";
        private const float BareAttack = 10f, MaxHp = 130f;
        private const int PadCells = 46 * 28;       // CityIndoorCommercialZoneLayoutRules.BuildingPadScale
        private const string Ration = "GrilledFish";   // +30 HP from the commonest fish and a pinch of salt
        private const int Rations = 6;
        private const float PadUse = .6f;           // the rest is the room to walk between them
        private const int SmallUtilities = 10300, SmallUtilityUpkeep = 170;   // UtilityServiceConfig, tier 1 of all four
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        private static readonly Type[] Singletons =
        {
            typeof(BuildingSystem), typeof(InventorySystem), typeof(LedgerSystem), typeof(CityScoreManager),
            typeof(DailyCycleSystem), typeof(FoodCraftRecipeSystem)
        };

        private sealed class Tile
        {
            public WorldFarmTileGrowthData Growth;
            public CropDefinition Crop;
            public FungusSeverity Fungus;
            public int InfectionDays;
        }

        private sealed class Animal
        {
            public string Product, Feed;
            public int Days, Progress;
        }

        private sealed class Monster
        {
            public string Type;
            public int Count, Hp, Bite;
            public float Cooldown;
        }

        private sealed class Drop
        {
            public string Type, Item;
            public int Min, Max;
            public float Rate;
        }

        private sealed class Recipe
        {
            public string Output;
            public int Qty;
            public KeyValuePair<string, int>[] Inputs;
        }

        private readonly List<GameObject> hosts = new List<GameObject>();
        private readonly int settlementSeed;
        private readonly System.Random dice;
        private readonly HashSet<int> chestsOpened = new HashSet<int>();             // floors whose chests are empty until tomorrow
        private readonly Persona who;
        private readonly Pace pace;
        private readonly Tuning tuning;
        private readonly bool craftToSell;
        private readonly float sellClick;           // the shop takes a second click on the same item for a double-click

        private readonly InventorySystem store;
        private readonly CityBuildingSystem city;
        private readonly SeasonSystem season;
        private readonly WeatherSystem weather;
        private readonly MethodInfo recomputeScore;
        private readonly int rationHeals;

        private readonly Dictionary<string, int> bag = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<Tile> tiles = new List<Tile>();
        private readonly List<Animal> animals = new List<Animal>();
        private readonly Dictionary<string, int> toolWear = new Dictionary<string, int>();
        private readonly Dictionary<int, List<Monster>> floors = new Dictionary<int, List<Monster>>();
        private readonly Dictionary<int, List<Drop>> drops = new Dictionary<int, List<Drop>>();
        private readonly List<Recipe> recipes = new List<Recipe>();
        private readonly List<CropDefinition> crops = new List<CropDefinition>();
        private readonly int[] nodeReadyDay = new int[MainNodes + ForestNodes];

        private float seconds, stamina, hp;
        private int merchantExp, heroExp, padUsed, investedToday, soldToday, utilityUpkeep, weaponTier;
        private string weapon = "", armor = "", helmet = "";

        public readonly List<DayRow> Rows = new List<DayRow>();
        public readonly Dictionary<string, long> EarnedByItem = new Dictionary<string, long>(StringComparer.Ordinal);
        public readonly Dictionary<string, int> SoldByItem = new Dictionary<string, int>(StringComparer.Ordinal);
        public int Loans, Deaths, DeepestFloor;
        public string Problem = "";

        public LedgerSystem Ledger { get; }
        public CityFinanceSystem Finance { get; }
        public BuildingSystem Buildings { get; }
        public PassiveIncomeSystem Passive { get; }
        public DailyCycleSystem Daily { get; }
        public CityScoreManager Score { get; }
        public MarketSystem Market { get; }

        public EconomySimulator(Persona persona, Pace speed, int seed, Tuning whatIf = null, int startingGold = 5000)
        {
            who = persona;
            pace = speed;
            tuning = whatIf ?? new Tuning();
            craftToSell = persona.CraftsToSell && !tuning.NoCraftToSell;
            sellClick = Mathf.Max(speed.Click, SellCommandIdCache.DoubleClickWindowSeconds);
            settlementSeed = seed * 7919 + Array.IndexOf(Persona.All, persona) * 101 + Array.IndexOf(Pace.All, speed);
            dice = new System.Random(settlementSeed);

            ResetShared();
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            Ledger = Add<LedgerSystem>();
            store = Add<InventorySystem>();
            Daily = Add<DailyCycleSystem>();
            city = Add<CityBuildingSystem>();
            Finance = Add<CityFinanceSystem>();
            Passive = Add<PassiveIncomeSystem>();
            Buildings = Add<BuildingSystem>();
            Market = Add<MarketSystem>();
            Score = Add<CityScoreManager>();
            SetInstance(typeof(LedgerSystem), Ledger);
            SetInstance(typeof(InventorySystem), store);
            SetInstance(typeof(DailyCycleSystem), Daily);
            SetInstance(typeof(BuildingSystem), Buildings);
            SetInstance(typeof(CityScoreManager), Score);
            recomputeScore = typeof(CityScoreManager).GetMethod("RecomputeCache", Any);

            Ledger.SetStartingGold(startingGold);
            Ledger.Initialize();
            store.Initialize();
            Daily.Initialize();
            season = (SeasonSystem)Field(typeof(DailyCycleSystem), "seasonSystem").GetValue(Daily);
            weather = (WeatherSystem)Field(typeof(DailyCycleSystem), "weatherSystem").GetValue(Daily);
            hosts.Add(season.gameObject);
            hosts.Add(weather.gameObject);
            Field(typeof(WeatherSystem), "randomSeed").SetValue(weather, 1337 + seed * 10007);
            city.Initialize(Ledger, store);
            Field(typeof(PassiveIncomeSystem), "cityBuildingSystem").SetValue(Passive, city);
            Passive.Initialize(Ledger);
            Finance.Initialize(Ledger, city, Daily);
            Finance.SetLoansEnabled(true);
            Market.Initialize(Ledger, store);
            Field(typeof(MarketSystem), "dailyCycle").SetValue(Market, Daily);
            DailySettlementCoordinator.Register(Ledger);

            Add<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            BuildingDataCatalog.EnsureLoaded();
            ItemDatabase.TryGetItem(Ration, out ItemDbEntry ration);
            rationHeals = ration.hpBonus;
            LoadRecipes();
            LoadCrops();
            LoadDungeon();
        }

        // ------------------------------------------------------------------ the day

        public EconomySimulator Run(int days)
        {
            for (int day = 1; day <= days; day++)
            {
                PlayDay(day);
            }

            return this;
        }

        /// <summary>The stress cases start from a place nobody would play himself into on purpose.</summary>
        public void PlayOneDay() => PlayDay(Rows.Count + 1);

        private void PlayDay(int day)
        {
            investedToday = 0;
            soldToday = 0;
            bool idle = dice.NextDouble() < who.IdleDayChance;
            seconds = idle ? 0f : WakingSeconds * pace.PlayedShare;
            stamina = Mathf.Max(125f, HeroProgressionRules.GetMaxStaminaForTotalExp(heroExp));
            hp = MaxHp;
            // Leave time for exploration, dialogue and errands while learning the routes.
            // The intensive control still devotes the full session to production.
            bool emergency = tuning.EmergencyTrading && Finance.HasActiveLoan && !who.SpendsBadly;
            float whole = seconds * (emergency || tuning.Intensive || Ledger.Gold < 500 ? 1f : day <= 7 ? .40f : day <= 30 ? .50f : 1f);

            if (!idle && day == 1)
            {
                // DayGate(2): no shop sells on the first day, so there are no tools and nothing to farm with.
                RunDungeon(whole * .5f);
            }
            else if (!idle)
            {
                if (emergency && who.Fish > 0f)
                {
                    // Keep tools and bait liquid before adding another building or crafting gear.
                    BuyOnce("FishingRod");
                    if (!toolWear.ContainsKey("FishingRod") || Ledger.Gold < ShopPrice(Bait) * 5)
                    {
                        RunDungeon(whole * .35f);
                        SellEverything();
                        BuyOnce("FishingRod");
                    }
                    GoFishing(Mathf.Min(whole * .78f, seconds - pace.Trip - 25));
                    if (craftToSell && seconds > pace.Trip + 20) CraftToSell();
                    SellEverything();
                    CloseDay(day);
                    return;
                }
                if (who.SpendsBadly && day % 4 == 0)
                {
                    BuySomethingPretty();
                }

                bool noTools = who.Farm > 0f && !toolWear.ContainsKey("WateringCan") && Ledger.Gold < ShopPrice("Hoe") + ShopPrice("WateringCan") + 20;
                if (Ledger.Gold < 60 || noTools)
                {
                    // An empty purse buys no seeds and mends no axe. The dungeon asks for nothing, so that is where he goes.
                    RunDungeon(whole * .6f);
                    SellEverything();
                }

                BuyTools();
                Farm(whole * who.Farm, day);
                Gather(whole * who.Gather, day);
                RunDungeon(whole * who.Dungeon);
                GoFishing(whole * who.Fish);
                TendAnimals(day);
                GearUp();
                if (craftToSell && (day > 7 || tuning.Intensive))
                {
                    CraftToSell();
                }

                SellEverything();
                UpgradeWeapon();
                Invest(day);
            }

            if (who.BorrowsWhenBroke && day >= Map.LoanBorrowEligibilityBridge.FirstLoanDay && Ledger.Gold < 150 && !Finance.HasActiveLoan && Finance.TryTakeLoan("STARTER_LOAN"))
            {
                Loans++;
            }

            CloseDay(day);
        }

        private void CloseDay(int day)
        {
            chestsOpened.Clear();
            int active = ActivePlayDayTracker.ActiveIncomeToday;
            WeatherType previousWeather = weather.CurrentWeather;
            Daily.AdvanceDay();
            int index = Daily.TotalDaysElapsed;
            var grown = new Dictionary<WorldFarmTileGrowthData, WorldFarmTileGrowthData>();
            int chance = SeasonalFungusRules.GetInfectionChancePercent(tiles.Any(t => t.Fungus != FungusSeverity.None));
            for (int slot = 0; slot < tiles.Count; slot++)
            {
                Tile tile = tiles[slot];
                // Synthetic plot coordinates remain stable across the whole seeded run.
                bool planted = tile.Growth.state != WorldFarmTileState.Tilled &&
                    tile.Growth.state != WorldFarmTileState.Untilled;
                if (WorldFarmTileFungusRules.MorningTick(ref tile.Fungus, ref tile.InfectionDays, planted,
                    season.CurrentSeason, previousWeather, chance, WorldFarmTileFungusRules.RollFor(index, slot % 10, slot / 10))
                    == WorldFarmTileFungusOutcome.CropKilled)
                {
                    tile.Growth = new WorldFarmTileGrowthData { state = WorldFarmTileState.Tilled };
                    continue;
                }
                // It searches the scene for every tile; tiles in the same state grow the same, so once is enough for all.
                if (!grown.TryGetValue(tile.Growth, out WorldFarmTileGrowthData next))
                {
                    next = tile.Growth;
                    WorldFarmTileGrowthBridge.AdvanceDay(ref next, index, Daily);
                    grown[tile.Growth] = next;
                }

                tile.Growth = next;
            }

            if (utilityUpkeep > 0)
            {
                Ledger.TryRecordExpense("UtilityMaintenance", utilityUpkeep);   // refused, not owed: UtilitiesDayAdvanceBridge
            }

            recomputeScore.Invoke(Score, null);
            // Loan sabotage draws from Unity's global RNG. Isolate it from other runs
            // without consuming the persona's action stream or changing the live game.
            var previousRandom = UnityEngine.Random.state;
            try
            {
                UnityEngine.Random.InitState(settlementSeed * 397 ^ index);
                DailySettlementCoordinator.Settle(index, Passive, Buildings, Finance);
            }
            finally
            {
                UnityEngine.Random.state = previousRandom;
            }
            ClosedDayTotals.Resolve(index, out int earned, out int spent, out _);
            merchantExp += MerchantExpRules.SleepExpPerDay;

            Rows.Add(new DayRow
            {
                Day = day,
                Gold = Ledger.Gold,
                Active = active,
                Passive = earned - active,
                Spent = spent,
                Invested = investedToday,
                MerchantLevel = MerchantLevel(),
                HeroLevel = HeroLevel(),
                Buildings = Buildings.GetPlacedBuildings().Count,
                Tiles = tiles.Count,
                Overdue = Finance.DelinquentDays,
                Debt = Finance.OutstandingLoanDebt + Finance.UnpaidMaintenanceDebt,
                SecondsLeft = seconds
            });
        }

        // ------------------------------------------------------------------ farm

        private void BuyTools()
        {
            if (who.Farm > 0f)
            {
                BuyOnce("Hoe");
                BuyOnce("WateringCan");
            }

            if (who.Gather > 0f)
            {
                BuyOnce("Axe");
                BuyOnce("Shovel");
            }

            if (who.Fish > 0f)
            {
                BuyOnce("FishingRod");
            }
        }

        private void BuyOnce(string tool)
        {
            if (!toolWear.ContainsKey(tool) && Pay("NpcShop_" + tool, ShopPrice(tool)))
            {
                toolWear[tool] = 0;
                seconds -= pace.Click;
            }
        }

        private bool UseTool(string tool)
        {
            if (!toolWear.TryGetValue(tool, out int worn))
            {
                return false;
            }

            if (worn >= EquipmentDurabilityRules.GetMaxDurability(tool))
            {
                if (!Pay("equipment_repair", DurabilityRepairV12Rules.GetRepairGoldCost(tool, 0)))
                {
                    return false;
                }

                worn = 0;
            }

            toolWear[tool] = worn + 1;
            return true;
        }

        private bool FarmStep(ref float budget, float extra = 0f)
        {
            float cost = pace.FarmAction + extra + RestNeeded(1f);
            if (budget < cost || seconds < cost)
            {
                return false;
            }

            Tire(1f);
            Spend(ref budget, cost);
            return true;
        }

        private void Farm(float budget, int day)
        {
            if (budget <= 0f || !toolWear.ContainsKey("Hoe") || !toolWear.ContainsKey("WateringCan"))
            {
                return;
            }

            Spend(ref budget, pace.Trip * .6f);                                // out of bed, tools and seeds in hand
            foreach (Tile tile in tiles)
            {
                if (tile.Growth.state == WorldFarmTileState.Ready && FarmStep(ref budget))
                {
                    Put(tile.Crop.HarvestItemId, SeasonalFungusRules.ScaleYield(tile.Crop.YieldCount, tile.Fungus));
                    tile.Fungus = FungusSeverity.None;
                    tile.InfectionDays = 0;
                    tile.Growth = new WorldFarmTileGrowthData { state = WorldFarmTileState.Tilled };
                }
            }

            int target = Mathf.RoundToInt(Mathf.Min(pace.MaxTiles, pace.FirstTiles + pace.TilesPerDay * (day - 2)) * who.TileFactor);
            if (!tuning.Intensive)
            {
                // A small livestock holding plants a starter block before expanding the pens.
                if (who.KeepsAnimals) target = Mathf.Max(6, target);
                target = Mathf.Min(target, day <= 7 ? 8 : day <= 30 ? 13 : 32);
            }
            while (tiles.Count < target && UseTool("Hoe") && FarmStep(ref budget))
            {
                tiles.Add(new Tile { Growth = new WorldFarmTileGrowthData { state = WorldFarmTileState.Tilled } });
                Put(WorldFarmTileRules.ClayItemId, WorldFarmTileRules.TillClayYield);
            }

            // A seed is watered once by hand even in the rain; after that the rain does it.
            bool rain = SeasonalWateringRules.WeatherAutoWaters(weather.CurrentWeather);
            float refill = pace.RefillCan / WateringCanChargeRuntime.MaxCharge;
            foreach (Tile tile in tiles)
            {
                bool thirsty = tile.Growth.state == WorldFarmTileState.Seeded
                    || (tile.Growth.state == WorldFarmTileState.Growing && !rain);
                if (thirsty)
                {
                    Water(tile, ref budget, refill);
                }
            }

            var planted = new Dictionary<string, int>();
            foreach (Tile tile in tiles)
            {
                if (tile.Growth.state != WorldFarmTileState.Tilled)
                {
                    continue;
                }

                if (budget < 2f * pace.FarmAction + refill + pace.Click || !ChooseCrop(planted, out CropDefinition crop)
                    || !Pay("NpcShop_" + crop.SeedItemId, ShopPrice(crop.SeedItemId))
                    || !FarmStep(ref budget, pace.Click))
                {
                    return;
                }

                tile.Crop = crop;
                tile.Growth = WorldFarmTileGrowthData.ResetForNewCrop(crop.GrowDays, crop.CropId);
                planted.TryGetValue(crop.HarvestItemId, out int n);
                planted[crop.HarvestItemId] = n + crop.YieldCount;
                Water(tile, ref budget, refill);
            }
        }

        private void Water(Tile tile, ref float budget, float refill)
        {
            if (budget > pace.FarmAction + refill && UseTool("WateringCan") && FarmStep(ref budget, refill))
            {
                WorldFarmTileGrowthBridge.ApplyManualWater(ref tile.Growth);
            }
        }

        private bool ChooseCrop(Dictionary<string, int> planted, out CropDefinition best)
        {
            best = default;
            List<CropDefinition> open = crops.Where(c => !SeasonalCropPlantingRules.TryGetDenialMessage(
                c.CropId, c.SeasonSpec, season.CurrentSeason, weather.CurrentWeather, c.CropId, out _)).ToList();
            if (who.Crops == CropHabit.Random)
            {
                best = open[dice.Next(open.Count)];
                return true;
            }

            double top = 0;
            foreach (CropDefinition crop in open)
            {
                planted.TryGetValue(crop.HarvestItemId, out int today);
                int growing = tiles.Count(t => t.Crop.HarvestItemId == crop.HarvestItemId
                    && WorldFarmTileRules.HasCrop(t.Growth.state)) * crop.YieldCount;
                double q = MarketDemandState.GetQ(crop.HarvestItemId) * Math.Pow(MarketPriceRules.DailyQDecay, crop.GrowDays)
                    + today + (growing - today) * .5;
                double value = (Worth(crop.HarvestItemId, crop.YieldCount, q) - ShopPrice(crop.SeedItemId))
                    / (2.0 + crop.GrowDays);
                if (who.Crops == CropHabit.Mixed)
                {
                    value /= 1.0 + today / 12.0;
                }

                if (value > top)
                {
                    top = value;
                    best = crop;
                }
            }

            return top > 0;
        }

        private double Worth(string item, int qty, double q)
        {
            double worth = Quote(item, qty, q);
            if (craftToSell)
            {
                foreach (Recipe r in recipes)
                {
                    if (r.Inputs.Length == 1 && r.Inputs[0].Key == item)
                    {
                        double portions = qty / (double)r.Inputs[0].Value;
                        worth = Math.Max(worth, portions * Quote(r.Output, 1, MarketDemandState.GetQ(r.Output) * .7 + q / r.Inputs[0].Value));
                    }
                }
            }

            return worth;
        }

        // ------------------------------------------------------------------ gather, fish, animals

        private void Gather(float budget, int day)
        {
            if (budget < pace.Trip || !toolWear.ContainsKey("Axe"))
            {
                return;
            }

            Spend(ref budget, pace.Trip);
            for (int i = 0; i < MainNodes + ForestNodes; i++)
            {
                FarmGatherKind kind = i < MainNodes ? FarmGatherRuntimeSpawner.ResolveKind("Main", i)
                    : FarmGatherRuntimeSpawner.ResolveKind("ForestZone", i - MainNodes);
                FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
                float cost = pace.FarmAction * PressesPerNode + 1.6f;
                if (day < nodeReadyDay[i] || kind == FarmGatherKind.GrassBush || budget < cost)
                {
                    continue;
                }

                int presses = 0;
                while (presses < PressesPerNode && UseTool(spec.RequiredToolId))
                {
                    presses++;
                }

                Spend(ref budget, cost);
                Put(spec.OutputItemId, spec.OutputQuantity * presses);
                nodeReadyDay[i] = day + spec.RespawnDays;
            }
        }

        private const int MainNodes = 11, ForestNodes = 18;
        private const int PressesPerNode = 3;
        private const string Bait = "NolandBaitBasic";

        internal static bool TryLandFish(System.Random rng, float remaining, float cycle, float chance, out float elapsed)
        {
            elapsed = 0f;
            if (cycle <= 0f) return false;
            while (remaining - elapsed >= cycle)
            {
                elapsed += cycle;
                if (rng.NextDouble() < chance) return true;
            }
            return false;
        }

        private void GoFishing(float budget)
        {
            if (budget < pace.Trip * 2f + pace.FishCycle || !toolWear.ContainsKey("FishingRod"))
            {
                return;
            }

            Spend(ref budget, pace.Trip * 2f);
            int bait = ShopPrice(Bait);
            while (budget >= pace.FishCycle && seconds >= pace.FishCycle && Ledger.Gold >= bait && UseTool("FishingRod") && Pay("NpcShop_" + Bait, bait))
            {
                // One bait, one cast. A miss costs time and not the bait: the line stays out until something is caught.
                bool caught = TryLandFish(dice, Mathf.Min(seconds, budget), pace.FishCycle, pace.FishSuccess, out float elapsed);
                Spend(ref budget, elapsed);
                if (!caught) break;

                // FishingRandomEvent first, then FishingSystem.RollFishItemId; night is 20:00-24:00 of the waking day.
                double odd = dice.NextDouble(), roll = dice.NextDouble();
                double legendary = .02 + (dice.NextDouble() < 4.0 / 18.0 ? 2.0 / 30.0 : 0.0);
                Put(odd < .10 ? "shell" : odd < .15 ? "starfish"
                    : roll < .12 ? "CatchFishRare" : roll < .18 ? "SalmonMeat" : roll < .18 + legendary ? "CatchFishLegendary" : "CatchFishCommon", 1);
            }
        }

        private void TendAnimals(int day)
        {
            foreach (Animal a in animals)
            {
                if (!Pay("NpcShop_" + a.Feed, ShopPrice(a.Feed)))
                {
                    a.Progress = 0;
                    continue;
                }

                seconds -= pace.FarmAction * 2f;
                if (++a.Progress > a.Days)
                {
                    Put(a.Product, 1);
                    a.Progress = 1;
                }
            }

            // Bees pay back soonest of the four (800 gold, honey at 50 a day), four to a pen.
            const string bee = "AN001";
            if (who.KeepsAnimals && day >= 10 && day % 10 == 0 && animals.Count < 8 && Ledger.Gold > 6500
                && ItemDatabase.TryGetAnimalDefinition(bee, out AnimalFarmDefJson def) && BuyBuilding("AF001", false))
            {
                for (int i = 0; i < 4 && Pay("NpcShop_" + bee, ShopPrice(bee)); i++)
                {
                    investedToday += ShopPrice(bee);
                    animals.Add(new Animal { Product = def.productItemId, Feed = def.feedItemId, Days = ItemDatabase.GetAnimalProductionGameDays(def) });
                }
            }
        }

        // ------------------------------------------------------------------ dungeon

        private void RunDungeon(float budget)
        {
            while (budget > pace.Trip * 2f + 30f && hp > MaxHp * .35f)
            {
                Spend(ref budget, pace.Trip * 2f);
                var haul = new Dictionary<string, int>();
                bool fought = false;
                for (int floor = 1; floors.ContainsKey(floor); floor++)
                {
                    Fight(floor, out float time, out float hurt, out int swings);
                    time += 6f + RestNeeded(swings);                            // picking up, and the walk to the stairs
                    int wear = weapon == "" ? 0 : swings * EquipmentDurabilityCombatWearRules.GetWeaponAttackWear();
                    toolWear.TryGetValue("weapon", out int worn);
                    int bill = ((worn + wear) / EquipmentDurabilityRules.DefaultMaxDurability) * RepairCost(weaponTier);
                    if (bill > Ledger.Gold) break;
                    int meals = Mathf.Max(0, Mathf.CeilToInt((hurt * 1.2f + 12f - hp) / Mathf.Max(1, rationHeals)));
                    if (time + meals > budget || meals > Have(Ration)) break;
                    // Eat between groups, only once the floor fits the budget.
                    while (meals-- > 0)
                    {
                        bag[Ration]--;
                        hp += rationHeals;
                        time += 1f;
                    }

                    if (time > budget || hurt > hp - 12f)
                    {
                        break;
                    }

                    fought = true;
                    Tire(swings);
                    Spend(ref budget, time);
                    hp = Mathf.Min(MaxHp, hp - hurt * (float)(.75 + dice.NextDouble() * .6));         // the average fight, give or take
                    if (hp <= 0f)
                    {
                        Deaths++;
                        Pay("DeathPenalty", DeathPenaltyHandler.CalculateDeathPenalty(Ledger.Gold, false));
                        foreach (string id in haul.Keys.ToList())
                        {
                            haul[id] -= haul[id] / 2;                           // half of what was found stays behind
                        }

                        break;
                    }

                    DeepestFloor = Mathf.Max(DeepestFloor, floor);
                    WearWeapon(wear);
                    Loot(floor, haul);
                }

                foreach (KeyValuePair<string, int> got in haul)
                {
                    Put(got.Key, got.Value);
                }

                if (!fought)
                {
                    return;
                }
            }
        }

        /// <summary>
        /// One floor, with the prefab cooldown and a shared contact window per group.
        /// </summary>
        private void Fight(int floor, out float time, out float hurt, out int swings)
        {
            time = 0f;
            hurt = 0f;
            swings = 0;
            var merchant = HeroProgressionDataCatalog.HeroRoster.heroes.First(h => h.id == MerchantHero);
            float attack = BareAttack + HeroStatsAndRingsRules.AttackExtra(merchant, merchant, HeroLevel())
                + EquipmentUpgradeRules.ComputeAttackBonus(ItemAttack(weapon), weaponTier);
            float bitten = EquipmentDefenseDamageBridge.ReduceDamage(1f, ItemDefense(armor) + ItemDefense(helmet));
            foreach (Monster m in floors[floor])
            {
                int hits = Mathf.CeilToInt(m.Hp / attack);
                float each = hits / Mathf.Min(2.5f, pace.SwingsPerSecond);
                time += m.Count * (pace.Approach + each) / pace.HitsPerSwing;
                swings += Mathf.CeilToInt(m.Count * hits / pace.HitsPerSwing);
                // Simultaneous contacts share the player recovery window. A kill before wind-up prevents a bite.
                float exposure = Mathf.Max(0f, each - SimpleEnemy.ContactDelay(m.Bite));
                float attacks = Mathf.Ceil(exposure / Mathf.Max(FantasyMerchant.Player.PlayerStats.MonsterHitInterval, m.Cooldown));
                hurt += Mathf.Ceil(m.Count / pace.HitsPerSwing) * m.Bite * bitten * Mathf.Min(1f, pace.Bitten) * attacks;
            }

            // Its boss stands alone, so a swing never hits more than one, and it takes a moment to step out of its rift.
            if (DungeonFloorBosses.For(floor) is { } boss)
            {
                int hits = Mathf.CeilToInt(boss.Hp / attack);
                float each = hits / Mathf.Min(2.5f, pace.SwingsPerSecond);
                time += World.WorldEntrance.Seconds + pace.Approach + each;
                swings += hits;
                hurt += boss.Attack * bitten * Mathf.Min(1f, pace.Bitten) * Mathf.Ceil(Mathf.Max(0f, each - SimpleEnemy.ContactDelay(boss.Attack)) / Mathf.Max(FantasyMerchant.Player.PlayerStats.MonsterHitInterval, boss.Cooldown));
            }
        }

        /// <summary>One floor in the given gear: seconds, HP lost, and what the drops are worth raw. For the floor table.</summary>
        public void Weigh(int floor, string weaponId, int tier, string armorId, string helmetId, out float time, out float hurt, out double loot)
        {
            weapon = weaponId;
            weaponTier = tier;
            armor = armorId;
            helmet = helmetId;
            Fight(floor, out time, out hurt, out _);
            loot = floors[floor].Sum(m => drops[floor].Where(d => d.Type == m.Type)
                .Sum(d => (double)m.Count * d.Rate * (d.Min + d.Max) / 2.0 * BasePrice(d.Item)))
                + (DungeonFloorBosses.For(floor)?.Drops.Sum(d => (double)d.Chance * d.Amount * BasePrice(d.ItemId)) ?? 0.0);
        }

        private void Loot(int floor, Dictionary<string, int> haul)
        {
            foreach (Monster m in floors[floor])
            {
                heroExp += HeroExpDungeonKillRules.ResolveKillExp(m.Type, false) * m.Count;
                foreach (Drop d in drops[floor].Where(d => d.Type == m.Type))
                {
                    for (int i = 0; i < m.Count; i++)
                    {
                        if (dice.NextDouble() <= d.Rate)
                        {
                            haul.TryGetValue(d.Item, out int had);
                            haul[d.Item] = had + dice.Next(d.Min, d.Max + 1);
                        }
                    }
                }
            }

            if (DungeonFloorBosses.For(floor) is { } boss)
            {
                heroExp += HeroExpDungeonKillRules.ResolveKillExp(boss.Id, false);
                foreach (DungeonFloorBoss.Drop d in boss.Drops.Where(d => dice.NextDouble() <= d.Chance))
                {
                    haul.TryGetValue(d.ItemId, out int had);
                    haul[d.ItemId] = had + d.Amount;
                }
            }

            heroExp += HeroExpDungeonKillRules.GetFloorClearBonus(floor);
            if (!chestsOpened.Add(floor))
            {
                return;
            }

            List<float> weights = drops[floor].ConvertAll(d => d.Rate);
            int finds = DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.TreasureChest) * DungeonFloorDataCatalog.Load(floor).ChestRolls;
            for (int i = 0; i < finds; i++)
            {
                Drop d = drops[floor][DungeonChestRules.Pick(weights, (float)dice.NextDouble())];
                haul.TryGetValue(d.Item, out int had);
                haul[d.Item] = had + dice.Next(d.Min, d.Max + 1);
            }
        }

        private void WearWeapon(int swings)
        {
            if (weapon == "")
            {
                return;
            }

            toolWear.TryGetValue("weapon", out int worn);
            for (worn += swings; worn >= 100; worn -= 100)
            {
                Pay("equipment_repair", RepairCost(weaponTier));
            }

            toolWear["weapon"] = worn;
        }

        private void GearUp()
        {
            if (who.Dungeon <= 0f)
            {
                return;
            }

            foreach (string id in new[] { "WP-MC03", "WP-MC02", "WP-MC01" })
            {
                if (ItemAttack(id) > ItemAttack(weapon) && Make(id))
                {
                    weapon = id;
                    toolWear["weapon"] = 0;
                    weaponTier = 0;
                }
            }

            foreach (string id in new[] { "AR-MC03", "AR-MC02" })
            {
                if (ItemDefense(id) > ItemDefense(armor) && Make(id))
                {
                    armor = id;
                }
            }

            if (helmet == "" && Make("AR-MC01"))
            {
                helmet = "AR-MC01";
            }

            while (Have(Ration) < Rations && Make(Ration))
            {
                Put(Ration, 1);
            }
        }

        private void UpgradeWeapon()
        {
            // Up to +5 never fails. Past it the gold goes on a coin toss, and nobody here is that kind of player.
            while (who.UpgradesGear && weapon != "" && weaponTier < 5)
            {
                int cost = EquipmentUpgradeRules.GetUpgradeCostGold(weapon, weaponTier);
                if (Ledger.Gold - who.Reserve < cost * 2 || !Pay("equipment_upgrade", cost))
                {
                    return;
                }

                investedToday += cost;
                weaponTier++;
            }
        }

        private bool Make(string output)
        {
            Recipe r = recipes.FirstOrDefault(x => x.Output == output);
            if (r == null || !CanMake(r))
            {
                return false;
            }

            Consume(r);
            return true;
        }

        /// <summary>Salt and the like are in the shop, so a recipe never waits for them.</summary>
        private bool CanMake(Recipe r)
        {
            int toBuy = 0;
            foreach (KeyValuePair<string, int> i in r.Inputs)
            {
                int missing = i.Value - Have(i.Key);
                int price = ShopPrice(i.Key);
                if (missing > 0 && price <= 0)
                {
                    return false;
                }

                toBuy += Mathf.Max(0, missing) * price;
            }

            return toBuy <= Ledger.Gold && r.Inputs.Any(i => Have(i.Key) >= i.Value);
        }

        private void Consume(Recipe r)
        {
            foreach (KeyValuePair<string, int> i in r.Inputs)
            {
                int missing = Mathf.Max(0, i.Value - Have(i.Key));
                if (missing > 0)
                {
                    Pay("NpcShop_" + i.Key, missing * ShopPrice(i.Key));
                    Put(i.Key, missing);
                    seconds -= missing * pace.Click;
                }

                bag[i.Key] -= i.Value;
            }

            seconds -= pace.CraftClick;
        }

        // ------------------------------------------------------------------ craft and sell

        /// <summary>Makes whatever sells for more than what goes into it, the best first, while day and demand last.</summary>
        private void CraftToSell()
        {
            while (seconds > pace.Trip + pace.CraftClick + sellClick)
            {
                Recipe pick = null;
                double top = 0;
                foreach (Recipe r in recipes)
                {
                    if (!CanMake(r))
                    {
                        continue;
                    }

                    double made = Quote(r.Output, r.Qty, MarketDemandState.GetQ(r.Output) + Have(r.Output));
                    double raw = r.Inputs.Sum(i => Have(i.Key) < i.Value
                        ? i.Value * (double)ShopPrice(i.Key)
                        : Quote(i.Key, i.Value, MarketDemandState.GetQ(i.Key) + Math.Max(0, Have(i.Key) - i.Value)));
                    double gain = (made - raw) / (pace.CraftClick + sellClick * r.Qty);
                    if (made > raw * 1.05 && gain > top)
                    {
                        top = gain;
                        pick = r;
                    }
                }

                if (pick == null)
                {
                    return;
                }

                Consume(pick);
                Put(pick.Output, pick.Qty);
            }
        }

        private void SellEverything()
        {
            if (seconds <= pace.Trip) return;
            seconds -= pace.Trip;
            bool gearing = who.Dungeon > 0f && (weapon != "WP-MC03" || armor != "AR-MC03" || helmet == "");
            foreach (string id in bag.Keys.OrderByDescending(BasePrice).ToList())
            {
                int keep = gearing && (id == "WoodLog" || id == "IronOre" || id == "SilverOre" || id == "Crystal") ? 3
                    : id == Ration && who.Dungeon > 0f ? Rations : 0;
                while (Have(id) > keep && seconds > sellClick && SellOne(id))
                {
                    seconds -= sellClick;
                }
            }
        }

        private bool SellOne(string id)
        {
            int gold = (int)Market.QuoteSellTotal(id, 1, BasePrice(id), MarketSellChannel.NpcShop);
            if (gold <= 0)
            {
                return false;
            }

            bag[id]--;
            Ledger.RecordIncome("NpcShopHeroBagSell", gold);
            MarketDemandState.AddSold(id, 1);
            merchantExp += MerchantExpRules.GetExpForSale(soldToday, gold);
            soldToday += gold;
            EarnedByItem.TryGetValue(id, out long sum);
            EarnedByItem[id] = sum + gold;
            SoldByItem.TryGetValue(id, out int n);
            SoldByItem[id] = n + 1;
            return true;
        }

        // ------------------------------------------------------------------ city

        private static int ShopPrice(string id) =>
            FantasyMerchant.Hero.HeroStatsAndRingsRules.ShopPrice(ItemDatabase.GetNpcBuyPrice(id), "HR000");

        private void Invest(int day)
        {
            if (day < 5 || (Finance.HasActiveLoan && !who.SpendsBadly) || (!tuning.Intensive && day >= 8 && day <= 30 && day % 2 == 0))
            {
                return;                                                        // plan §24.5: the first building is day 5
            }

            float purse = (Ledger.Gold - who.Reserve) * who.InvestShare;
            if (who.BuysUtilities && utilityUpkeep == 0 && purse > SmallUtilities * 1.4f && Buildings.GetPlacedBuildings().Count >= 6
                && Pay("UtilityBlueprint_All", SmallUtilities))
            {
                investedToday += SmallUtilities;
                purse -= SmallUtilities;
                utilityUpkeep = SmallUtilityUpkeep;
                new List<string> { "UT001", "UT002", "UT003", "UT004" }.ForEach(PlaceForFree);
            }

            int placements = tuning.Intensive ? 12 : 1;
            for (int i = 0; i < placements && seconds >= pace.Trip + pace.Click + 8f && Buildings.GetPlacedBuildings().Count < tuning.MostBuildings; i++)
            {
                BuildingEntryJson best = null;
                float top = 0f;
                float full = padUsed / (PadCells * PadUse);
                foreach (BuildingEntryJson b in BuildingDataCatalog.Database.buildings)
                {
                    // Before building another low-sentiment shop, keep room for waste services.
                    bool restoreMood = !who.SpendsBadly && Score.GetLastSentimentScore() < 12f;
                    if (restoreMood && b.sentiment < 20) continue;
                    int copies = Buildings.GetCountForBuildingId(b.id);
                    float marginal = (copies + 1) * FantasyMerchant.City.PassiveIncomeSystem.LocalDemand(copies + 1)
                        - copies * FantasyMerchant.City.PassiveIncomeSystem.LocalDemand(copies);
                    float net = b.incomePerDay * .9f * marginal - b.opexPerDay;
                    int area = Mathf.Max(1, b.gridW * b.gridH);
                    if (b.npcBuyPrice <= 0 || b.npcBuyPrice > purse || net <= 0f || padUsed + area > PadCells * PadUse
                        || !HeroBuildingUnlockBridge.MeetsDualGate(b, MerchantLevel(), HeroLevel()))
                    {
                        continue;
                    }

                    // As the pad fills up, what a square earns starts to matter more than what a coin earns.
                    float value = Mathf.Lerp(net / b.npcBuyPrice * 100f, net / area, full);
                    if (value > top)
                    {
                        top = value;
                        best = b;
                    }
                }

                if (best == null || !BuyBuilding(best.id, true))
                {
                    return;
                }

                seconds -= pace.Trip + pace.Click; // shop to build site, then place
                purse -= best.npcBuyPrice;
            }
        }

        public bool BuyBuilding(string id, bool onPad = true)
        {
            BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson def);
            if (Score.BlocksNewBuildingPurchases() || !Pay("NpcBuildingBuy", def.npcBuyPrice))
            {
                return false;
            }

            store.AddItem(id, 1);
            if (!Buildings.TryPlaceFromInventory(id))                          // with a position it also leaves a marker in the scene
            {
                Problem += "could not place " + id + ". ";
                return false;
            }

            investedToday += def.npcBuyPrice;
            padUsed += onPad ? def.gridW * def.gridH : 0;
            seconds -= 8f;
            recomputeScore.Invoke(Score, null);
            return true;
        }

        /// <summary>Puts a building on the map as a save would, past the shop and its blueprints.</summary>
        public void PlaceForFree(string id)
        {
            var placed = (List<BuildingSystem.PlacedBuilding>)Field(typeof(BuildingSystem), "placed").GetValue(Buildings);
            placed.Add(new BuildingSystem.PlacedBuilding { instanceGuid = Guid.NewGuid().ToString("N"), buildingId = id });
            recomputeScore.Invoke(Score, null);
        }

        private void BuySomethingPretty()
        {
            List<BuildingEntryJson> shop = BuildingDataCatalog.Database.buildings.Where(b => b.npcBuyPrice > 0 && b.npcBuyPrice <= Ledger.Gold
                && b.category != "Livestock" && HeroBuildingUnlockBridge.MeetsDualGate(b, MerchantLevel(), HeroLevel())).ToList();
            if (shop.Count > 0)
            {
                BuyBuilding(shop[dice.Next(shop.Count)].id, true);
            }
        }

        // ------------------------------------------------------------------ small things

        private bool Pay(string source, int gold) => gold >= 0 && Ledger.Gold >= gold && Ledger.TryRecordExpense(source, gold);

        /// <summary>Sitting gives 15 stamina every 5 seconds (HeroProgressionData), so what the bar lacks costs time.</summary>
        private float RestNeeded(float actions) => Mathf.Max(0f, actions - stamina) / 15f * 5f;

        private void Tire(float actions) => stamina = Mathf.Max(0f, stamina - actions);

        private void Spend(ref float budget, float time)
        {
            budget -= time;
            seconds -= time;
        }

        private int MerchantLevel() => MerchantProgressionRules.GetLevelFromTotalExp(merchantExp);
        private int HeroLevel() => HeroProgressionRules.GetLevelFromTotalExp(heroExp);
        private int Have(string id) => bag.TryGetValue(id, out int n) ? n : 0;
        private void Put(string id, int qty) => bag[id] = Have(id) + qty;

        private static int RepairCost(int tier)
        {
            int[] costs = HeroProgressionDataCatalog.DurabilityRepair.repairCostByUpgradeLevel;
            return costs[Mathf.Clamp(tier, 0, costs.Length - 1)];
        }

        private double Quote(string id, int qty, double q)
        {
            return MarketPriceRules.QuoteTotal(BasePrice(id), qty, q, 1.0, 1.0, 1.0,
                MarketChannelRules.Multiplier(MarketSellChannel.NpcShop), MarketPriceRules.ResolveShopBuyBackCap(id));
        }

        private int BasePrice(string id)
        {
            return tuning.Price.TryGetValue(id, out int tried) ? tried : !ItemDatabase.TryGetItem(id, out ItemDbEntry e) ? 0 : e.sellPrice > 0 ? e.sellPrice : Mathf.Max(0, e.npcBuyPrice);
        }

        private static int ItemAttack(string id) => WeaponCraftByHeroCatalog.TryGetItem(id, out WeaponCraftByHeroItemJson i) ? i.attackBonus : 0;
        private static int ItemDefense(string id) => WeaponCraftByHeroCatalog.TryGetItem(id, out WeaponCraftByHeroItemJson i) ? i.defenseBonus : 0;

        // ------------------------------------------------------------------ the game's tables

        private void LoadCrops()
        {
            // All of CropData but MagicFruit, whose seed is a boss heart.
            foreach (string id in new[] { "Grass", "Cucumber", "Tomato", "RedBean", "Catnip", "Grape", "Chili", "BellPepper", "Lettuce", "Apple" })
            {
                if (!CropCatalog.TryGetByCropId(id, out CropDefinition crop))
                {
                    throw new InvalidOperationException("No crop " + id);
                }

                crops.Add(crop);
            }
        }

        private void LoadRecipes()
        {
            foreach (string id in FoodCraftRecipeLookupBridge.GetAllRecipeIds())
            {
                FoodCraftRecipeLookupBridge.TryGetRecipe(id, out FoodCraftRecipeJson r);
                AddRecipe(r.outputItemId, r.outputQty, r.inputs.Select(i => new KeyValuePair<string, int>(i.itemId, i.qty)));
            }

            foreach (string id in WeaponCraftByHeroCatalog.GetRecipeIds())
            {
                WeaponCraftByHeroCatalog.TryGetRecipe(id, out WeaponCraftByHeroRecipeJson r);
                if (WeaponCraftByHeroRules.CanHeroEquip(r.outputItemId, MerchantHero))
                {
                    AddRecipe(r.outputItemId, r.outputQty, r.inputs.Select(i => new KeyValuePair<string, int>(i.itemId, i.qty)));
                }
            }
        }

        private void AddRecipe(string output, int qty, IEnumerable<KeyValuePair<string, int>> inputs)
        {
            KeyValuePair<string, int>[] needs = tuning.Recipe.TryGetValue(output.Trim(), out KeyValuePair<string, int> tried)
                ? new[] { tried }
                : inputs.ToArray();
            recipes.Add(new Recipe { Output = output.Trim(), Qty = Mathf.Max(1, qty), Inputs = needs });
        }

        private void LoadDungeon()
        {
            foreach (string[] c in Csv("Data/DungeonFloors"))
            {
                int floor = int.Parse(c[0]);
                SimpleEnemy enemy = Resources.Load<GameObject>("Prefabs/Enemies/" + c[1]).GetComponent<SimpleEnemy>();
                if (!floors.ContainsKey(floor))
                {
                    floors[floor] = new List<Monster>();
                    drops[floor] = new List<Drop>();
                }

                floors[floor].Add(new Monster
                {
                    Type = c[5],
                    Count = int.Parse(c[2]),
                    Hp = Mathf.RoundToInt((float)Field(typeof(SimpleEnemy), "baseHp").GetValue(enemy)),
                    Cooldown = (float)Field(typeof(SimpleEnemy), "attackCooldown").GetValue(enemy),
                    Bite = (int)Field(typeof(SimpleEnemy), "attackDamage").GetValue(enemy)
                });
            }

            foreach (string[] c in Csv("Data/DungeonItemDropTable"))
            {
                drops[int.Parse(c[0])].Add(new Drop
                {
                    Item = c[1],
                    Min = int.Parse(c[2]),
                    Max = int.Parse(c[3]),
                    Rate = float.Parse(c[4], CultureInfo.InvariantCulture),
                    Type = c[5]
                });
            }
        }

        private static IEnumerable<string[]> Csv(string path)
        {
            return Resources.Load<TextAsset>(path).text.Split('\n').Skip(1).Select(l => l.Trim())
                .Where(l => l != "" && l[0] != '#').Select(l => l.Split(',').Select(x => x.Trim()).ToArray());
        }

        // ------------------------------------------------------------------ hosts

        private T Add<T>() where T : Component
        {
            var go = new GameObject("__Sim_" + typeof(T).Name);
            hosts.Add(go);
            return go.AddComponent<T>();
        }

        private static FieldInfo Field(Type type, string name)
        {
            return type.GetField(name, Any) ?? throw new MissingFieldException(type.Name, name);
        }

        private static void SetInstance(Type type, object value)
        {
            type.GetProperty("Instance", Any)?.GetSetMethod(true)?.Invoke(null, new[] { value });
        }

        private static void ResetShared()
        {
            foreach (Type type in Singletons)
            {
                foreach (Object stray in Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    Object.DestroyImmediate(((Component)stray).gameObject);
                }

                SetInstance(type, null);
            }

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            MarketDemandState.ResetForTests();
            MerchantExpSaleBridge.ResetForNewDay();
            LedgerOperatingIncomeTracker.ResetForNewDay();
            ClosedDayTotals.Clear();
        }

        public void Dispose()
        {
            foreach (GameObject go in hosts)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            ResetShared();
        }
    }
}
