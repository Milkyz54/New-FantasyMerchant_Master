using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// §NC — where the player stands when a zone sends them back to Main: just in front of the gate
    /// they went through, not wherever the scene happened to leave them.
    ///
    /// The anchor must clear the gate's own trigger. Landing on it would re-enter the zone
    /// immediately, so the player is offset back toward the middle of the map.
    /// </summary>
    public static class ZoneReturnAnchorRules
    {
        public const string CommerceGateName = "CommerceHubGate";
        public const string ForestGateName = "ForestZoneGate";

        /// <summary>Gate half-height 1.0 + body radius 0.5 + margin.</summary>
        public const float GateClearance = 2f;

        /// <summary>
        /// A drift this large in one frame is a teleport, not walking: at base speed 4 a hero covers
        /// about 0.07 units per frame. Used to tell "another bridge moved the player" apart from
        /// "the player is walking away", so holding the arrival point never fights their input.
        /// </summary>
        public const float SnapBackRadius = 2f;

        public static bool ShouldSnapBack(Vector3 current, Vector3 target, float snapBackRadius)
        {
            return Vector3.Distance(current, target) > Mathf.Max(0.01f, snapBackRadius);
        }

        public static Vector3 ResolveInFrontOfGate(Vector3 gateWorld, float clearance)
        {
            float c = Mathf.Max(0.1f, clearance);

            // Step back toward the middle of the map, which is the side the player came from.
            if (gateWorld.x > 0f)
            {
                return new Vector3(gateWorld.x - c, gateWorld.y, 0f);
            }

            if (gateWorld.x < 0f)
            {
                return new Vector3(gateWorld.x + c, gateWorld.y, 0f);
            }

            return new Vector3(gateWorld.x, gateWorld.y - c, 0f);
        }

        /// <summary>
        /// True when the player standing on the anchor does not overlap the gate trigger — otherwise
        /// arriving on Main would warp them straight back into the zone they just left.
        /// </summary>
        public static bool ClearsGateTrigger(
            Vector3 gateWorld,
            Vector3 anchor,
            Vector2 triggerWorldSize,
            float bodyRadius)
        {
            float dx = Mathf.Abs(anchor.x - gateWorld.x);
            float dy = Mathf.Abs(anchor.y - gateWorld.y);
            float r = Mathf.Max(0f, bodyRadius);

            return dx > triggerWorldSize.x * 0.5f + r
                || dy > triggerWorldSize.y * 0.5f + r;
        }
    }
}
