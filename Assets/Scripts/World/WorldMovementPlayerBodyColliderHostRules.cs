using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC regression guard — the hero's movement collider must live on the same GameObject that
    /// carries tag "Player". Every world interaction (warp gates, shop doors, house/well/pickups)
    /// filters <c>OnTriggerEnter2D</c> with <c>other.CompareTag("Player")</c>, so a body collider
    /// parked on an untagged child object silently kills all of them: the trigger fires, the tag
    /// check fails, no interaction candidate is registered and [E]/[F] do nothing.
    /// </summary>
    public static class WorldMovementPlayerBodyColliderHostRules
    {
        /// <summary>Child object used by the first NC iteration to host the body circle.</summary>
        public const string LegacyBodyChildName = "MovementBodyCircle";

        public const float BodyRadius = 0.4f;

        /// <summary>
        /// True when <paramref name="bodyCollider"/> is visible to tag-filtered trigger callbacks,
        /// i.e. it sits on the tagged player root instead of a child.
        /// </summary>
        public static bool IsInteractionVisibleHost(GameObject player, Collider2D bodyCollider)
        {
            return player != null
                && bodyCollider != null
                && bodyCollider.gameObject == player;
        }

        /// <summary>
        /// Hosts the round body shape on the player root (avoids box-corner snag) while keeping the
        /// collider on the tagged object so interactions keep working.
        /// </summary>
        public static CircleCollider2D EnsureBodyColliderOnRoot(GameObject player)
        {
            if (player == null)
            {
                return null;
            }

            BoxCollider2D box = player.GetComponent<BoxCollider2D>();
            if (box != null && !box.isTrigger)
            {
                box.enabled = false;
            }

            DisableLegacyBodyChild(player);

            CircleCollider2D circle = player.GetComponent<CircleCollider2D>();
            if (circle == null)
            {
                circle = player.AddComponent<CircleCollider2D>();
            }

            circle.isTrigger = false;
            circle.radius = BodyRadius;
            circle.enabled = true;
            return circle;
        }

        /// <summary>Neutralises a body collider left on the legacy child without destroying the object.</summary>
        public static void DisableLegacyBodyChild(GameObject player)
        {
            if (player == null)
            {
                return;
            }

            Transform legacy = player.transform.Find(LegacyBodyChildName);
            if (legacy == null)
            {
                return;
            }

            Collider2D[] cols = legacy.GetComponents<Collider2D>();
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i] != null)
                {
                    cols[i].enabled = false;
                }
            }
        }
    }
}
