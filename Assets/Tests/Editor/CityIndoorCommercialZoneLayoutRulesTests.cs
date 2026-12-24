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
        public void GrowingTheZone_LeavesShopsAndLotsWhereTheyWere()
        {
            Vector2 centre = CityIndoorCommercialZoneLayoutRules.ZoneCenter, half = CityIndoorCommercialZoneLayoutRules.ZoneScale * .5f;
            Vector2 lane = centre + (Vector2)CityIndoorCommercialZoneLayoutRules.ShopLaneLocalOffset;
            Vector2 lots = centre + (Vector2)CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            Assert.AreEqual(new Vector2(-18f, -2f), lane);
            Assert.AreEqual(new Vector2(24f, -2f), lots, "buildings already standing must stay on their lots");
            Assert.AreEqual(new Vector2(-6f, -9.9f), centre + (Vector2)LoanSharkShopLayoutRules.ShopLocalOnCommercial);
            Assert.GreaterOrEqual(half.x * half.y * 4f, 84f * 36f * 2f, "the town is at least twice its former size");
        }

        [Test]
        public void ResolveCitySpawnFromMain_IsInFrontOfExitDoor()
        {
            var root = new GameObject("CityIndoorRoot");
            var exit = new GameObject("CityExitDoor");
            exit.transform.SetParent(root.transform, false);
            exit.transform.localPosition = CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal;

            Vector3 world = CityIndoorCommercialZoneLayoutRules.ResolveCitySpawnFromMain();
            Assert.AreEqual(CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal.x, world.x, 0.001f);
            Assert.AreEqual(CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal.y - ZoneReturnAnchorRules.GateClearance, world.y, 0.05f);
        }

        [Test]
        public void BuildingPad_RejectsLeftShopLanePosition()
        {
            Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition("Door_Seed", out Vector3 seed));
            Assert.IsFalse(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(seed));
        }
    }
}
