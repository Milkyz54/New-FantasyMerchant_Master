using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// §NC — where the player stands after going through any gate: straight before the gate of that name on the
    /// other side, not wherever the scene happened to leave them.
    ///
    /// Every gate is a building that is walked up to from below, so "before it" is always a step down from the spot
    /// where it is used. The anchor must clear the gate's own trigger. Landing on it would re-enter the zone immediately.
    /// </summary>
    public static class ZoneReturnAnchorRules
    {
        public const string CommerceGateName = "CommerceHubGate";
        public const string ForestGateName = "ForestZoneGate";

        public const string DungeonGateName = "DungeonGate";

        /// <summary>Half the height of the deepest trigger (the lake temple, 1.5) + body radius 0.5 + margin.</summary>
        public const float GateClearance = 2.2f;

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

        public static Vector3 ResolveInFrontOfGate(Vector3 gateWorld) => ResolveInFrontOfGate(gateWorld, GateClearance);

        public static Vector3 ResolveInFrontOfGate(Vector3 gateWorld, float clearance)
        {
            return new Vector3(gateWorld.x, gateWorld.y - Mathf.Max(0.1f, clearance), 0f);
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
