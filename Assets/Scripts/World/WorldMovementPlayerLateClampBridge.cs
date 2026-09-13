using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — safety net if another system moves the player into a blocked cell.</summary>
    [DefaultExecutionOrder(500)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementPlayerLateClampBridge : MonoBehaviour
    {
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private Vector2 lastSafePosition;
        private float bodyRadius = WorldMovementBlockingRules.DefaultBodyRadius;

        public static void EnsureOnPlayer(GameObject player)
        {
            if (player == null || player.GetComponent<WorldMovementPlayerLateClampBridge>() != null)
            {
                return;
            }

            player.AddComponent<WorldMovementPlayerLateClampBridge>();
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

        private void LateUpdate()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (PlayerPositionMainLateApplyBridge.HasPendingRestore)
            {
                return;
            }

            if (body == null)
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
                return;
            }

            lastSafePosition = current;
        }
    }
}
