using FantasyMerchant.Ambient;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PedestrianTransitionLayoutRulesTests
    {
        [Test]
        public void ExitPoint_IsLeftOfShopLane()
        {
            Bounds lane = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            Vector3 exit = PedestrianTransitionLayoutRules.GetExitWorldPoint(lane, 0);
            Assert.Less(exit.x, lane.min.x);
        }

        [Test]
        public void EntryPoint_IsLeftOfShopLane()
        {
            Bounds lane = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            Vector3 entry = PedestrianTransitionLayoutRules.GetEntryWorldPoint(lane, 2);
            Assert.Less(entry.x, lane.min.x);
        }
    }
}
