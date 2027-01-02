using System;
using FantasyMerchant.Farm;

namespace FantasyMerchant.Core
{
    [Serializable]
    public class AnimalAffectionSnapshot
    {
        public string penInstanceGuid;
        public int slotIndex;
        public int affection;
    }

    [Serializable]
    public class AnimalFarmSlotSnapshot
    {
        public string animalDefId;
        public int phase;
        public int productionDaysAccumulated;
        public int lastFedDayIndex;
        public int affection;
        public int consecutiveUnfedDays;
    }

    [Serializable]
    public class AnimalFarmPenSnapshot
    {
        public string instanceGuid;
        public string buildingId;
        public AnimalFarmSlotSnapshot[] slots;
    }

    [Serializable]
    public class PlacedBuildingSnapshot
    {
        public string instanceGuid;
        public string buildingId;
        public float worldX;
        public float worldY;
        public float worldZ;
        /// <summary>Scene where the building was placed (Main or CityIndoor). Empty = Main (legacy saves).</summary>
        public string placementSceneName;
        /// <summary>V9 §21.3 — building is damaged (Ape sabotage); no income/opex until repaired. Legacy saves: false.</summary>
        public bool isDamaged;
        /// <summary>V9 §21.4 — gold invested (purchase + upgrades) for repair pricing. Legacy saves: 0 (resolved from BuildingDB on use).</summary>
        public int cumulativeInvestGold;
        /// <summary>Day the building was placed, for one that lasts a number of days (RD001). Legacy saves: 0.</summary>
        public int placedDay;
        /// <summary>How far a workshop is with its goods, in days (PR001–003). Legacy saves: 0.</summary>
        public float workDays;
    }

    /// <summary>V9 J3 — permanent replay high-water mark + last result for one transaction owner.</summary>
    [Serializable]
    public class TransactionReplaySnapshot
    {
        public string owner;
        public long lastAcceptedSequence;
        public bool hasLastResult;
        public int lastDayIndex;
        public long lastSequence;
        public bool lastSuccess;
        public int lastAmount;
    }

    /// <summary>V9 H — <see cref="FantasyMerchant.City.CityBuildingSystem"/> heart-unlocked building row.</summary>
    [Serializable]
    public class CityBuildingStateSnapshot
    {
        public string buildingId;
        public int tier;
        public bool isDamaged;
    }

    [Serializable]
    public class InventoryItemSnapshot
    {
        public string itemId;
        public int quantity;
    }

    /// <summary>Serializable hero roster row for save/load (enums as ints for JsonUtility).</summary>
    [Serializable]
    public class HeroRosterSnapshot
    {
        public string heroId;
        public int heroGrade;
        public int level;

        /// <summary>
        /// RETIRED 2026-12-04 — kept only so old saves round-trip. Do not build on this.
        ///
        /// <para>Left over from the multi-hero design, where benched heroes could be posted to guard
        /// the city. The game is played one hero at a time now and that hero is the player's own
        /// character, so the owner's ruling is that defending the city means going and fighting the
        /// raid boss yourself — there is no passive garrison and no automatic damage reduction.</para>
        ///
        /// <para>Nothing can set it while playing: no button, scene or prefab reaches
        /// HeroManagementPanel.SetCityDefense, so it is always false outside tests. See C11 in
        /// Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md before touching
        /// it — a whole feature was built against it once and had to be withdrawn.</para>
        /// </summary>
        public bool assignedToCityDefense;

        public int specialization;
    }

    [Serializable]
    public class WinterForestSpawnSnapshot
    {
        public string entryId;
        public int spawnKind;
        public string itemId;
        public string sceneName;
        public float worldX;
        public float worldY;
        public int expiresOnDay;
    }

    [Serializable]
    public class WildMushroomSpawnSnapshot
    {
        public string entryId;
        public string itemId;
        public string sceneName;
        public float worldX;
        public float worldY;
        public int expiresOnDay;
    }

    [Serializable]
    public class FarmPlotSnapshot
    {
        public string instanceGuid;
        /// <summary>Matches <see cref="FantasyMerchant.Farm.FarmPlotWorldInteract.PlotState"/> name (Empty/Seeded/Growing/Ready).</summary>
        public string state;
        /// <summary>Seed inventory item id (empty when plot is idle).</summary>
        public string cropId;
        public int daysGrown;
        public int totalGrowDays;
        public float worldX;
        public float worldY;
        /// <summary><see cref="FantasyMerchant.Farm.FungusSeverity"/> name; empty = None.</summary>
        public string fungusSeverity;
        public int fungusDaysSinceInfection;
        /// <summary>Fractional growth accumulator for seasonal plots (legacy saves: 0 → inferred from daysGrown).</summary>
        public float growthProgress;
        public int consecutiveDryDays;
        public bool isWilted;
        public bool wateredForGrowthToday;
        /// <summary>Last <see cref="FantasyMerchant.Environment.DailyCycleSystem.TotalDaysElapsed"/> tick applied (0 = none).</summary>
        public int lastGrowthDayIndex;
    }

    [Serializable]
    public class WorldFarmTileSnapshot
    {
        public float worldX;
        public float worldY;
        /// <summary>Matches <see cref="FantasyMerchant.Farm.WorldFarmTileState"/> name.</summary>
        public string state;
        public string plantedSeedItemId;
        public string plantedCropId;
        public string harvestItemId;
        public int harvestYieldCount = 1;
        public int requiredGrowthDays = 1;
        public int elapsedGrowthDays;
        public float plotGrowthProgress;
        public bool wateredForGrowthToday;
        public int consecutiveDryDays;
        public bool isWilted;
        public int lastGrowthDayIndex;
        /// <summary><see cref="FantasyMerchant.Farm.FungusSeverity"/> name; empty = healthy (season plan §9, 2026-12-21).</summary>
        public string fungusSeverity;
        public int fungusDaysSinceInfection;
    }

    [Serializable]
    public class GameSaveFile
    {
        /// <summary>0 = legacy payload (gold + hero only). 1 = extended payload with inventory, farm plots, watering can, animal pens.</summary>
        public int saveDataVersion;
        public int gold;
        public string playerHeroId;
        public int savedAtUnixSeconds;
        /// <summary>The version of the game that wrote it (<see cref="NewerGame"/>). Legacy saves: none.</summary>
        public string savedByGame;
        public HeroCondition heroCondition;
        public FantasyMerchant.UI.TrophyProgress trophyProgress;
        public FantasyMerchant.Story.DebtSaveSnapshot forgottenDebt;
        public FantasyMerchant.Sea.SeaLog longBlue;
        /// <summary>Display day index (<see cref="FantasyMerchant.Environment.DailyCycleSystem.TotalDaysElapsed"/> + 1).</summary>
        public int currentDay;
        /// <summary>Matches <see cref="FantasyMerchant.Environment.DailyCycleSystem.TotalDaysElapsed"/> (completed day ticks).</summary>
        public int totalGameDaysElapsed;
        /// <summary><see cref="FantasyMerchant.Environment.WeatherType"/> ordinal; -1 = legacy save (re-roll once on load).</summary>
        public int currentWeather = -1;
        public PlacedBuildingSnapshot[] placedBuildings;
        public InventoryItemSnapshot[] inventoryItems;
        public AnimalFarmPenSnapshot[] animalFarmPens;
        /// <summary>§FPF-4 / §C-4 — flat affection rows (populated by AnimalAffectionSaveBridge in §C-4).</summary>
        public AnimalAffectionSnapshot[] animalAffection;
        public FarmPlotSnapshot[] farmPlots;
        public WildMushroomSpawnSnapshot[] wildMushroomSpawns;
        /// <summary>Last calendar day a spawn batch ran (0 = none). Stops catch-up reroll after all collected.</summary>
        public int wildMushroomLastSpawnDay;
        public WinterForestSpawnSnapshot[] winterSpawns;
        /// <summary>Last calendar day a winter spawn batch ran (0 = none). Stops catch-up reroll after all collected.</summary>
        public int winterForestLastSpawnDay;
        public int wateringCanCharge;
        /// <summary>When non-null, replaces full roster on load (grades, levels, city defense, specialization).</summary>
        public HeroRosterSnapshot[] heroRosterSnapshots;
        /// <summary>Matches <see cref="FantasyMerchant.Hero.HeroRosterSystem"/> switch cooldown day index.</summary>
        public int heroNextAllowedSwitchDay;

        /// <summary>Loan snapshot for <see cref="FantasyMerchant.Economy.CityFinanceSystem"/> (v2+ payload).</summary>
        public bool isLoanActive;
        public string loanPlanId;
        public int activeLoanAmount;
        public float loanInterestRate;
        public int loanDueDay;
        public int loanDailyInstallment;
        public int loanDelinquentDays;
        public int loanUnpaidMaintenanceDebt;

        /// <summary>True when save was written during raid warning or active combat (Option B: discard on load, no resume).</summary>
        public bool wasRaidActiveOnSave;

        /// <summary>Seconds remaining on the active-raid timer when saved (0 when not in <see cref="FantasyMerchant.Combat.BossRaid.BossRaidManager.RaidState.Active"/>).</summary>
        public float raidTimeRemaining;

        /// <summary>Embedded <see cref="FantasyMerchant.Inventory.HeroInventorySaveBridge"/> JSON (§HS9).</summary>
        public string heroInventorySaveJson;

        /// <summary>Embedded <see cref="FantasyMerchant.Equipment.EquipmentUpgradeSaveBridge"/> JSON (§HS9).</summary>
        public string equipmentUpgradeSaveJson;

        /// <summary>Embedded <see cref="FantasyMerchant.Equipment.EquipmentDurabilitySaveBridge"/> JSON (§HS9b).</summary>
        public string equipmentDurabilitySaveJson;

        /// <summary>Equipped weapon item id (hero-bag equip path).</summary>
        public string equippedWeaponId;

        /// <summary>Equipped armor item id (hero-bag equip path).</summary>
        public string equippedArmorId;

        /// <summary>§OB1 — first run welcome/coach marks (GameSaveFile, not PlayerPrefs).</summary>
        public bool isFirstSession = true;

        /// <summary>§OB1 — completed coach mark step ids.</summary>
        public string[] completedOnboardingSteps = new string[0];

        /// <summary>§OB2 — panel keys unlocked by day/progress gatekeeper.</summary>
        public string[] unlockedPanels = new string[0];

        /// <summary>§P2-A-ENTRY — player-facing character name (optional).</summary>
        public string playerDisplayName;

        /// <summary>§P2-A-ENTRY — player-facing character surname (optional).</summary>
        public string playerSurname;

        /// <summary>§P2-A-ENTRY — farm name (optional).</summary>
        public string playerFarmName;

        /// <summary>§P2-A-ENTRY — favorite thing (optional).</summary>
        public string playerFavoriteThing;

        /// <summary>§P2-A-ENTRY — character appearance (placeholder indices).</summary>
        public int playerSkinIndex;
        public int playerHairIndex;
        public int playerHairColorIndex;
        public int playerShirtIndex;
        public int playerPantsIndex;
        public int playerAccessoryIndex;
        public int playerGenderIndex;

        /// <summary>§D-6 — placed farm decorations on Main grid.</summary>
        public FarmDecorationPlacedEntry[] farmDecorations;

        /// <summary>§D-6 — Robin Tab inventory (not hero bag).</summary>
        public InventoryItemSnapshot[] farmDecorationTabInventory;

        /// <summary>§WorldFarmTile save — free-form tilled/planted tiles on Main.</summary>
        public WorldFarmTileSnapshot[] worldFarmTiles;

        /// <summary>§C-5b — active scene when saved (Save &amp; Quit).</summary>
        public string playerSceneName;

        /// <summary>§C-5b — hero world position when saved.</summary>
        public float playerWorldX;

        public float playerWorldY;

        public bool playerInsideProceduralHouse;

        public float playerMainReturnX;

        public float playerMainReturnY;

        /// <summary>V9 H — true when <see cref="cityBuildingStates"/> was written (legacy saves: false → CityBuildingSystem state left unchanged on load).</summary>
        public bool hasCityBuildingState;

        // Zero denotes a save from before phase persistence.
        public int cityPhase;

        /// <summary>V9 H — CityBuildingSystem unlocked buildings with tier and damaged flag.</summary>
        public CityBuildingStateSnapshot[] cityBuildingStates;

        /// <summary>V9 §21.2 — last day index the Ape sabotage ran (-1 = never / legacy save). Prevents a second run on the same day after reload.</summary>
        public int apeSabotageLastDayIndex = -1;

        /// <summary>V9 round 3 — true when the economy fields below were written (legacy saves: false → safe defaults).</summary>
        public int[] closedDayPnlHistory;
        public bool hasEconomyV9State;

        /// <summary>V9 I1 — last day index settled by DailySettlementCoordinator (-1 = none).</summary>
        public int settlementLastDayIndex = -1;

        /// <summary>V9 I2 — active income accumulated in the current (not yet settled) day.</summary>
        public int activeIncomeToday;

        /// <summary>
        /// Plan V9 §14.1 / §14.2 — the day's money so far, by category. Without these a save made at noon
        /// came back with "Income today: 0G". The last two are what last night's summary has already shown
        /// of them (utility upkeep is charged after the day closes); left out, it would be summed twice.
        /// Legacy saves: 0.
        /// </summary>
        public int operatingIncomeToday;
        public int operatingExpenseToday;
        public int capitalExpenseToday;
        public int financingIncomeToday;
        public int financingExpenseToday;
        public int refundIncomeToday;
        public int summaryShownEarned;
        public int summaryShownSpent;

        /// <summary>
        /// The month-end report so far, and the last day it has counted. Kept in memory only, it reported the days since
        /// the game was last opened instead of the month. Legacy saves: nothing so far.
        /// </summary>
        public FantasyMerchant.Economy.MonthlyTotals monthSoFar;
        public int monthLastDay;

        /// <summary>V9 J2 — market Q per item (parallel arrays) and the last day Q decayed (-1 = never). Legacy: none → Q 0.</summary>
        public string[] marketDemandItemIds;
        public float[] marketDemandQ;
        public int marketDemandLastDecayDay = -1;

        /// <summary>V9 J2 — sale gold accumulated today for the daily Merchant EXP cap.</summary>
        public int merchantSaleGoldToday;

        /// <summary>V9 J3 — replay guard state per owner (never pruned with the 3-day markers). Legacy: null → empty.</summary>
        public TransactionReplaySnapshot[] transactionReplayOwners;

        /// <summary>V9 §26 — Magic Fruit planted today (≤ 1/day). Legacy: -1 / 0.</summary>
        public int magicFruitPlantDayIndex = -1;
        public int magicFruitPlantedToday;

        /// <summary>What has been felled, dug up, cut or picked, on which day, and what is half done (parallel arrays). Legacy: none → everything stands.</summary>
        public string[] gatheredSpots;
        public int[] gatheredDays;
        public string[] gatherBegunSpots;
        public int[] gatherBegunLeft;

        /// <summary>V9 §26 H4 — Boss Heart pity per boss (parallel arrays), first-heart flag and applied first-heart boost %.</summary>
        public bool hasBossHeartState;
        public string[] bossHeartPityBossIds;
        public int[] bossHeartPityCounts;
        public bool bossHeartFirstGranted;
        public int bossHeartFirstBoostPercent;
    }
}
