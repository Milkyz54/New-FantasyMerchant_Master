using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The line round the ground of a town, from a measure that says how far a place is from the water: below 0 one stands in it. The lines are closed, and
    /// the first of them lies round everything, so that together they are one wall with holes in the shape of the land.
    /// </summary>
    public static class TownShore
    {
        private const float Net = .5f, Hand = .05f;

        // The corners of a square, going round from the lower left one, and which lines go through it for every choice of free corners. The sides are
        // numbered the same way: 0 below, 1 on the right, 2 above, 3 on the left. Free ground lies on the left of a line.
        private static readonly int[,] Corner = { { 0, 0 }, { 1, 0 }, { 1, 1 }, { 0, 1 } };
        private static readonly (int From, int To)[][] Through =
        {
            new (int, int)[0], new[] { (0, 3) }, new[] { (1, 0) }, new[] { (1, 3) }, new[] { (2, 1) }, new[] { (0, 3), (2, 1) }, new[] { (2, 0) }, new[] { (2, 3) },
            new[] { (3, 2) }, new[] { (0, 2) }, new[] { (1, 0), (3, 2) }, new[] { (1, 2) }, new[] { (3, 1) }, new[] { (0, 1) }, new[] { (3, 0) }, new (int, int)[0],
        };

        public static List<Vector2[]> Lines(Func<Vector2, float> free, Rect land)
        {
            Vector2 low = land.min - Vector2.one * 1.25f;
            int wide = Mathf.CeilToInt((land.width + 2.5f) / Net) + 1, high = Mathf.CeilToInt((land.height + 2.5f) / Net) + 1;
            var dry = new float[wide * high];
            Vector2 Spot(int x, int y) => low + new Vector2(x, y) * Net;
            for (int y = 0; y < high; y++) for (int x = 0; x < wide; x++) dry[y * wide + x] = x == 0 || y == 0 || x == wide - 1 || y == high - 1 ? -1f : free(Spot(x, y));
            Vector2 Cut(int x0, int y0, int x1, int y1)
            {
                float a = dry[y0 * wide + x0], b = dry[y1 * wide + x1];
                return Vector2.Lerp(Spot(x0, y0), Spot(x1, y1), a / (a - b));
            }
            // Every side has a number of its own, whichever of its two squares asks: the corner it begins at, twice, and one more when it goes up.
            int Side(int side, int x, int y) => side switch { 0 => (y * wide + x) * 2, 1 => (y * wide + x + 1) * 2 + 1, 2 => ((y + 1) * wide + x) * 2, _ => (y * wide + x) * 2 + 1 };
            Vector2 Point(int side, int x, int y) => side switch { 0 => Cut(x, y, x + 1, y), 1 => Cut(x + 1, y, x + 1, y + 1), 2 => Cut(x, y + 1, x + 1, y + 1), _ => Cut(x, y, x, y + 1) };
            var next = new Dictionary<int, (int To, Vector2 At)>();
            for (int y = 0; y < high - 1; y++)
                for (int x = 0; x < wide - 1; x++)
                {
                    int code = 0;
                    for (int k = 0; k < 4; k++) if (dry[(y + Corner[k, 1]) * wide + x + Corner[k, 0]] > 0f) code |= 1 << k;
                    foreach (var (from, to) in Through[code]) next[Side(from, x, y)] = (Side(to, x, y), Point(from, x, y));
                }
            Rect all = Rect.MinMaxRect(low.x - 3f, low.y - 3f, land.xMax + 4f, land.yMax + 4f);
            var walls = new List<Vector2[]> { new[] { all.min, new Vector2(all.xMax, all.yMin), all.max, new Vector2(all.xMin, all.yMax) } };
            while (next.Count > 0)
            {
                int start = 0;
                foreach (int one in next.Keys) { start = one; break; }
                var line = new List<Vector2>();
                for (int at = start; next.TryGetValue(at, out var step); at = step.To)
                {
                    next.Remove(at);
                    line.Add(step.At);
                }
                if (line.Count > 3 && Plain(line) is { Length: > 2 } wall) walls.Add(wall);
            }
            return walls;
        }

        // The same line with fewer corners, nowhere farther from the old one than a hand's breadth.
        private static Vector2[] Plain(List<Vector2> line)
        {
            int far = 0;
            for (int i = 1; i < line.Count; i++) if ((line[i] - line[0]).sqrMagnitude > (line[far] - line[0]).sqrMagnitude) far = i;
            var keep = new bool[line.Count];
            keep[0] = keep[far] = true;
            line.Add(line[0]);
            Thin(0, far);
            Thin(far, line.Count - 1);
            var left = new List<Vector2>();
            for (int i = 0; i < keep.Length; i++) if (keep[i]) left.Add(line[i]);
            return left.ToArray();

            void Thin(int a, int b)
            {
                if (b - a < 2) return;
                int most = -1;
                float off = Hand;
                Vector2 way = line[b] - line[a];
                for (int i = a + 1; i < b; i++)
                {
                    Vector2 to = line[i] - line[a];
                    float now = (to - way * (way.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(to, way) / way.sqrMagnitude) : 0f)).magnitude;
                    if (now > off) (off, most) = (now, i);
                }
                if (most < 0) return;
                keep[most] = true;
                Thin(a, most);
                Thin(most, b);
            }
        }
    }
}
