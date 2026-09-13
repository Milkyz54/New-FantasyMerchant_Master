using System.Collections.Generic;
using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class BuildingCityBuffP2AggregateRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            BuildingCityBuffP2RuntimeStore.ClearForTests();
        }

        [Test]
        public void LoadedJson_HasAm007ThroughAm010Rows()
        {
            BuildingCityBuffRootJson root = BuildingDataCatalog.CityBuff;
            Assert.NotNull(root);
            Assert.GreaterOrEqual(root.caps.happinessFlat, 40);
            Assert.AreEqual(30, root.caps.tourismPercent);
            Assert.IsTrue(TryFindRow(root, "AM007", out AmusementBuffRowJson am007));
            Assert.AreEqual(15, am007.tourismPercentPerCopy);
            Assert.IsTrue(TryFindRow(root, "AM010", out AmusementBuffRowJson am010));
            Assert.AreEqual(8, am010.speedPercentPerCopy);
            Assert.AreEqual(5, am010.cooldownReducePercentPerCopy);
        }

        [Test]
        public void Compute_Am007TwoCopies_CapsTourismAt30()
        {
            var counts = new Dictionary<string, int> { { "AM007", 2 } };
            Assert.IsTrue(BuildingCityBuffAggregateRules.TryCompute(
                BuildingDataCatalog.CityBuff,
                id => counts.TryGetValue(id, out int c) ? c : 0,
                out BuildingCityBuffTotals totals));
            Assert.AreEqual(30, totals.TourismPercent);
        }

        [Test]
        public void Compute_Am010TwoCopies_CapsSpeedAndCooldown()
        {
            var counts = new Dictionary<string, int> { { "AM010", 2 } };
            Assert.IsTrue(BuildingCityBuffAggregateRules.TryCompute(
                BuildingDataCatalog.CityBuff,
                id => counts.TryGetValue(id, out int c) ? c : 0,
                out BuildingCityBuffTotals totals));
            Assert.AreEqual(16, totals.SpeedPercent);
            Assert.AreEqual(10, totals.CooldownReducePercent);
        }

        [Test]
        public void Compute_Am008TwoCopies_CapsDefAt20()
        {
            var counts = new Dictionary<string, int> { { "AM008", 2 } };
            Assert.IsTrue(BuildingCityBuffAggregateRules.TryCompute(
                BuildingDataCatalog.CityBuff,
                id => counts.TryGetValue(id, out int c) ? c : 0,
                out BuildingCityBuffTotals totals));
            Assert.AreEqual(20, totals.DefPercent);
        }

        [Test]
        public void CooldownBridge_ReducesSwapSeconds()
        {
            BuildingCityBuffP2RuntimeStore.Set(new BuildingCityBuffTotals
            {
                CooldownReducePercent = 10
            });
            Assert.AreEqual(540, BuildingCityBuffCooldownBridge.ApplyReduction(600));
        }

        [Test]
        public void TourismBridge_ScalesVisitors()
        {
            BuildingCityBuffP2RuntimeStore.Set(new BuildingCityBuffTotals { TourismPercent = 30 });
            Assert.AreEqual(1.3f, BuildingCityBuffTourismBridge.GetTourismMultiplier(), 0.001f);
        }

        private static bool TryFindRow(
            BuildingCityBuffRootJson root,
            string buildingId,
            out AmusementBuffRowJson row)
        {
            row = null;
            if (root?.perBuilding == null)
            {
                return false;
            }

            for (int i = 0; i < root.perBuilding.Length; i++)
            {
                AmusementBuffRowJson candidate = root.perBuilding[i];
                if (candidate != null && candidate.buildingId == buildingId)
                {
                    row = candidate;
                    return true;
                }
            }

            return false;
        }
    }
}
