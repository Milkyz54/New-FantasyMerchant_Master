using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-C — hook เดียวจาก <see cref="FantasyMerchant.NPC.ShopNpcWander"/>.</summary>
    public static class NpcMovementBlockingBridge
    {
        public static Vector3 ClampPosition(Transform actor, Vector3 from, Vector3 desired)
        {
            if (actor == null)
            {
                return desired;
            }

            if (WorldBodies.WalksIntoHero(actor.gameObject, from, desired))
            {
                return from; // waits for the hero to pass
            }

            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return desired;
            }

            Vector2 resolved = WorldMovementBlockingRules.ResolveMovement(
                new Vector2(from.x, from.y),
                new Vector2(desired.x, desired.y),
                WorldMovementBlockingRules.DefaultBodyRadius,
                actor.gameObject.GetInstanceID(),
                actor.GetComponent<Collider2D>());

            return new Vector3(resolved.x, resolved.y, desired.z);
        }
    }
}
