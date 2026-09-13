using FantasyMerchant.City;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CommercialPadPlacedBuildingVisualRulesTests
    {
        [Test]
        public void ServiceBuilding_OnPad_UsesLargeCircle()
        {
            var def = new BuildingEntryJson { id = "SV003", category = "Service", gridW = 2, gridH = 2 };
            Vector3 pad = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            Assert.IsTrue(CommercialPadPlacedBuildingVisualRules.IsCommercialPadBuffBuilding(def));
            Assert.IsTrue(CommercialPadPlacedBuildingVisualRules.ShouldUseLargeCircleAtPosition(
                def,
                pad,
                CityNavContext.CityIndoorSceneName));
            Assert.AreEqual(0.5f, CommercialPadPlacedBuildingVisualRules.MarkerWorldScale, 0.001f);
            Assert.AreEqual(32f, CommercialPadPlacedBuildingVisualRules.SpritePixelsPerUnit, 0.001f);
        }

        [Test]
        public void FarmPlot_IsExcluded()
        {
            var def = new BuildingEntryJson
            {
                id = Farm.FarmPlotWorldInteract.FarmPlotBuildingId,
                category = "Farm"
            };
            Assert.IsFalse(CommercialPadPlacedBuildingVisualRules.IsCommercialPadBuffBuilding(def));
        }
    }
}
