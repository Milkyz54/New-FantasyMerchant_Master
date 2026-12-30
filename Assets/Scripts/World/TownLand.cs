using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>What the people of a town have to know about it: where feet can go, and where their own pictures come from.</summary>
    public abstract class TownLand
    {
        private TownWays ways;

        /// <summary>The ways round everything that is in the way.</summary>
        public TownWays Ways => ways ??= new TownWays(this);

        /// <summary>All of the town that is painted and walked in.</summary>
        public abstract Rect Painted { get; }

        /// <summary>Whether somebody can stand here.</summary>
        public abstract bool Open(Vector2 at, float margin = .35f);

        /// <summary>Whether this is inside a room, which lies apart from the streets.</summary>
        public abstract bool Within(Vector2 at);

        /// <summary>Whether these two are in the same room, or both out of doors.</summary>
        public abstract bool Together(Vector2 one, Vector2 other);

        public abstract TownArt Art { get; }

        /// <summary>With which letters the pictures of its people begin.</summary>
        public abstract string Folk { get; }

        /// <summary>True where they have feet: one picture to stand, two to step and one to breathe. The others swim, and always move.</summary>
        public virtual bool Walks => false;

        /// <summary>How many of the town's own seconds went by since the last picture.</summary>
        public abstract float Step { get; }

        /// <summary>Whether the way between two places is free.</summary>
        public bool Way(Vector2 from, Vector2 to)
        {
            int n = Mathf.CeilToInt((to - from).magnitude / .4f);
            for (int i = 1; i <= n; i++) if (!Open(Vector2.Lerp(from, to, i / (float)n))) return false;
            return true;
        }

        /// <summary>Room for one more beside somebody who stands here: on their left if there is any.</summary>
        public Vector2 Beside(Vector2 at)
        {
            foreach (var step in new Vector2[] { new(-1.5f, -.2f), new(1.5f, -.2f), new(-1.1f, 1.1f), new(1.1f, 1.1f), new(-1.1f, -1.1f), new(1.1f, -1.1f), new(0f, 1.6f), new(0f, -1.6f) })
                if (Open(at + step, .3f)) return at + step;
            return at + new Vector2(-1.5f, -.2f);
        }
    }

    /// <summary>The way from one place of a town to another, round everything that is in the way: for its people, who go by themselves.</summary>
    public sealed class TownWays
    {
        private const float Step = .5f, Shoulders = .45f;
        private readonly TownLand land;
        private bool[] free;
        private int[] before;
        private int wide, high;

        public TownWays(TownLand land) => this.land = land;

        /// <summary>Looks once at every spot of the town. Called while it is built, so nobody waits for it later.</summary>
        public void Learn()
        {
            if (free != null) return;
            wide = Mathf.CeilToInt(land.Painted.width / Step) + 1;
            high = Mathf.CeilToInt(land.Painted.height / Step) + 1;
            free = new bool[wide * high];
            before = new int[free.Length];
            for (int i = 0; i < free.Length; i++) free[i] = land.Open(Spot(i), Shoulders);
        }

        private Vector2 Spot(int i) => land.Painted.min + new Vector2(i % wide, i / wide) * Step;

        private int Cell(Vector2 at)
        {
            Vector2 u = (at - land.Painted.min) / Step;
            return Mathf.Clamp(Mathf.RoundToInt(u.x), 0, wide - 1) + Mathf.Clamp(Mathf.RoundToInt(u.y), 0, high - 1) * wide;
        }

        /// <summary>Whether one can go straight from here to there.</summary>
        public bool Clear(Vector2 from, Vector2 to)
        {
            if (land.Within(from) || land.Within(to)) return land.Together(from, to);
            Learn();
            int n = Mathf.CeilToInt((to - from).magnitude / .3f);
            for (int i = 1; i < n; i++) if (!free[Cell(Vector2.Lerp(from, to, i / (float)n))]) return false;
            return true;
        }

        /// <summary>The corners of the way there, the place itself last. Where there is no way, straight on.</summary>
        public Vector2[] Find(Vector2 from, Vector2 to)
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

        private int Nearest(Vector2 at)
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
