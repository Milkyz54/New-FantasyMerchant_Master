using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Full-map FarmZone collider on Main — matches play-area bounds used by movement.</summary>
    public static class MainSceneFarmZoneLayoutRules
    {
        public const string FarmZoneObjectName = "FarmZone";

        public static void ApplyFullMainPlayArea(BoxCollider2D collider)
        {
            if (collider == null)
            {
                return;
            }

            Bounds bounds = WorldMovementMainPlayAreaLayoutRules.DefaultPlayBounds;
            collider.isTrigger = true;
            collider.size = new Vector2(bounds.size.x, bounds.size.y);
            collider.transform.position = bounds.center;
        }
    }
}
