using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// Where feet can go in Plumhollow. One measure for everybody: the walls that stop the hero are its edge (<see cref="Walls"/>), and the people of the
    /// town ask it before they take a step (<see cref="Open"/>).
    /// </summary>
    public static class PlumGround
    {
        public const string File = "PixelArt/HollowSolids";
        private const float Hem = .5f, Cell = 4f, Reach = 1.25f, Give = .3f;

        /// <summary>The hero's own place lies this much above their feet, and it is that place the walls stop: so everything hard stands that much higher.</summary>
        public const float Lift = .5f;

        private static Dictionary<string, SolidEdge[]> solids;
        private static Dictionary<int, List<(Vector2 At, SolidEdge Edge)>> near;

        /// <summary>The edges of a picture. A gate has several, and what one walks through has none.</summary>
        public static IReadOnlyList<SolidEdge> Of(string art)
        {
            if (solids == null)
            {
                var all = new Dictionary<string, List<SolidEdge>>();
                foreach (var (name, edge) in SolidEdge.List(File))
                {
                    if (!all.TryGetValue(name, out var list)) all[name] = list = new List<SolidEdge>();
                    list.Add(edge);
                }
                solids = new Dictionary<string, SolidEdge[]>();
                foreach (var one in all) solids[one.Key] = one.Value.ToArray();
            }
            return solids.TryGetValue(art, out var known) ? known : System.Array.Empty<SolidEdge>();
        }

        /// <summary>Everything that cannot be walked through, and where it stands.</summary>
        public static IEnumerable<(string Art, Vector2 At, SolidEdge Edge)> InTheWay
        {
            get
            {
                foreach (var list in new[] { PlumMap.Houses, PlumMap.Laid, PlumMap.Waiting })
                    foreach (var one in list)
                        foreach (var edge in Of(one.Art)) yield return (one.Art, one.At, edge);
            }
        }

        /// <summary>How far a place is from the next one where the ground ends: the water, the foot of the cliff, the edge of the picture. Below 0 there is none.</summary>
        public static float Free(Vector2 at)
        {
            var land = PlumMap.Painted;
            float rim = Mathf.Min(Mathf.Min(at.x - land.xMin, land.xMax - at.x), at.y - land.yMin) - Hem;
            if (rim < -1f) return rim;
            float dry = Mathf.Max(PlumMap.WaterAt(at), PlumMap.DeckAt(at));
            float x = Mathf.Abs(at.x);
            // The gallery and its stairs are no wider than they are painted, but whoever walks there is half a unit round: so the rails give way a little.
            var walk = PlumMap.Gallery;
            float rock = Mathf.Max(PlumMap.CliffFoot - at.y, Mathf.Max(
                PlumMap.Within(at, walk.xMin, walk.yMin - Give, walk.xMax, walk.yMax + Give),
                PlumMap.Within(new Vector2(x, at.y), PlumMap.StairX - PlumMap.StairHalf - Give, PlumMap.CliffFoot - 1f, PlumMap.StairX + PlumMap.StairHalf + Give, walk.yMin + .8f)));
            return Mathf.Min(rim, Mathf.Min(dry, rock));
        }

        /// <summary>Whether somebody can stand here: on dry ground, on a bridge or on the gallery, and not in anything that is hard.</summary>
        public static bool Open(Vector2 at, float margin = .35f)
        {
            if (Free(at) < margin) return false;
            Sort();
            if (near.TryGetValue(Key(at), out var list))
                foreach (var one in list) if (one.Edge.Near(at - one.At, margin)) return false;
            return true;
        }

        // The corners of a square, going round from the lower left one, and which lines go through it for every choice of free corners.
        // The sides are numbered the same way: 0 below, 1 on the right, 2 above, 3 on the left.
        private static readonly int[,] Corner = { { 0, 0 }, { 1, 0 }, { 1, 1 }, { 0, 1 } };
        private static readonly (int From, int To)[][] Lines =
        {
            new (int, int)[0], new[] { (0, 3) }, new[] { (1, 0) }, new[] { (1, 3) }, new[] { (2, 1) }, new[] { (0, 3), (2, 1) }, new[] { (2, 0) }, new[] { (2, 3) },
            new[] { (3, 2) }, new[] { (0, 2) }, new[] { (1, 0), (3, 2) }, new[] { (1, 2) }, new[] { (3, 1) }, new[] { (0, 1) }, new[] { (3, 0) }, new (int, int)[0],
        };

        private static int Key(Vector2 at) => Mathf.FloorToInt((at.x + 100f) / Cell) * 1000 + Mathf.FloorToInt((at.y + 100f) / Cell);

        // There are some three hundred of them: each is asked only by whoever is near.
        private static void Sort()
        {
            if (near != null) return;
            near = new Dictionary<int, List<(Vector2, SolidEdge)>>();
            foreach (var (_, at, edge) in InTheWay)
                for (float x = Mathf.Floor((at.x + edge.Room.xMin - Reach) / Cell) * Cell; x <= at.x + edge.Room.xMax + Reach; x += Cell)
                    for (float y = Mathf.Floor((at.y + edge.Room.yMin - Reach) / Cell) * Cell; y <= at.y + edge.Room.yMax + Reach; y += Cell)
                    {
                        int key = Key(new Vector2(x + .5f, y + .5f));
                        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<(Vector2, SolidEdge)>();
                        list.Add((at, edge));
                    }
        }

        /// <summary>
        /// The edge of the ground as closed lines: the first one lies round everything, and between two lines it is, in turn, solid and free. So the river is
        /// one wall, and whoever is put into it by mistake can still walk out.
        /// </summary>
        public static List<Vector2[]> Walls()
        {
            const float Net = .5f;
            var land = PlumMap.Painted;
            Vector2 low = land.min - Vector2.one * 1.25f;
            int wide = Mathf.CeilToInt((land.width + 2.5f) / Net) + 1, high = Mathf.CeilToInt((PlumMap.Gallery.yMax + 2f - low.y) / Net) + 1;
            var free = new float[wide * high];
            Vector2 Spot(int x, int y) => low + new Vector2(x, y) * Net;
            for (int y = 0; y < high; y++) for (int x = 0; x < wide; x++) free[y * wide + x] = Free(Spot(x, y));
            // One step of the line for every square it goes through, from the middle of one side to that of another, with the free ground on its left.
            var next = new Dictionary<int, (int To, Vector2 At)>();
            Vector2 Cut(int x0, int y0, int x1, int y1)
            {
                float a = free[y0 * wide + x0], b = free[y1 * wide + x1];
                return Vector2.Lerp(Spot(x0, y0), Spot(x1, y1), a / (a - b));
            }
            for (int y = 0; y < high - 1; y++)
                for (int x = 0; x < wide - 1; x++)
                {
                    int code = 0;
                    for (int k = 0; k < 4; k++) if (free[(y + Corner[k, 1]) * wide + x + Corner[k, 0]] > 0f) code |= 1 << k;
                    foreach (var (from, to) in Lines[code]) next[Side(from, x, y)] = (Side(to, x, y), Point(from, x, y));
                }
            // Every side has a number of its own, whichever of its two squares asks: the corner it begins at, twice, and one more when it goes up.
            int Side(int side, int x, int y) => side switch { 0 => (y * wide + x) * 2, 1 => (y * wide + x + 1) * 2 + 1, 2 => ((y + 1) * wide + x) * 2, _ => (y * wide + x) * 2 + 1 };
            Vector2 Point(int side, int x, int y) => side switch { 0 => Cut(x, y, x + 1, y), 1 => Cut(x + 1, y, x + 1, y + 1), 2 => Cut(x, y + 1, x + 1, y + 1), _ => Cut(x, y, x, y + 1) };
            var walls = new List<Vector2[]> { new[] { low - Vector2.one * 3f, new Vector2(land.xMax + 4f, low.y - 3f), new Vector2(land.xMax + 4f, land.yMax + 9f), new Vector2(low.x - 3f, land.yMax + 9f) } };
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
            const float Hand = .05f;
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

    /// <summary>The town as its own people know it.</summary>
    public sealed class PlumLand : TownLand
    {
        public static readonly PlumLand Own = new();

        public override Rect Painted => PlumMap.Painted;
        public override bool Open(Vector2 at, float margin = .35f) => PlumGround.Open(at, margin);
        public override bool Within(Vector2 at) => false;
        public override bool Together(Vector2 one, Vector2 other) => true;
        public override TownArt Art => PlumArt.Sheets;
        public override string Folk => "hf_";
        public override bool Walks => true;
        public override float Step => PlumTown.Step;
    }
}
