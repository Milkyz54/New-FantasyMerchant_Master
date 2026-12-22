using System.Collections.Generic;

namespace FantasyMerchant.Tests.Editor.Simulation
{
    /// <summary>
    /// How fast and how long somebody plays. These are the guesses of the simulation, kept in one place: everything
    /// that is not here or in <see cref="Persona"/> comes out of the game. Where the owner's own playtest showed a
    /// number (walking home, slimes per swing) that number is used.
    /// </summary>
    public sealed class Pace
    {
        public string Name;
        public float PlayedShare;      // of the 900 waking seconds
        public float FarmAction;       // seconds per till / plant / water / harvest, the step to the next tile included
        public float RefillCan;        // seconds to the well and back, every WateringCanChargeRuntime.MaxCharge tiles
        public float Click;            // one Sell or Buy click; the shop moves one piece per click
        public float CraftClick;
        public float SwingsPerSecond;
        public float HitsPerSwing;     // a swing hits everything in reach; the owner's log shows 2
        public float Approach;         // seconds to the next monster
        public float Bitten;           // 1 = as often as the owner was on 2026-12-20; a good player steps away
        public float FishCycle;
        public float FishSuccess;
        public float Trip;             // one way, home to dungeon or shop; the owner's log shows 15-20
        public int FirstTiles;
        public float TilesPerDay;
        public int MaxTiles;

        public static readonly Pace Casual = new Pace
        {
            Name = "Casual", PlayedShare = .45f, FarmAction = 1.6f, RefillCan = 8f, Click = .5f, CraftClick = .9f,
            SwingsPerSecond = 2.2f, HitsPerSwing = 1.3f, Approach = 1.6f, Bitten = 1.1f, FishCycle = 7f, FishSuccess = .7f, Trip = 26f,
            FirstTiles = 6, TilesPerDay = 1f, MaxTiles = 24
        };

        public static readonly Pace Normal = new Pace
        {
            Name = "Normal", PlayedShare = .70f, FarmAction = 1.1f, RefillCan = 6f, Click = .35f, CraftClick = .6f,
            SwingsPerSecond = 3f, HitsPerSwing = 1.6f, Approach = 1.1f, Bitten = .9f, FishCycle = 5.5f, FishSuccess = .85f, Trip = 20f,
            FirstTiles = 8, TilesPerDay = 2f, MaxTiles = 48
        };

        public static readonly Pace Skilled = new Pace
        {
            Name = "Skilled", PlayedShare = .92f, FarmAction = .7f, RefillCan = 4.5f, Click = .22f, CraftClick = .4f,
            SwingsPerSecond = 4f, HitsPerSwing = 2f, Approach = .8f, Bitten = .5f, FishCycle = 4.5f, FishSuccess = .95f, Trip = 16f,
            FirstTiles = 15, TilesPerDay = 4f, MaxTiles = 110
        };

        public static readonly Pace[] All = { Casual, Normal, Skilled };
    }

    /// <summary>
    /// "What if this number were different", tried here without touching the game: other prices, other ingredients.
    /// </summary>
    public sealed class Tuning
    {
        public string Name = "As it is";
        public readonly Dictionary<string, int> Price = new Dictionary<string, int>();
        public readonly Dictionary<string, KeyValuePair<string, int>> Recipe = new Dictionary<string, KeyValuePair<string, int>>();
        public bool NoCraftToSell;
        public bool Intensive;
        public bool EmergencyTrading = true;
        public int MostBuildings = int.MaxValue;
    }

    public enum CropHabit
    {
        Best,
        Mixed,
        Random
    }

    /// <summary>The eight players of plan §16.3: where the day goes and what the money is for.</summary>
    public sealed class Persona
    {
        public string Name;
        public float Farm, Dungeon, Gather, Fish;   // shares of the played day
        public bool CraftsToSell;                   // only when the run allows it
        public float InvestShare;                   // of the gold above Reserve, each day
        public int Reserve;
        public bool UpgradesGear;
        public bool KeepsAnimals;
        public float IdleDayChance;
        public CropHabit Crops;
        public bool BuysUtilities;
        public bool BorrowsWhenBroke;
        public bool SpendsBadly;
        public float TileFactor = 1f;

        public static readonly Persona[] All =
        {
            new Persona { Name = "Farmer", Farm = .85f, Gather = .10f, CraftsToSell = true, InvestShare = .2f, Reserve = 600, KeepsAnimals = true, Crops = CropHabit.Best },
            new Persona { Name = "Merchant", Farm = .45f, Dungeon = .30f, Gather = .15f, CraftsToSell = true, InvestShare = .4f, Reserve = 800, Crops = CropHabit.Best },
            new Persona { Name = "Investor", Farm = .60f, Gather = .10f, CraftsToSell = true, InvestShare = .9f, Reserve = 400, Crops = CropHabit.Mixed, BuysUtilities = true },
            new Persona { Name = "Adventurer", Farm = .10f, Dungeon = .70f, Gather = .05f, Fish = .10f, CraftsToSell = true, InvestShare = .1f, Reserve = 500, UpgradesGear = true, Crops = CropHabit.Mixed, TileFactor = .25f },
            new Persona { Name = "Automation", Farm = .25f, Gather = .05f, CraftsToSell = true, InvestShare = .95f, Reserve = 300, KeepsAnimals = true, Crops = CropHabit.Mixed, TileFactor = .4f },
            new Persona { Name = "Balanced", Farm = .45f, Dungeon = .30f, Gather = .10f, Fish = .10f, CraftsToSell = true, InvestShare = .5f, Reserve = 800, UpgradesGear = true, KeepsAnimals = true, Crops = CropHabit.Mixed, TileFactor = .7f },
            new Persona { Name = "Poor Management", Farm = .35f, Dungeon = .20f, Gather = .05f, InvestShare = 1f, IdleDayChance = .3f, Crops = CropHabit.Random, BorrowsWhenBroke = true, SpendsBadly = true, TileFactor = .4f },
            new Persona { Name = "Min-Max", Farm = .65f, Dungeon = .20f, Gather = .10f, Fish = .05f, CraftsToSell = true, InvestShare = .8f, Reserve = 300, UpgradesGear = true, Crops = CropHabit.Best, TileFactor = 1.3f }
        };
    }
}
