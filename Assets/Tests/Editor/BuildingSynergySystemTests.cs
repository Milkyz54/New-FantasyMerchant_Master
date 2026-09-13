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
            Assert.AreEqual(0.20f, system.ActiveEntries[0].Pair.bonusValue, 0.0001f);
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
        public void Scan_SY009_RareCrit_BypassesNormalCap()
        {
            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("am3", "AM003", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("am6", "AM006", 1f, 0f)
            };

            system.Rescan(placements);

            Assert.AreEqual(1, system.ActiveEntries.Count);
            Assert.IsTrue(system.ActiveEntries[0].Pair.isRareSynergy);
            Assert.AreEqual(3, BuildingSynergyRuntimeStore.CritPercentBonus);
        }

        [Test]
        public void Scan_AllTenPairs_HaveExpectedBonusValues()
        {
            BuildingSynergyPairsCatalog.EnsureLoaded();
            IReadOnlyList<BuildingSynergyPairJson> pairs = BuildingSynergyPairsCatalog.Pairs;
            Assert.AreEqual(10, pairs.Count);

            float[] expected =
            {
                0.20f, 0.25f, 0.10f, 15f, 0.30f, 2f, 10f, 0.20f, 0.03f, 3f
            };

            for (int i = 0; i < pairs.Count; i++)
            {
                Assert.AreEqual(expected[i], pairs[i].bonusValue, 0.0001f, pairs[i].synergyID);
            }
        }
    }
}
