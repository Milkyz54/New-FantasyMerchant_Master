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

            StringAssert.Contains("transform.SetParent(penRoot, false)", portalSrc,
                "The portal is parented to the pen root, which is why the doorway uses the root's local x.");
            Assert.AreEqual(0f, LivestockPenFenceRules.PortalLocalX,
                "The portal bridge places the portal at local x = 0; the doorway must follow that.");
        }

        [Test]
        public void TheBottomStubsSitEitherSideOfTheGap_AndDoNotOverlapIt()
        {
            AssertDoorwayIsClear(PenOffset, PenSize, 2);
        }

        /// <summary>
        /// The bug the owner walked into: the fence rect comes from the pen's trigger box, which is
        /// offset to the sprite's centre, while the enter portal hangs at the pen root's local x=0.
        /// Cutting the gap at the rect's centre put the opening away from the portal, so the fence
        /// stood between the player and [E] Enter pen - E pet an animal instead.
        /// </summary>
        [Test]
        public void AnOffsetRect_StillOpensItsDoorwayOnThePortal()
        {
            foreach (float offsetX in new[] { -1.2f, -0.6f, 0f, 0.6f, 1.2f })
            {
                var offset = new Vector2(offsetX, 0.4f);
                AssertDoorwayIsClear(offset, PenSize, -1);

                float doorX = LivestockPenFenceRules.DoorwayCenterX(offset.x, PenSize.x);
                float halfDoor = LivestockPenFenceRules.DoorwayWidth(PenSize.x) * 0.5f;

                Assert.LessOrEqual(
                    Mathf.Abs(LivestockPenFenceRules.PortalLocalX - doorX),
                    halfDoor + 0.0001f,
                    $"With the rect offset by {offsetX} the doorway no longer covers the portal.");
            }
        }

        /// <summary>Walks the bottom edge and checks nothing solid sits across the doorway.</summary>
        private static void AssertDoorwayIsClear(Vector2 offset, Vector2 size, int expectedStubs)
        {
            LivestockPenFenceRules.Rail[] rails = LivestockPenFenceRules.BuildRails(offset, size);
            float door = LivestockPenFenceRules.DoorwayWidth(size.x);
            float doorX = LivestockPenFenceRules.DoorwayCenterX(offset.x, size.x);
            float bottomY = offset.y - size.y * 0.5f;

            int bottomRails = 0;
            foreach (LivestockPenFenceRules.Rail rail in rails)
            {
                if (!Mathf.Approximately(rail.Center.y, bottomY))
                {
                    continue;
                }

                bottomRails++;
                float railLeft = rail.Center.x - rail.Size.x * 0.5f;
                float railRight = rail.Center.x + rail.Size.x * 0.5f;
                bool overlapsDoor = railRight > doorX - door * 0.5f + 0.0001f
                                    && railLeft < doorX + door * 0.5f - 0.0001f;

                Assert.IsFalse(overlapsDoor, "A bottom rail crosses the doorway and blocks the way in.");
            }

            if (expectedStubs >= 0)
            {
                Assert.AreEqual(expectedStubs, bottomRails, "Unexpected number of bottom rails.");
            }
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

        /// <summary>
        /// The fence was invisible on its first play: colliders and no sprite, so the owner walked
        /// the whole perimeter without finding the opening. The drawn rail has to be the same
        /// rectangle as the one that blocks, or the fence lies about where it is.
        /// </summary>
        [Test]
        public void TheDrawnRailIsTheSameRectangleAsTheOneThatBlocks()
        {
            string src = System.IO.File.ReadAllText(
                "Assets/Scripts/Farm/LivestockPenFenceColliderBridge.cs");

            StringAssert.Contains("AddComponent<SpriteRenderer>()", src, "The rail is not drawn at all.");
            StringAssert.Contains("localScale = new Vector3(rail.Size.x, rail.Size.y, 1f)", src,
                "The rail's shape must come from its transform, so sprite and collider cannot disagree.");
            StringAssert.Contains("box.size = Vector2.one", src,
                "With the shape in the transform, the collider is a unit box; sizing it twice would double-scale it.");
        }

        /// <summary>
        /// Drawn above the pen floor it stands on, behind the animal proxies so a fence rail never
        /// hides an animal the player is trying to reach.
        /// </summary>
        [Test]
        public void TheFenceDrawsBetweenThePenFloorAndTheAnimals()
        {
            int fence = ReadSortingOrder(
                "Assets/Scripts/Farm/LivestockPenFenceColliderBridge.cs", "FenceSortingOrder = ");
            int penFloor = ReadSortingOrder("Assets/Scripts/City/BuildingSystem.cs", "sr.sortingOrder = ");
            int animals = ReadSortingOrder(
                "Assets/Scripts/Farm/LivestockPenWorldSlotsController.cs", "sr.sortingOrder = ");

            Assert.Greater(fence, penFloor, "The fence would be hidden under the pen floor.");
            Assert.Less(fence, animals, "The fence would draw over the animals and hide them.");
        }

        private static int ReadSortingOrder(string path, string marker)
        {
            string src = System.IO.File.ReadAllText(path);
            int at = src.IndexOf(marker, System.StringComparison.Ordinal);
            Assert.Greater(at, -1, "Could not find '" + marker + "' in " + path + "; this test needs updating.");

            int start = at + marker.Length;
            int end = src.IndexOf(';', start);
            return int.Parse(src.Substring(start, end - start).Trim());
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
