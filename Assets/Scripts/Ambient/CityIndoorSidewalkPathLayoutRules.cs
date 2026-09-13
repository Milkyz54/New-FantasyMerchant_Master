using System.Collections.Generic;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac2 — shop-lane patrol bounds and walkway waypoints (CityIndoor commercial zone).</summary>
    public static class CityIndoorSidewalkPathLayoutRules
    {
        public const string SidewalkPathsRootName = "SidewalkPaths";

        public static Bounds GetShopLaneWorldBounds()
        {
            Vector3 center = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.ShopLaneLocalOffset;
            return new Bounds(center, CityIndoorCommercialZoneLayoutRules.ShopLaneScale);
        }

        public static IReadOnlyList<Vector3[]> GetMarketRowWaypointPaths()
        {
            const float leftX = -32f;
            const float rightX = -6f;
            return new[]
            {
                new[] { new Vector3(leftX, 3f, 0f), new Vector3(rightX, 3f, 0f) },
                new[] { new Vector3(leftX, -2f, 0f), new Vector3(rightX, -2f, 0f) },
                new[] { new Vector3(leftX, -7f, 0f), new Vector3(rightX, -7f, 0f) }
            };
        }

        public static bool IsInsideShopLane(Vector3 worldPosition)
        {
            Bounds lane = GetShopLaneWorldBounds();
            Vector2 p = worldPosition;
            return p.x >= lane.min.x && p.x <= lane.max.x && p.y >= lane.min.y && p.y <= lane.max.y;
        }
    }
}
