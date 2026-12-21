using System.Collections.Generic;
using FantasyMerchant.City;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingSynergySystemTests
    {
        private BuildingSynergySystem system;

        [SetUp]
        public void SetUp()
        {
            BuildingSynergyPairsCatalog.ResetForTests();
            BuildingSynergyBrokenPlacementRegistry.ClearForTests();
            BuildingSynergyRuntimeStore.ClearForTests();
            BuildingSynergyPlacementBridge.ResetForTests();
            BuildingSynergySystem.ClearInstanceForTests();

            GameObject go = new GameObject("SynergySystemTest");
            system = go.AddComponent<BuildingSynergySystem>();
            system.RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            BuildingSynergyPairsCatalog.ResetForTests();
            BuildingSynergyBrokenPlacementRegistry.ClearForTests();
            BuildingSynergyRuntimeStore.ClearForTests();
            BuildingSynergyPlacementBridge.ResetForTests();
            BuildingSynergySystem.ClearInstanceForTests();

            if (system != null)
            {
                Object.DestroyImmediate(system.gameObject);
            }
        }

        [Test]
        public void Scan_SY001_Activates_WhenResidentialNearCoffeeWithinFiveTiles()
        {
            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 4f, 0f)
            };

            int activated = 0;
            system.SynergyActivated += _ => activated++;

            system.Rescan(placements);

            Assert.AreEqual(1, system.ActiveEntries.Count);
            Assert.AreEqual(1, activated);
            Assert.AreEqual("SY001", system.ActiveEntries[0].SynergyId);
            Assert.AreEqual(0.10f, system.ActiveEntries[0].Pair.bonusValue, 0.0001f);
        }

        [Test]
        public void Scan_SY001_DoesNotActivate_WhenTooFar()
        {
            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 10f, 0f)
            };

            system.Rescan(placements);

            Assert.AreEqual(0, system.ActiveEntries.Count);
        }

        [Test]
        public void Scan_DeactivatesWithBuildingSold_WhenPartnerRemoved()
        {
            BuildingSynergyDeactivateReason? reason = null;
            system.SynergyDeactivated += (_, r) => reason = r;

            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 2f, 0f)
            };
            system.Rescan(placements);
            Assert.AreEqual(1, system.ActiveEntries.Count);

            placements.RemoveAt(0);
            system.Rescan(placements);

            Assert.AreEqual(0, system.ActiveEntries.Count);
            Assert.AreEqual(BuildingSynergyDeactivateReason.BuildingSold, reason);
        }

        [Test]
        public void Scan_DeactivatesWithBuildingBroken_WhenMarkedBroken()
        {
            BuildingSynergyDeactivateReason? reason = null;
            system.SynergyDeactivated += (_, r) => reason = r;

            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 2f, 0f)
            };
            system.Rescan(placements);
            BuildingSynergyBrokenPlacementRegistry.MarkBroken("rs1");
            system.Rescan(placements);

            Assert.AreEqual(0, system.ActiveEntries.Count);
            Assert.AreEqual(BuildingSynergyDeactivateReason.BuildingBroken, reason);
        }

        [Test]
        public void Scan_SY009_RareAttack_LeavesCritUnchanged()
        {
            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("am3", "AM003", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("am6", "AM006", 1f, 0f)
            };

            system.Rescan(placements);

            Assert.AreEqual(1, system.ActiveEntries.Count);
            Assert.IsTrue(system.ActiveEntries[0].Pair.isRareSynergy);
            Assert.AreEqual(0, BuildingSynergyRuntimeStore.CritPercentBonus);
            Assert.AreEqual(5, BuildingSynergyRuntimeStore.Attack);
        }

        [Test]
        public void Scan_AllTenPairs_HaveExpectedBonusValues()
        {
            BuildingSynergyPairsCatalog.EnsureLoaded();
            IReadOnlyList<BuildingSynergyPairJson> pairs = BuildingSynergyPairsCatalog.Pairs;
            Assert.AreEqual(10, pairs.Count);

            float[] expected =
            {
                0.10f, 0.20f, 0.10f, 15f, 0.20f, 0.15f, 10f, 0.05f, 0.05f, 3f
            };

            for (int i = 0; i < pairs.Count; i++)
            {
                Assert.AreEqual(expected[i], pairs[i].bonusValue, 0.0001f, pairs[i].synergyID);
            }
        }

        [Test]
        public void CoincidentBuildingsInDifferentScenes_DoNotMatch()
        {
            system.Rescan(new[]
            {
                new BuildingSynergyPlacementSnapshot("lab", "PR003", 1, 2, "Main"),
                new BuildingSynergyPlacementSnapshot("clinic", "SE003", 1, 2, "CityIndoor")
            });
            Assert.IsEmpty(system.ActiveEntries);
        }

        [Test]
        public void AllTenPairs_UseDistinctLocalAndCityEffects_ThenClear()
        {
            BuildingSynergyPairsCatalog.EnsureLoaded();
            var rows = new List<BuildingSynergyPlacementSnapshot>();
            foreach (var pair in BuildingSynergyPairsCatalog.Pairs)
            {
                string a = pair.synergyID == "SY001" ? "RS001" : pair.buildingAID;
                rows.Add(new BuildingSynergyPlacementSnapshot(pair.synergyID + "b", pair.buildingBID, rows.Count * 10, 0));
                rows.Add(new BuildingSynergyPlacementSnapshot(pair.synergyID + "a", a, (rows.Count - 1) * 10 + 2, 0));
            }

            system.Rescan(rows);
            Assert.AreEqual(10, system.ActiveEntries.Count);
            Assert.AreEqual(.15f, BuildingSynergyRuntimeStore.IncomeBonus("SY001a"), .0001f);
            Assert.AreEqual(.05f, BuildingSynergyRuntimeStore.IncomeBonus("SY001b"), .0001f);
            Assert.AreEqual(.25f, BuildingSynergyRuntimeStore.IncomeBonus("SY002a"), .0001f);
            Assert.AreEqual(.25f, BuildingSynergyRuntimeStore.IncomeBonus("SY002b"), .0001f);
            Assert.AreEqual(.15f, BuildingSynergyRuntimeStore.IncomeBonus("SY003b"), .0001f);
            Assert.AreEqual(.25f, BuildingSynergyRuntimeStore.IncomeBonus("SY005a"), .0001f);
            Assert.AreEqual(.05f, BuildingSynergyRuntimeStore.IncomeBonus("SY005b"), .0001f);
            Assert.AreEqual(5, BuildingSynergyRuntimeStore.Happiness);
            Assert.AreEqual(20, BuildingSynergyRuntimeStore.CarbonOffset);
            Assert.AreEqual(15, BuildingSynergyRuntimeStore.Tourism);
            Assert.AreEqual(10, BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus());
            Assert.AreEqual(5, BuildingSynergyRuntimeStore.Attack);
            rows.Clear();
            system.Rescan(rows);
            Assert.AreEqual(0f, BuildingSynergyRuntimeStore.IncomeBonus("SY001a"));
            Assert.AreEqual(0, BuildingSynergyRuntimeStore.CarbonOffset);
            Assert.AreEqual(0, BuildingSynergyRuntimeStore.Attack);
        }

        [Test]
        public void Cafe_SelectsThreeClosestHomes_StableAcrossReloadAndDamage()
        {
            var rows = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("c", "SV003", 0, 0),
                new BuildingSynergyPlacementSnapshot("d", "RS001", 4, 0),
                new BuildingSynergyPlacementSnapshot("a", "RS002", 1, 0),
                new BuildingSynergyPlacementSnapshot("b", "RS003", 2, 0),
                new BuildingSynergyPlacementSnapshot("e", "RS001", 4, 0)
            };
            system.Rescan(rows);
            Assert.AreEqual(3, system.ActiveEntries.Count);
            Assert.AreEqual(0f, BuildingSynergyRuntimeStore.IncomeBonus("e"));
            rows.Reverse();
            system.Rescan(rows);
            Assert.AreEqual(0f, BuildingSynergyRuntimeStore.IncomeBonus("e"));
            var active = new List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine>();
            var inactive = new List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine>();
            BuildingInfoPanelSynergyTabRules.CollectForBuilding("RS001", "e", system.ActiveEntries, rows, active, inactive);
            Assert.IsEmpty(active);
            StringAssert.Contains("capacity", inactive[0].Hint);
            BuildingSynergyBrokenPlacementRegistry.MarkBroken("d");
            system.Rescan(rows);
            Assert.AreEqual(.1f, BuildingSynergyRuntimeStore.IncomeBonus("e"));
            BuildingSynergyBrokenPlacementRegistry.ClearBroken("d");
            system.Rescan(rows);
            Assert.AreEqual(0f, BuildingSynergyRuntimeStore.IncomeBonus("e"));
        }

        [Test]
        public void RepeatedPairs_DoNotMultiplyCityEffects()
        {
            var rows = new List<BuildingSynergyPlacementSnapshot>();
            foreach (var pair in BuildingSynergyPairsCatalog.Pairs)
            {
                if (pair.synergyID == "SY001" || pair.synergyID == "SY007") continue;
                for (int i = 0; i < 5; i++)
                {
                    int x = rows.Count * 10;
                    rows.Add(new BuildingSynergyPlacementSnapshot("a" + x, pair.buildingAID, x, 0));
                    rows.Add(new BuildingSynergyPlacementSnapshot("b" + x, pair.buildingBID, x + 2, 0));
                }
            }
            system.Rescan(rows);
            Assert.AreEqual(12, BuildingSynergyRuntimeStore.Happiness);
            Assert.AreEqual(55, BuildingSynergyRuntimeStore.CarbonOffset);
            Assert.AreEqual(15, BuildingSynergyRuntimeStore.Tourism);
            Assert.AreEqual(.05f, BuildingSynergyRuntimeStore.CityIncome);
            Assert.AreEqual(5, BuildingSynergyRuntimeStore.Attack);
        }
    }
}
