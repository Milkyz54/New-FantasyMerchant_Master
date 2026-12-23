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

        private const int Columns = 5;
        public const float PavementWidth = 3.8f;

        /// <summary>The middle of each street, just below the row of shops it serves.</summary>
        private const float StreetBelowShopFront = 2.2f;
        private static readonly float[] RowOffset = BuildRowOffsets();
        public static int Capacity => RowOffset.Length * Columns * 2;

        private static float[] BuildRowOffsets()
        {
            var offsets = new float[CityIndoorCommercialZoneLayoutRules.ShopRows];
            for (int i = 0; i < offsets.Length; i++)
                offsets[i] = CityIndoorCommercialZoneLayoutRules.ShopFrontY(i) - StreetBelowShopFront
                    - CityIndoorCommercialZoneLayoutRules.ZoneCenter.y
                    - CityIndoorCommercialZoneLayoutRules.ShopLaneLocalOffset.y;
            return offsets;
        }

        private static Vector3[] Row(Bounds lane, int row)
        {
            float y = lane.center.y + RowOffset[row];
            return new[] { new Vector3(lane.min.x, y), new Vector3(lane.max.x - 2f, y) };
        }

        public static IReadOnlyList<Vector3[]> GetMarketRowWaypointPaths()
        {
            Bounds lane = GetShopLaneWorldBounds();
            return new[] { Row(lane, 0), Row(lane, 1), Row(lane, 2) };
        }

        // Fill all streets before adding a second parallel file. Keep a gap for 1-unit sprites.
        // The first file walks along the shop windows, the second along the far kerb.
        public static Bounds GetPatrolSlot(Bounds lane, int index)
        {
            Vector3[] row = Row(lane, index % RowOffset.Length);
            int group = index / RowOffset.Length;
            float width = (row[1].x - row[0].x) / Columns;
            float x = row[0].x + (group % Columns + 0.5f) * width;
            float y = row[0].y + ((group / Columns) % 2 == 0 ? 1.2f : -1.2f);
            return new Bounds(new Vector3(x, y), new Vector3(width - 1.5f, 0.2f, 0f));
        }

        public static float StreetCenter(float y)
        {
            float center = GetShopLaneWorldBounds().center.y;
            float nearest = center + RowOffset[0];
            foreach (float offset in RowOffset)
                if (Mathf.Abs(center + offset - y) < Mathf.Abs(nearest - y)) nearest = center + offset;
            return nearest;
        }

        public static bool TryShopStop(Bounds slot, out Vector3 stop)
        {
            stop = default;
            float best = float.PositiveInfinity;
            foreach (var shop in ShopInteriorRegistry.Interiors)
            {
                if (!CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition(shop.DoorName, out var door)) continue;
                float dy = door.y - slot.center.y;
                if (Mathf.Abs(dy) > 2.1f) continue;
                // Stand beside the entrance, never on its interaction point.
                float x = Mathf.Clamp(door.x + (slot.center.x < door.x ? -1.4f : 1.4f), slot.min.x, slot.max.x);
                float gap = Mathf.Abs(x - door.x);
                if (gap < 1.2f || gap > 2.2f || gap >= best) continue;
                best = gap;
                stop = new Vector3(x, slot.center.y + Mathf.Sign(dy) * slot.extents.y);
            }
            return best < float.PositiveInfinity;
        }

        public static bool IsInsideShopLane(Vector3 worldPosition)
        {
            Bounds lane = GetShopLaneWorldBounds();
            Vector2 p = worldPosition;
            return p.x >= lane.min.x && p.x <= lane.max.x && p.y >= lane.min.y && p.y <= lane.max.y;
        }
    }
}
