using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>B-1b: rare watering-can 1×3 line (horizontal or vertical through the interacted cell).</summary>
    public static class WateringCanAreaRules
    {
        public const int RareLineLength = 3;

        public static bool UsesAreaWatering(string equippedToolId) =>
            WateringCanToolRules.IsRareWateringCanItemId(equippedToolId);

        public static Vector2Int CellOf(Vector3 worldPos) =>
            new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));

        public static List<Vector2Int> ResolveLineCells(Vector2Int center, Func<Vector2Int, bool> isWaterableCell)
        {
            if (isWaterableCell == null)
            {
                return new List<Vector2Int>();
            }

            List<Vector2Int> horizontal = CollectAxisLine(center, new Vector2Int(1, 0), isWaterableCell);
            List<Vector2Int> vertical = CollectAxisLine(center, new Vector2Int(0, 1), isWaterableCell);
            return horizontal.Count >= vertical.Count ? horizontal : vertical;
        }

        private static List<Vector2Int> CollectAxisLine(
            Vector2Int center,
            Vector2Int axisStep,
            Func<Vector2Int, bool> isWaterableCell)
        {
            var ranked = new List<(int distance, Vector2Int cell)>();
            for (int offset = -1; offset <= 1; offset++)
            {
                Vector2Int cell = center + axisStep * offset;
                if (isWaterableCell(cell))
                {
                    ranked.Add((Mathf.Abs(offset), cell));
                }
            }

            ranked.Sort((a, b) => a.distance.CompareTo(b.distance));
            var line = new List<Vector2Int>(Mathf.Min(RareLineLength, ranked.Count));
            for (int i = 0; i < ranked.Count && line.Count < RareLineLength; i++)
            {
                line.Add(ranked[i].cell);
            }

            return line;
        }
    }
}
