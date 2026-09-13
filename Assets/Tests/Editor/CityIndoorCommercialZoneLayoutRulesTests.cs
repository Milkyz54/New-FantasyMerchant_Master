using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityIndoorCommercialZoneLayoutRulesTests
    {
        [Test]
        public void ZoneScale_IsMuchWiderThanLegacyPad()
        {
            Assert.Greater(CityIndoorCommercialZoneLayoutRules.ZoneScale.x, 70f);
            Assert.Greater(CityIndoorCommercialZoneLayoutRules.ZoneScale.y, 20f);
        }

        [Test]
        public void ShopDoors_AreOnLeftHalf()
        {
            Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition("Door_Seed", out Vector3 seed));
            Assert.Less(seed.x, 0f);
        }

        [Test]
        public void BuildingPad_AcceptsRightSideWorldPosition()
        {
            Vector3 right = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(right));
        }

        [Test]
        public void ResolveCitySpawnFromMain_IsInFrontOfExitDoor()
        {
            var root = new GameObject("CityIndoorRoot");
            var exit = new GameObject("CityExitDoor");
            exit.transform.SetParent(root.transform, false);
            exit.transform.localPosition = CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal;

            Vector3 world = CityIndoorCommercialZoneLayoutRules.ResolveCitySpawnFromMain();
            Assert.AreEqual(0f, world.x, 0.001f);
            Assert.AreEqual(-5.5f, world.y, 0.05f);
        }

        [Test]
        public void BuildingPad_RejectsLeftShopLanePosition()
        {
            Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition("Door_Seed", out Vector3 seed));
            Assert.IsFalse(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(seed));
        }
    }
}
