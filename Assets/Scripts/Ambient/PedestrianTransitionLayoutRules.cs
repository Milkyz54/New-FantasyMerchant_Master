using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — entry/exit points for gradual pedestrian transitions (walk home / stroll in).</summary>
    public static class PedestrianTransitionLayoutRules
    {
        public const float StaggerSeconds = 0.5f;
        public const float WalkSpeed = 1.15f;
        public const float FadePerSecond = 1.8f;
        public const float ExitBeyondLaneX = 3f;

        public static Vector3 GetExitWorldPoint(Bounds shopLane, int slotIndex)
        {
            float y = shopLane.center.y + ((slotIndex % 5) - 2f) * 1.2f;
            y = Mathf.Clamp(y, shopLane.min.y, shopLane.max.y);
            return new Vector3(shopLane.min.x - ExitBeyondLaneX, y, 0f);
        }

        public static Vector3 GetEntryWorldPoint(Bounds shopLane, int slotIndex)
        {
            float y = shopLane.center.y + ((slotIndex % 7) - 3f) * 1.4f;
            y = Mathf.Clamp(y, shopLane.min.y, shopLane.max.y);
            return new Vector3(shopLane.min.x - ExitBeyondLaneX, y, 0f);
        }
    }
}
