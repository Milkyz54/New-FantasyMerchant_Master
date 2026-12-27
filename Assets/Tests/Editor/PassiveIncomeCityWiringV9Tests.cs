using System.IO;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2 — the §9.2 multipliers must reach building income in a scene that wires nothing.
    ///
    /// <para>Main.unity has never filled <c>PassiveIncomeSystem.cityBuildingSystem</c>. GameBootstrapper
    /// creates both systems with <c>EnsureComponent</c> and calls <c>Initialize(ledger)</c>, which carries
    /// no city reference; the scene setup tool wires <c>bootstrapper.passiveIncome</c> and
    /// <c>bootstrapper.city</c> but never links the two. So in every real session the field was null,
    /// which turned the whole CSV passive path off and pinned the tier and delinquency factors at 1.</para>
    ///
    /// <para>1,643 tests passed over that bug because every one of them injects the field by reflection
    /// first (see Am007DailyIncomeV9Tests.SetUp). This file deliberately does not: it builds the systems
    /// the way the running game does and leaves the reference empty, so it fails if the fallback is ever
    /// removed. A test that hands the code its dependency cannot discover that nobody else does.</para>
    /// </summary>
    public partial class PassiveIncomeCityWiringV9Tests
    {
        /// <summary>SE003 Recovery, incomePerDay 100 — not Residential, so the water service leaves it alone.</summary>
        private const string EarnerId = "SE003";
        private const int EarnerIncomePerDay = 100;

        private GameObject ledgerGo, invGo, buildingGo, passiveGo, cityGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
        private BuildingSystem building;
        private PassiveIncomeSystem passive;
        private CityBuildingSystem city;

        [SetUp]
        public void SetUp()
        {
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            DestroyStrays<BuildingSystem>();

            // A stray score manager would add a happiness factor and could block production outright.
            DestroyStrays<CityScoreManager>();
            ResetSingleton(typeof(BuildingSystem));
            ResetSingleton(typeof(InventorySystem));
            ResetSingleton(typeof(LedgerSystem));
            ResetSingleton(typeof(CityScoreManager));

            ledgerGo = new GameObject("ledger");
            invGo = new GameObject("inventory");
            buildingGo = new GameObject("building");
            passiveGo = new GameObject("passive");
            cityGo = new GameObject("city");

            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            passive = passiveGo.AddComponent<PassiveIncomeSystem>();
            city = cityGo.AddComponent<CityBuildingSystem>();

            ledger.SetStartingGold(0);
            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);

            // The point of this file: ledger only, exactly like GameBootstrapper line 156.
            // cityBuildingSystem is left empty on purpose - do not inject it here.
            passive.Initialize(ledger);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, buildingGo, passiveGo, cityGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        [Test]
        public void TheSerializedReferenceReallyIsEmpty_AndIsResolvedOnFirstTick()
        {
            Assert.IsNull(
                ReadCityField(),
                "SetUp must leave the reference empty - that is the situation this file exists to cover.");

            PlaceEarner(1);
            passive.TickBuildingDbDailyIncome(building);

            Assert.AreSame(
                city,
                ReadCityField(),
                "The daily tick must find the live CityBuildingSystem when the scene hands it none.");
        }

        /// <summary>
        /// The factor the player feels most directly: let the debt run and your buildings earn less.
        /// Before the fallback this was 1 forever, so debt cost the player nothing on this path.
        /// </summary>
        [Test]
        public void DelinquencyReachesBuildingIncome_WithNothingWired()
        {
            PlaceEarner(1);
            city.SetDelinquentDays(5);

            int paid = passive.TickBuildingDbDailyIncome(building);

            Assert.AreEqual(
                EarnerIncomePerDay / 2,
                paid,
                "Five days overdue halves the multiplier, so SE003 pays 50 rather than 100.");
            Assert.AreEqual(paid, ledger.Gold);
        }

        [Test]
        public void TenDaysDelinquent_PaysNothing_WithNothingWired()
        {
            PlaceEarner(1);
            city.SetDelinquentDays(10);

            Assert.AreEqual(0, passive.TickBuildingDbDailyIncome(building));
            Assert.AreEqual(0, ledger.Gold, "A zeroed factor must record nothing, not a 0 ledger line.");
        }

        [Test]
        public void NoDebt_PaysTheFullRate_WithNothingWired()
        {
            PlaceEarner(1);

            Assert.AreEqual(EarnerIncomePerDay, passive.TickBuildingDbDailyIncome(building));
        }

        /// <summary>
        /// Switching the CSV passive path on must not hand the player money on day one. It pays per
        /// unlocked city building, and a new city has unlocked none, so a fresh save earns exactly what
        /// it earned before - the §16.3 day-1 band is unaffected by this wiring change.
        /// </summary>
        [Test]
        public void TheCsvPassivePath_StillPaysNothingToACityWithNoUnlocks()
        {
            Assert.AreEqual(0, city.UnlockedBuildingCount, "A fresh CityBuildingSystem unlocks nothing.");

            passive.TickIncome();

            Assert.AreEqual(
                0,
                ledger.Gold,
                "Resolving the reference must not conjure passive income out of an empty city.");
        }

        /// <summary>
        /// Both income paths have to go through the resolver. A refactor that reads the serialized field
        /// directly would compile, pass every injected test, and quietly restore the original bug.
        /// </summary>
        [Test]
        public void BothIncomePaths_GoThroughTheResolver()
        {
            string src = File.ReadAllText("Assets/Scripts/City/PassiveIncomeSystem.cs");

            StringAssert.Contains(
                "FindFirstObjectByType<CityBuildingSystem>",
                src,
                "The fallback lookup is the only thing connecting this system to the city at runtime.");
            Assert.AreEqual(
                2,
                CountOccurrences(src, "ResolveCityBuildingSystem()") - 1,
                "Exactly the two income paths must call the resolver (the -1 drops its own declaration).");
        }

        [Test]
        public void ALaboratory_AddsNoGoldToTheLedger_WithOrWithoutItsNeighbour()
        {
            var synergy = buildingGo.AddComponent<BuildingSynergySystem>();
            try
            {
                PlaceEarner(1);
                inventory.AddItem("PR003", 1);
                Assert.IsTrue(building.TryPlaceFromInventory("PR003", new Vector3(4f, 0f, 0f)));
                var rows = new System.Collections.Generic.List<BuildingSynergyPlacementSnapshot>();
                foreach (var p in building.GetPlacedBuildings())
                    rows.Add(new BuildingSynergyPlacementSnapshot(p.instanceGuid, p.buildingId, p.worldX, p.worldY));
                synergy.Rescan(rows);
                Assert.AreEqual(.2f, BuildingSynergyRuntimeStore.IncomeBonus(rows[1].InstanceGuid), .0001f, "the neighbour makes it work faster (BuildingProductionTests)");
                Assert.AreEqual(EarnerIncomePerDay, passive.TickBuildingDbDailyIncome(building));
                Assert.AreEqual(EarnerIncomePerDay, ledger.Gold);
                synergy.Rescan(System.Array.Empty<BuildingSynergyPlacementSnapshot>());
                Assert.AreEqual(EarnerIncomePerDay, passive.TickBuildingDbDailyIncome(building));
                Assert.AreEqual(2 * EarnerIncomePerDay, ledger.Gold);
            }
            finally
            {
                BuildingSynergyRuntimeStore.ClearForTests();
            }
        }

        // Controlled fixed layouts, not an autonomous player or a full settlement simulation.
        [TestCase("Farmer", "AM004 SE001", 87)]
        [TestCase("Merchant", "AM001 EC001", 63)]
        [TestCase("Investor", "EC003 EC002", 204)]
        [TestCase("Adventurer", "AM003 AM006", 226)]
        [TestCase("Automation", "PR003 SE003", 100)]        // the laboratory is paid in crystals
        [TestCase("Balanced", "AM002 SV002 AM004 SE001", 195)]
        [TestCase("PoorManagement", "PR002 WT002", 0)]      // and the foundry in steel
        // This layout earns 1,610 before city demand. The first 1,200 plus
        // half of 410 must reach the ledger every day, with no second reduction.
        [TestCase("MinMax", "RS003 SV003 EC003 EC002", 1405)]
        public void WeatherSynergy_NinetyDayFixedLayout(string profile, string ids, int expectedGross)
        {
            var synergy = buildingGo.AddComponent<BuildingSynergySystem>();
            var weather = buildingGo.AddComponent<WeatherSystem>();
            var season = buildingGo.AddComponent<SeasonSystem>();
            var oldRandom = Random.state;
            synergy.RegisterInstanceForEditModeTests();
            try
            {
                int index = 0, expenses = 0;
                var rows = new System.Collections.Generic.List<BuildingSynergyPlacementSnapshot>();
                foreach (string id in ids.Split(' '))
                {
                    inventory.AddItem(id, 1);
                    Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(index * 4, 0, 0)));
                    var p = building.GetPlacedBuildings()[index++];
                    rows.Add(new BuildingSynergyPlacementSnapshot(p.instanceGuid, id, p.worldX, p.worldY));
                    Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out var def));
                    expenses += def.opexPerDay;
                }
                synergy.Rescan(rows);
                int wetOrHarsh = 0;
                for (int day = 1; day <= 90; day++)
                {
                    season.RefreshSeason(day);
                    weather.RollWeather(day, season.CurrentSeason);
                    var state = weather.CurrentWeather;
                    float cost = WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(state, true);
                    if (cost > 1f) wetOrHarsh++;
                    Assert.AreEqual(1f, WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(state, false));
                    Assert.AreEqual(ids.Contains("AM004") ? 10 : 0, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
                    if (day == 41 || day == 81)
                    {
                        var saved = weather.CurrentWeather;
                        weather.RestoreSavedWeather(WeatherType.Sunny);
                        weather.RestoreSavedWeather(saved);
                        synergy.Rescan(rows);
                        Assert.AreEqual(state, weather.CurrentWeather);
                    }
                    int gross = passive.TickBuildingDbDailyIncome(building);
                    Assert.AreEqual(expectedGross, gross, profile + " day " + day);
                    Assert.AreEqual(day * expectedGross, ledger.Gold);
                    if (day == 7 || day == 30 || day == 90)
                        Debug.Log($"[WeatherSynergy90] {profile} day={day} gross={ledger.Gold} estimatedNet={ledger.Gold - day * expenses} extraCostDays={wetOrHarsh}");
                }
                Assert.Greater(wetOrHarsh, 0);
            }
            finally
            {
                Random.state = oldRandom;
                BuildingSynergyRuntimeStore.ClearForTests();
                BuildingSynergySystem.ClearInstanceForTests();
            }
        }

        private void PlaceEarner(int count)
        {
            for (int i = 0; i < count; i++)
            {
                inventory.AddItem(EarnerId, 1);
                Assert.IsTrue(
                    building.TryPlaceFromInventory(EarnerId, new Vector3(i * 6f, 0f, 0f)),
                    "Could not place " + EarnerId + " for the test.");
            }
        }

        private CityBuildingSystem ReadCityField()
        {
            FieldInfo field = typeof(PassiveIncomeSystem).GetField(
                "cityBuildingSystem",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "cityBuildingSystem was renamed; this guard needs updating.");
            return field.GetValue(passive) as CityBuildingSystem;
        }

        private static int CountOccurrences(string haystack, string needle)
        {
            int count = 0;
            int at = haystack.IndexOf(needle, System.StringComparison.Ordinal);
            while (at >= 0)
            {
                count++;
                at = haystack.IndexOf(needle, at + needle.Length, System.StringComparison.Ordinal);
            }

            return count;
        }

        private static void DestroyStrays<T>() where T : Component
        {
            foreach (T stray in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
