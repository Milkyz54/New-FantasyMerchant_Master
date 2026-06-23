using System.Collections.Generic;
using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingInfoPanelSynergyTabRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            BuildingSynergyPairsCatalog.EnsureLoaded();
        }

        [Test]
        public void CollectForBuilding_ActivePair_ShowsDistanceAndPartner()
        {
            var activeEntries = new List<BuildingSynergyActiveEntry>
            {
                new BuildingSynergyActiveEntry
                {
                    SynergyId = "SY001",
                    InstanceGuidA = "rs1",
                    InstanceGuidB = "sv3",
                    BuildingIdA = "RS001",
                    BuildingIdB = "SV003",
                    Pair = new BuildingSynergyPairJson
                    {
                        synergyID = "SY001",
                        synergyName = "Warm Block",
                        bonusType = "ResidentSpending",
                        bonusValue = 0.20f
                    }
                }
            };

            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 3f, 0f)
            };

            var active = new List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine>();
            var inactive = new List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine>();
            BuildingInfoPanelSynergyTabRules.CollectForBuilding(
                "RS001", "rs1", activeEntries, placements, active, inactive);

            Assert.AreEqual(1, active.Count);
            Assert.AreEqual("SV003", active[0].PartnerBuildingId);
            Assert.AreEqual(3, active[0].DistanceTiles);
            Assert.IsTrue(active[0].BonusSummary.Contains("20"));
        }

        [Test]
        public void CollectForBuilding_SV003_ActiveWhenGuidMismatchStillShows()
        {
            var activeEntries = new List<BuildingSynergyActiveEntry>
            {
                new BuildingSynergyActiveEntry
                {
                    SynergyId = "SY001",
                    InstanceGuidA = "rs1",
                    InstanceGuidB = "sv3",
                    BuildingIdA = "RS001",
                    BuildingIdB = "SV003",
                    Pair = new BuildingSynergyPairJson
                    {
                        synergyID = "SY001",
                        bonusType = "ResidentSpending",
                        bonusValue = 0.20f
                    }
                }
            };

            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("rs1", "RS001", 0f, 0f),
                new BuildingSynergyPlacementSnapshot("sv3", "SV003", 3f, 0f)
            };

            var active = new List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine>();
            var inactive = new List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine>();
            BuildingInfoPanelSynergyTabRules.CollectForBuilding(
                "SV003", "wrong-guid", activeEntries, placements, active, inactive);

            Assert.AreEqual(1, active.Count);
            Assert.AreEqual("Warm Residential Block", active[0].SynergyName);
            Assert.AreEqual(0, inactive.Count);
        }

        [Test]
        public void CollectForBuilding_NoActive_ShowsInactiveHint()
        {
            var placements = new List<BuildingSynergyPlacementSnapshot>
            {
                new BuildingSynergyPlacementSnapshot("am3", "AM003", 0f, 0f)
            };

            var active = new List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine>();
            var inactive = new List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine>();
            BuildingInfoPanelSynergyTabRules.CollectForBuilding(
                "AM003", "am3", System.Array.Empty<BuildingSynergyActiveEntry>(), placements, active, inactive);

            Assert.AreEqual(0, active.Count);
            Assert.IsTrue(inactive.Count >= 1);
            StringAssert.Contains("AM006", inactive[0].RequiredPartnerBuildingId);
            StringAssert.Contains("Theme Park", inactive[0].Hint);
            StringAssert.AreEqualIgnoringCase("Brave Theme Park", inactive[0].SynergyName);
        }
    }
}
