using System.Linq;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The barn is shut all round; its doorway is open, and leads nowhere but to the way out.</summary>
    public class BarnInteriorWallsTests
    {
        private const float HalfWidth = 10f, HalfHeight = 7.5f, Hero = .25f;

        private static bool Blocked(Vector2 at) => BarnInteriorPenVisualRules.Walls(HalfWidth, HalfHeight)
            .Any(w => at.x > w.xMin - Hero && at.x < w.xMax + Hero && at.y > w.yMin - Hero && at.y < w.yMax + Hero);

        [Test]
        public void EveryWayOut_IsShut()
        {
            for (int side = 0; side < 360; side++)
            {
                Vector2 way = new(Mathf.Cos(side * Mathf.Deg2Rad), Mathf.Sin(side * Mathf.Deg2Rad));
                Assert.IsTrue(Enumerable.Range(0, 260).Any(step => Blocked(way * (step * .08f))), $"out through the wall at {side} degrees");
            }
            // Straight down through the doorway as well.
            foreach (float aside in new[] { -.9f, 0f, .9f })
                Assert.IsTrue(Enumerable.Range(0, 120).Any(step => Blocked(new Vector2(aside, -step * .08f))), "out through the doorway");
        }

        [Test]
        public void TheDoorway_CanBeSteppedInto()
        {
            Assert.Greater(BarnInteriorPenVisualRules.DoorWidth, Hero * 2f + 1f);
            Assert.IsFalse(Blocked(new Vector2(0f, -HalfHeight)), "the way out cannot be reached");
            Assert.IsFalse(Blocked(Vector2.zero));
        }
    }
}
