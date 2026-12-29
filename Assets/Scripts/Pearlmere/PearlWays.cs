using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>The way from one place of the city to another, round everything that is in the way: for its people, who swim by themselves.</summary>
    public static class PearlWays
    {
        private const float Step = .5f, Shoulders = .45f;
        private static bool[] free;
        private static int[] before;
        private static int wide, high;

        /// <summary>Looks once at every spot of the city. Called while it is built, so nobody waits for it later.</summary>
        public static void Learn()
        {
            if (free != null) return;
            wide = Mathf.CeilToInt(PearlMap.Painted.width / Step) + 1;
            high = Mathf.CeilToInt(PearlMap.Painted.height / Step) + 1;
            free = new bool[wide * high];
            before = new int[free.Length];
            for (int i = 0; i < free.Length; i++) free[i] = PearlMap.Open(Spot(i), Shoulders);
        }

        private static Vector2 Spot(int i) => PearlMap.Painted.min + new Vector2(i % wide, i / wide) * Step;

        private static int Cell(Vector2 at)
        {
            Vector2 u = (at - PearlMap.Painted.min) / Step;
            return Mathf.Clamp(Mathf.RoundToInt(u.x), 0, wide - 1) + Mathf.Clamp(Mathf.RoundToInt(u.y), 0, high - 1) * wide;
        }

        /// <summary>Whether one can go straight from here to there.</summary>
        public static bool Clear(Vector2 from, Vector2 to)
        {
            if (PearlMap.InHall(from) || PearlMap.InHall(to)) return PearlMap.InHall(from) == PearlMap.InHall(to);
            Learn();
            int n = Mathf.CeilToInt((to - from).magnitude / .3f);
            for (int i = 1; i < n; i++) if (!free[Cell(Vector2.Lerp(from, to, i / (float)n))]) return false;
            return true;
        }

        /// <summary>The corners of the way there, the place itself last. Where there is no way, straight on.</summary>
        public static Vector2[] Find(Vector2 from, Vector2 to)
        {
            if (Clear(from, to)) return new[] { to };
            int start = Nearest(from), goal = Nearest(to);
            if (start < 0 || goal < 0) return new[] { to };
            // From the goal outwards, until somebody stands at the start: then every spot knows the next one.
            for (int i = 0; i < before.Length; i++) before[i] = -1;
            var next = new Queue<int>();
            before[goal] = goal;
            next.Enqueue(goal);
            while (next.Count > 0 && before[start] < 0)
            {
                int one = next.Dequeue(), x = one % wide, y = one / wide;
                for (int k = 0; k < 8; k++)
                {
                    int dx = k < 4 ? (k == 0 ? 1 : k == 1 ? -1 : 0) : k % 2 * 2 - 1, dy = k < 4 ? (k == 2 ? 1 : k == 3 ? -1 : 0) : k < 6 ? 1 : -1, u = x + dx, v = y + dy;
                    if (u < 0 || v < 0 || u >= wide || v >= high) continue;
                    int to_ = u + v * wide;
                    if (before[to_] >= 0 || !free[to_] || dx != 0 && dy != 0 && (!free[u + y * wide] || !free[x + v * wide])) continue;
                    before[to_] = one;
                    next.Enqueue(to_);
                }
            }
            if (before[start] < 0) return new[] { to };
            var line = new List<Vector2>();
            for (int one = start; one != goal; one = before[one]) line.Add(Spot(one));
            line.Add(to);
            // Only the corners: from each spot to the farthest one that can be seen from it.
            var way = new List<Vector2>();
            Vector2 at = from;
            for (int i = 0; i < line.Count;)
            {
                int far = i;
                for (int k = line.Count - 1; k > i; k -= Mathf.Max(1, (k - i) / 8))
                    if (Clear(at, line[k])) { far = k; break; }
                way.Add(at = line[far]);
                i = far + 1;
            }
            return way.ToArray();
        }

        private static int Nearest(Vector2 at)
        {
            int middle = Cell(at), best = -1;
            if (free[middle]) return middle;
            float near = float.MaxValue;
            for (int dy = -5; dy <= 5; dy++)
                for (int dx = -5; dx <= 5; dx++)
                {
                    int x = middle % wide + dx, y = middle / wide + dy;
                    if (x < 0 || y < 0 || x >= wide || y >= high || !free[x + y * wide]) continue;
                    float far = (Spot(x + y * wide) - at).sqrMagnitude;
                    if (far < near) (near, best) = (far, x + y * wide);
                }
            return best;
        }
    }
}
