using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — procedural house on Main (Y offset) uses its own floor bounds.</summary>
    public static class WorldMovementHouseInteriorScopeRules
    {
        public static bool TryGetInteriorBounds(out Bounds bounds)
        {
            bounds = default;
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior == null || !interior.IsInsideHouse)
            {
                return false;
            }

            GameObject runtime = GameObject.Find("HouseInterior_Runtime");
            if (runtime == null)
            {
                return false;
            }

            Transform floor = runtime.transform.Find("Floor");
            if (floor == null)
            {
                return false;
            }

            bounds = WorldMovementTransformBoundsRules.BuildWorldBounds(floor);
            return bounds.size.x > 0.1f && bounds.size.y > 0.1f;
        }
    }
}
