using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — hook เดียวจาก <see cref="FantasyMerchant.Player.PlayerController"/>.</summary>
    public static class PlayerMovementBlockingBridge
    {
        public static Vector2 ResolvePosition(Rigidbody2D body, Vector2 delta)
        {
            if (body == null)
            {
                return Vector2.zero;
            }

            Vector2 from = body.position;
            Vector2 to = WorldBodies.Keep(from, from + delta); // people, animals, monsters and bosses, in the dungeon too
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return to;
            }

            Collider2D col = body.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(body, col);
            Vector2 reached = WorldMovementBlockingRules.ResolveMovement(
                from,
                to,
                radius,
                body.gameObject.GetInstanceID(),
                col);
            // Led along a wall, but into somebody: stand still.
            return WorldBodies.Keep(from, reached) == reached ? reached : from;
        }
    }
}
