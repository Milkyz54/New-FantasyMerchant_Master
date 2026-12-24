using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-B — hook เดียวจาก <see cref="FantasyMerchant.Combat.Dungeon.EnemyChaseAI"/>.</summary>
    public static class EnemyMovementBlockingBridge
    {
        public static Vector2 ClampPosition(Rigidbody2D body, Vector2 desired)
        {
            // It comes up to the hero, not into them; its blows reach further than that.
            if (body != null && WorldBodies.WalksIntoHero(body.gameObject, body.position, desired))
            {
                return body.position;
            }

            if (body == null || !WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return desired;
            }

            Collider2D col = body.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(body, col);
            return WorldMovementBlockingRules.ResolveMovement(
                body.position,
                desired,
                radius,
                body.gameObject.GetInstanceID(),
                col);
        }
    }
}
