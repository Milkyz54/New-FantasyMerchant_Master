using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — after PlayerController FixedUpdate, snap back if inside blocked geometry.</summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementPlayerFixedClampBridge : MonoBehaviour
    {
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private Vector2 lastSafePosition;
        private float bodyRadius = WorldMovementBlockingRules.DefaultBodyRadius;

        public static void EnsureOnPlayer(GameObject player)
        {
            if (player == null || player.GetComponent<WorldMovementPlayerFixedClampBridge>() != null)
            {
                return;
            }

            player.AddComponent<WorldMovementPlayerFixedClampBridge>();
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            bodyRadius = WorldMovementBlockingRules.ResolveBodyRadius(body, bodyCollider);
            lastSafePosition = body != null ? body.position : (Vector2)transform.position;
        }

        /// <summary>Tests / post-load restore — accept a teleported position as the new safe cell.</summary>
        public void SyncSafePosition(Vector2 worldPosition)
        {
            lastSafePosition = worldPosition;
            if (body != null)
            {
                body.position = worldPosition;
            }

            transform.position = worldPosition;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }

            Physics2D.SyncTransforms();
        }

        private void FixedUpdate()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking() || body == null)
            {
                return;
            }

            if (PlayerPositionMainLateApplyBridge.HasPendingRestore)
            {
                return;
            }

            Vector2 current = body.position;
            int selfId = gameObject.GetInstanceID();
            if (WorldMovementBlockingRules.WouldBlockPosition(current, bodyRadius, selfId, bodyCollider))
            {
                if (!WorldMovementStuckEscapeRules.ShouldPinToSafePosition(
                    true,
                    WorldMovementBlockingRules.WouldBlockPosition(
                        lastSafePosition, bodyRadius, selfId, bodyCollider)))
                {
                    return;
                }

                body.position = lastSafePosition;
                transform.position = lastSafePosition;
                body.linearVelocity = Vector2.zero;
                Physics2D.SyncTransforms();
                return;
            }

            lastSafePosition = current;
        }
    }
}
