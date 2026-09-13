using FantasyMerchant.World;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC regression — an actor standing inside blocking geometry must be able to walk out.
    /// Before these rules the clamp rewrote Rigidbody2D.position back to a blocked "safe" cell every
    /// physics step, which cancelled the pending MovePosition and froze WASD movement completely.
    /// </summary>
    public class WorldMovementStuckEscapeRulesTests
    {
        [Test]
        public void AllowMoveWhileStuck_OriginBlocked_AllowsMove()
        {
            Assert.IsTrue(WorldMovementStuckEscapeRules.AllowMoveWhileStuck(true));
        }

        [Test]
        public void AllowMoveWhileStuck_OriginFree_KeepsBlocking()
        {
            Assert.IsFalse(WorldMovementStuckEscapeRules.AllowMoveWhileStuck(false),
                "A free origin must keep the normal blocking behaviour (no walk-through).");
        }

        [Test]
        public void ShouldPinToSafePosition_CurrentBlockedSafeFree_Pins()
        {
            Assert.IsTrue(WorldMovementStuckEscapeRules.ShouldPinToSafePosition(true, false),
                "Normal safety net: pushed into geometry with a valid safe cell must snap back.");
        }

        [Test]
        public void ShouldPinToSafePosition_BothBlocked_ReleasesClamp()
        {
            Assert.IsFalse(WorldMovementStuckEscapeRules.ShouldPinToSafePosition(true, true),
                "Pinning to a blocked safe cell hard-locks the actor — the clamp must release.");
        }

        [Test]
        public void ShouldPinToSafePosition_CurrentFree_DoesNotPin()
        {
            Assert.IsFalse(WorldMovementStuckEscapeRules.ShouldPinToSafePosition(false, false));
            Assert.IsFalse(WorldMovementStuckEscapeRules.ShouldPinToSafePosition(false, true));
        }
    }
}
