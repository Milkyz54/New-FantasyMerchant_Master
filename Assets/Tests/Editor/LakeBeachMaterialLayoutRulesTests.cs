using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeBeachMaterialLayoutRulesTests
    {
        [Test]
        public void BeachPickups_AreLeftOfSeaZone()
        {
            float seaLeftEdge = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition.x
                - LakeZoneBiomeLayoutRules.SeaZoneScale.x * 0.5f;
            float pickupX = LakeBeachMaterialLayoutRules.BeachPickupsRootLocalPosition.x
                + LakeBeachMaterialLayoutRules.ShellPickupLocal.x;
            Assert.Less(pickupX, seaLeftEdge);
        }

        [Test]
        public void BeachPickupItemIds_MatchFishingRandomEvent()
        {
            Assert.AreEqual(FishingRandomEvent.ShellId, "shell");
            Assert.AreEqual(FishingRandomEvent.StarfishId, "starfish");
        }
    }
}
