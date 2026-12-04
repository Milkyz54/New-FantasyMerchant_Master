using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §15.2 — SY007 ผ่อนคลายริมทะเลสาบ (AM004 Ferris Wheel + SE001 Hot Spring, StaminaRegenFlat +10).
    ///
    /// <para>The pair has been in SynergyPairs.json since the catalog was written, the scan has always
    /// activated it, and SumBonusValue has always been able to total it. Nobody ever asked for the
    /// total. CityBuffManager pays stamina back every hour from the per-building rows only, so a player
    /// who placed the two buildings the catalog pairs got the Ferris Wheel's +10 and nothing for the
    /// pairing - the synergy existed on the info panel and nowhere else.</para>
    ///
    /// <para>These tests measure the stamina actually handed to the hero, not the bonus in isolation:
    /// the bug was never in the arithmetic, it was that the arithmetic was never read.</para>
    /// </summary>
    public sealed class SynergyStaminaRegenSY007V9Tests
    {
        private const int CapFlat = 30;
        private const int FerrisWheelPerCopy = 10;
        private const int Sy007Flat = 10;

        private readonly List<GameObject> spawned = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            BuildingSynergyPairsCatalog.ResetForTests();
            BuildingSynergyBrokenPlacementRegistry.ClearForTests();
            BuildingSynergyRuntimeStore.ClearForTests();
            BuildingSynergyPlacementBridge.ResetForTests();
            BuildingSynergySystem.ClearInstanceForTests();
            DestroyStrays<BuildingSystem>();
            DestroyStrays<CityBuffManager>();
            ResetSingleton(typeof(BuildingSystem));
            PlayerStats.SetRuntimeInstance(null);
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] != null)
                {
                    Object.DestroyImmediate(spawned[i]);
                }
            }

            spawned.Clear();
            BuildingSynergyPairsCatalog.ResetForTests();
            BuildingSynergyBrokenPlacementRegistry.ClearForTests();
            BuildingSynergyRuntimeStore.ClearForTests();
            BuildingSynergyPlacementBridge.ResetForTests();
            BuildingSynergySystem.ClearInstanceForTests();
            DestroyStrays<BuildingSystem>();
            DestroyStrays<CityBuffManager>();
            ResetSingleton(typeof(BuildingSystem));
            PlayerStats.SetRuntimeInstance(null);
        }

        // ---------- the bonus the bridge reports ----------

        [Test]
        public void SY007_IsWorthTenAndActivatesWhenTheTwoBuildingsAreNeighbours()
        {
            BuildSynergies(("am4", "AM004", 0f, 0f), ("se1", "SE001", 3f, 0f));

            Assert.AreEqual(1, BuildingSynergySystem.Instance.ActiveEntries.Count);
            Assert.AreEqual("SY007", BuildingSynergySystem.Instance.ActiveEntries[0].SynergyId);
            Assert.AreEqual(Sy007Flat, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
        }

        /// <summary>Six tiles apart is outside the Manhattan-5 rule, so there is no pair and no bonus.</summary>
        [Test]
        public void TooFarApart_PaysNothing()
        {
            BuildSynergies(("am4", "AM004", 0f, 0f), ("se1", "SE001", 6f, 0f));

            Assert.AreEqual(0, BuildingSynergySystem.Instance.ActiveEntries.Count);
            Assert.AreEqual(0, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
        }

        /// <summary>A different synergy must not leak into the stamina total.</summary>
        [Test]
        public void AnUnrelatedSynergy_ContributesNoStamina()
        {
            BuildSynergies(("rs1", "RS001", 0f, 0f), ("sv3", "SV003", 2f, 0f));

            Assert.AreEqual("SY001", BuildingSynergySystem.Instance.ActiveEntries[0].SynergyId);
            Assert.AreEqual(0, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
        }

        /// <summary>Most scenes have no synergy system; the bridge has to be quiet, not throw.</summary>
        [Test]
        public void WithNoSynergySystem_TheBridgeIsZero()
        {
            Assert.DoesNotThrow(() => BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
            Assert.AreEqual(0, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
        }

        // ---------- the stamina the hero actually receives ----------

        /// <summary>
        /// The point of the change. Before it the hero got the Ferris Wheel's 10 and the pairing paid
        /// nothing at all.
        /// </summary>
        [Test]
        public void TheHourlyRegen_PaysTheSynergyOnTopOfTheBuilding()
        {
            PlayerStats hero = BuildHero();
            BuildCityAndSynergies(("am4", "AM004", 0f, 0f), ("se1", "SE001", 3f, 0f));

            TickOneHour();

            Assert.AreEqual(
                FerrisWheelPerCopy + Sy007Flat,
                hero.CurrentStamina,
                0.001f,
                "10 from the Ferris Wheel plus 10 for standing it beside the Hot Spring.");
        }

        /// <summary>Without the Hot Spring there is no pair, and the hourly regen is the building alone.</summary>
        [Test]
        public void TheBuildingAlone_StillPaysExactlyWhatItAlwaysPaid()
        {
            PlayerStats hero = BuildHero();
            BuildCityAndSynergies(("am4", "AM004", 0f, 0f));

            TickOneHour();

            Assert.AreEqual(FerrisWheelPerCopy, hero.CurrentStamina, 0.001f,
                "A city with no synergy must regenerate exactly what it did before this was wired.");
        }

        /// <summary>
        /// SY007 is not a rare synergy, and only rare synergies escape a cap in this codebase
        /// (see ComputeCritPercentBonus). Three Ferris Wheels already reach the ceiling on their own,
        /// so the pairing must add nothing beyond it.
        /// </summary>
        [Test]
        public void TheSynergy_CannotPushRegenPastTheCap()
        {
            PlayerStats hero = BuildHero();
            BuildCityAndSynergies(
                ("am4a", "AM004", 0f, 0f),
                ("am4b", "AM004", 1f, 0f),
                ("am4c", "AM004", 2f, 0f),
                ("se1", "SE001", 3f, 0f));

            TickOneHour();

            Assert.AreEqual(CapFlat, hero.CurrentStamina, 0.001f,
                "Buildings alone already pay 30; a non-rare synergy may not lift the ceiling.");
        }

        /// <summary>A scene with no hero must not throw when the hour turns.</summary>
        [Test]
        public void WithNoHero_TheHourlyRegenDoesNotThrow()
        {
            BuildCityAndSynergies(("am4", "AM004", 0f, 0f), ("se1", "SE001", 3f, 0f));

            Assert.DoesNotThrow(TickOneHour);
        }

        // ---------- helpers ----------

        private PlayerStats BuildHero()
        {
            GameObject go = new GameObject("__Sy007Test_Hero");
            spawned.Add(go);
            PlayerStats hero = go.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(hero);

            // Empty stamina against a ceiling far above the cap, so what lands is what was paid.
            hero.ApplyRuntimeVitals(100f, 0f, 100f, 1000f);
            return hero;
        }

        private void BuildSynergies(params (string guid, string id, float x, float y)[] buildings)
        {
            GameObject go = new GameObject("__Sy007Test_Synergy");
            spawned.Add(go);
            BuildingSynergySystem system = go.AddComponent<BuildingSynergySystem>();
            system.RegisterInstanceForEditModeTests();

            var placements = new List<BuildingSynergyPlacementSnapshot>();
            for (int i = 0; i < buildings.Length; i++)
            {
                placements.Add(new BuildingSynergyPlacementSnapshot(
                    buildings[i].guid, buildings[i].id, buildings[i].x, buildings[i].y));
            }

            system.Rescan(placements);
        }

        private void BuildCityAndSynergies(params (string guid, string id, float x, float y)[] buildings)
        {
            GameObject go = new GameObject("__Sy007Test_Buildings");
            spawned.Add(go);
            BuildingSystem bs = go.AddComponent<BuildingSystem>();

            // Awake does not run in edit mode, and CityBuffManager counts copies off the singleton.
            SetSingleton(typeof(BuildingSystem), bs);

            var snapshots = new PlacedBuildingSnapshot[buildings.Length];
            for (int i = 0; i < buildings.Length; i++)
            {
                snapshots[i] = new PlacedBuildingSnapshot
                {
                    instanceGuid = buildings[i].guid,
                    buildingId = buildings[i].id,
                    worldX = buildings[i].x,
                    worldY = buildings[i].y,
                    placementSceneName = "Main"
                };
            }

            bs.RestorePlacementsFromSave(snapshots);
            Assert.AreEqual(buildings.Length, bs.GetPlacedBuildings().Count,
                "The test city did not get built; everything below would measure nothing.");

            BuildSynergies(buildings);
        }

        /// <summary>Drives the private step HandleHourChanged drives at runtime, once.</summary>
        private void TickOneHour()
        {
            GameObject go = new GameObject("__Sy007Test_CityBuffs");
            spawned.Add(go);
            CityBuffManager manager = go.AddComponent<CityBuffManager>();

            typeof(CityBuffManager)
                .GetMethod("ApplyStaminaRegenHourly", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(manager, null);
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
            SetSingleton(type, null);
        }

        private static void SetSingleton(System.Type type, object value)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { value });
        }
    }
}
