using FantasyMerchant.House;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseInteriorStaleStateRulesTests
    {
        [Test]
        public void IsOnMainWorldPlane_UsesInteriorYOffsetThreshold()
        {
            Assert.IsTrue(HouseInteriorStaleStateRules.IsOnMainWorldPlane(new Vector3(0f, 0f, 0f)));
            Assert.IsTrue(HouseInteriorStaleStateRules.IsOnMainWorldPlane(new Vector3(-1.5f, -1.8f, 0f)));
            Assert.IsFalse(HouseInteriorStaleStateRules.IsOnMainWorldPlane(new Vector3(0f, 420f, 0f)));
            Assert.IsFalse(HouseInteriorStaleStateRules.IsOnMainWorldPlane(new Vector3(0f, HouseInteriorStaleStateRules.MainWorldMaxY, 0f)));
        }
    }
}
