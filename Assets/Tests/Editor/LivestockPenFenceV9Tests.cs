using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 C06-PEN-1 — §20.4's third gap: a placed Placed_* pen had no solid geometry at all, which
    /// the fixed NC diagnostic finally showed (block=&lt;none&gt; on an object that is actually in
    /// play). Owner's call: fence the border, leave a doorway, rather than sealing the pen - the
    /// animals live in the middle and petting needs the player standing on them.
    ///
    /// The pen used in these numbers is the owner's real one: 3.5 x 3.5.
    /// </summary>
    public class LivestockPenFenceV9Tests
    {
        private static readonly Vector2 PenSize = new Vector2(3.5f, 3.5f);
        private static readonly Vector2 PenOffset = Vector2.zero;

        [Test]
        public void APenGetsFourSides_WithTheBottomSplitAroundTheDoorway()
        {
            LivestockPenFenceRules.Rail[] rails = LivestockPenFenceRules.BuildRails(PenOffset, PenSize);
            Assert.AreEqual(5, rails.Length, "Top, left, right, and two bottom stubs with a gap between them.");
        }

        /// <summary>
        /// The point of the whole change: a player-sized gap on the bottom edge. If this closes,
        /// the pen is sealed and the animals inside become unreachable.
        /// </summary>
        [Test]
        public void TheDoorwayIsWideEnoughToWalkThrough()
        {
            float door = LivestockPenFenceRules.DoorwayWidth(PenSize.x);
            Assert.GreaterOrEqual(door, 1.1f, "A gap under ~1 unit is not something the player fits through.");
            Assert.Less(door, PenSize.x, "The doorway must not swallow the whole bottom edge.");
        }

        /// <summary>
        /// The gap has to sit where [E] Enter pen already is, or the player walks in somewhere the
        /// prompt does not reach. LivestockBarnEntrancePortalBridge puts the portal on the bottom
        /// edge at the same width formula; this keeps the two from drifting apart.
        /// </summary>
        [Test]
        public void TheDoorwayLinesUpWithTheEnterPortal()
        {
            string portalSrc = System.IO.File.ReadAllText(
                "Assets/Scripts/Farm/LivestockBarnEntrancePortalBridge.cs");

            StringAssert.Contains("penLocalSize.x) * 0.55f, 1.1f, 2.2f", portalSrc,
                "The enter portal's width formula changed - LivestockPenFenceRules.DoorwayWidth must follow it.");
            StringAssert.Contains("-Mathf.Abs(penLocalSize.y) * 0.38f", portalSrc,
                "The enter portal moved off the bottom edge - the doorway has to move with it.");

            Assert.AreEqual(
                Mathf.Clamp(PenSize.x * 0.55f, 1.1f, 2.2f),
                LivestockPenFenceRules.DoorwayWidth(PenSize.x),
                0.0001f);
        }

        [Test]
        public void TheBottomStubsSitEitherSideOfTheGap_AndDoNotOverlapIt()
        {
            LivestockPenFenceRules.Rail[] rails = LivestockPenFenceRules.BuildRails(PenOffset, PenSize);
            float door = LivestockPenFenceRules.DoorwayWidth(PenSize.x);
            float bottomY = PenOffset.y - PenSize.y * 0.5f;

            int bottomRails = 0;
            foreach (LivestockPenFenceRules.Rail rail in rails)
            {
                if (!Mathf.Approximately(rail.Center.y, bottomY))
                {
                    continue;
                }

                bottomRails++;
                float innerEdge = Mathf.Abs(rail.Center.x) - rail.Size.x * 0.5f;
                Assert.GreaterOrEqual(innerEdge, door * 0.5f - 0.0001f,
                    "A bottom stub reaches into the doorway, narrowing the way in.");
            }

            Assert.AreEqual(2, bottomRails, "The bottom edge should be two stubs, not one solid rail.");
        }

        [Test]
        public void TheRailsCoverTheBorder_NotTheMiddleWhereTheAnimalsStand()
        {
            LivestockPenFenceRules.Rail[] rails = LivestockPenFenceRules.BuildRails(PenOffset, PenSize);
            foreach (LivestockPenFenceRules.Rail rail in rails)
            {
                bool thin = rail.Size.x <= LivestockPenFenceRules.RailThickness
                            || rail.Size.y <= LivestockPenFenceRules.RailThickness;
                Assert.IsTrue(thin, "Every rail must be a thin border piece; a fat one would block the interior.");
            }
        }

        [Test]
        public void ADegeneratePen_BuildsNothing_RatherThanGarbageColliders()
        {
            Assert.IsEmpty(LivestockPenFenceRules.BuildRails(Vector2.zero, Vector2.zero));
            Assert.IsEmpty(LivestockPenFenceRules.BuildRails(Vector2.zero, new Vector2(0.1f, 0.1f)));
        }

        [Test]
        public void AnOffCentrePen_KeepsItsRailsOnItsOwnBorder()
        {
            var offset = new Vector2(2f, -1f);
            LivestockPenFenceRules.Rail[] rails = LivestockPenFenceRules.BuildRails(offset, PenSize);

            foreach (LivestockPenFenceRules.Rail rail in rails)
            {
                Assert.LessOrEqual(Mathf.Abs(rail.Center.x - offset.x), PenSize.x * 0.5f + 0.0001f);
                Assert.LessOrEqual(Mathf.Abs(rail.Center.y - offset.y), PenSize.y * 0.5f + 0.0001f);
            }
        }

        /// <summary>The fence must be added as children; the pen's own trigger is what offers
        /// [E] Enter pen and turning it solid would break entering the barn.</summary>
        [Test]
        public void TheBridgeNeverTouchesThePensOwnTrigger()
        {
            string src = System.IO.File.ReadAllText(
                "Assets/Scripts/Farm/LivestockPenFenceColliderBridge.cs");
            StringAssert.DoesNotContain("penBox.isTrigger =", src,
                "The pen's own trigger must stay a trigger - it is the [E] Enter pen zone.");
            StringAssert.DoesNotContain("Destroy(", src, "The bridge adds children; it removes nothing.");
        }
    }
}
