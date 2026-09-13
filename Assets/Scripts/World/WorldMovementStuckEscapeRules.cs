namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC — escape rules for an actor whose current cell is already inside blocking geometry.
    /// Without them the blocking chain hard-locks: <see cref="WorldMovementBlockingRules.ResolveMovement"/>
    /// returns the origin when every candidate cell is blocked, and the player clamps rewrite
    /// <c>Rigidbody2D.position</c> back to a safe cell that is itself blocked — which cancels the
    /// pending MovePosition, so the actor can never walk out (saves made while NC was paused can
    /// place the hero inside a building collider).
    /// </summary>
    public static class WorldMovementStuckEscapeRules
    {
        /// <summary>Allow the requested move when the origin cell is already blocked, so the actor
        /// can walk out of geometry instead of being frozen inside it.</summary>
        public static bool AllowMoveWhileStuck(bool originBlocked)
        {
            return originBlocked;
        }

        /// <summary>Pin back to the last safe cell only when that cell is actually safe. If both the
        /// current and the remembered cell are blocked, releasing the clamp is the only way out.</summary>
        public static bool ShouldPinToSafePosition(bool currentBlocked, bool safePositionBlocked)
        {
            return currentBlocked && !safePositionBlocked;
        }
    }
}
