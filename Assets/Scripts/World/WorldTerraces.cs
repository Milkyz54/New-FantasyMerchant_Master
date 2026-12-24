using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Land that climbs in steps: stone walls that face the viewer, flights of stairs through them and lanes from one to the next.
    /// The walls, stairs and lanes are painted into the zone's ground (Doc/Dev/PixelArt/grounds.py reads the same numbers);
    /// here they get their solid parts and answer what stands where.
    /// </summary>
    public sealed class WorldTerraces
    {
        public const float WallHeight = 2.4f;

        // The low walls beside the steps are part of the flight, but nobody walks on them.
        private const float Rail = .3f;
        private const float Cell = 2.2f;

        /// <summary>The upper edge of every wall, from west to east.</summary>
        public readonly WorldPath[] Rims;

        /// <summary>Steps through the walls: x of the middle, which wall, and how wide.</summary>
        public readonly Vector3[] Flights;
        public readonly WorldPath[] Lanes;
        public readonly float LaneHalfWidth;
        private readonly Dictionary<Vector2Int, List<Vector2>> lanePoints = new();

        public WorldTerraces(WorldPath[] rims, Vector3[] flights, WorldPath[] lanes, float laneHalfWidth)
        {
            Rims = rims;
            Flights = flights;
            Lanes = lanes;
            LaneHalfWidth = laneHalfWidth;
            // Sorted into squares, so that asking about one place does not walk every lane.
            foreach (WorldPath lane in lanes)
                foreach (Vector2 p in lane.Line)
                {
                    var cell = Vector2Int.FloorToInt(p / Cell);
                    if (!lanePoints.TryGetValue(cell, out List<Vector2> near)) lanePoints[cell] = near = new List<Vector2>();
                    near.Add(p);
                }
        }

        /// <summary>World y of the top of a wall at x.</summary>
        public float RimAt(int wall, float x)
        {
            IReadOnlyList<Vector2> line = Rims[wall].Line;
            int low = 0, high = line.Count - 1;
            while (high - low > 1)
            {
                int middle = (low + high) / 2;
                if (line[middle].x < x) low = middle; else high = middle;
            }
            return Mathf.Lerp(line[low].y, line[high].y, Mathf.InverseLerp(line[low].x, line[high].x, x));
        }

        private bool Spans(int wall, float x) => x >= Rims[wall].Line[0].x && x <= Rims[wall].Line[Rims[wall].Line.Count - 1].x;

        /// <summary>True on the steps, where the wall lets people through.</summary>
        public bool OnFlight(Vector2 point, float margin = 0f)
        {
            foreach (Vector3 f in Flights)
            {
                float top = RimAt((int)f.y, f.x);
                if (Mathf.Abs(point.x - f.x) < f.z * .5f + margin && point.y < top + margin && point.y > top - WallHeight - margin) return true;
            }
            return false;
        }

        /// <summary>True on the face of a wall.</summary>
        public bool OnWall(Vector2 point, float margin = 0f)
        {
            for (int i = 0; i < Rims.Length; i++)
            {
                if (!Spans(i, point.x)) continue;
                float top = RimAt(i, point.x);
                if (point.y < top + margin && point.y > top - WallHeight - margin) return !OnFlight(point);
            }
            return false;
        }

        /// <summary>True on a lane. Good for margins up to one unit.</summary>
        public bool OnLane(Vector2 point, float margin = 0f)
        {
            float reach = LaneHalfWidth + margin;
            var cell = Vector2Int.FloorToInt(point / Cell);
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                    if (lanePoints.TryGetValue(cell + new Vector2Int(x, y), out List<Vector2> near))
                        foreach (Vector2 p in near) if ((p - point).sqrMagnitude < reach * reach) return true;
            return false;
        }

        /// <summary>
        /// Makes the walls solid, in one piece between two flights, or in lengths of <paramref name="piece"/> units that can be
        /// opened one at a time; <paramref name="each"/> gets every piece with its middle and size.
        /// </summary>
        public void Build(Transform root, float piece = 0f, Action<GameObject, Vector2, Vector2> each = null)
        {
            for (int wall = 0; wall < Rims.Length; wall++)
            {
                var gaps = new List<Vector2>();
                foreach (Vector3 f in Flights) if ((int)f.y == wall) gaps.Add(new Vector2(f.x - f.z * .5f + Rail, f.x + f.z * .5f - Rail));
                gaps.Sort((a, b) => a.x.CompareTo(b.x));
                IReadOnlyList<Vector2> line = Rims[wall].Line;
                float from = line[0].x;
                for (int i = 0; i <= gaps.Count; i++)
                {
                    float to = i < gaps.Count ? gaps[i].x : line[line.Count - 1].x;
                    int parts = piece > 0f ? Mathf.Max(1, Mathf.RoundToInt((to - from) / piece)) : 1;
                    for (int k = 0; k < parts; k++)
                    {
                        float a = Mathf.Lerp(from, to, k / (float)parts), b = Mathf.Lerp(from, to, (k + 1f) / parts);
                        GameObject node = Wall(root, parts == 1 ? $"Wall{wall}_{i}" : $"Wall{wall}_{i}_{k}", wall, a, b);
                        float low = Mathf.Min(RimAt(wall, a), RimAt(wall, b)) - WallHeight, high = Mathf.Max(RimAt(wall, a), RimAt(wall, b));
                        each?.Invoke(node, new Vector2((a + b) * .5f, (low + high) * .5f), new Vector2(b - a, high - low));
                    }
                    if (i < gaps.Count) from = gaps[i].y;
                }
            }
        }

        private GameObject Wall(Transform root, string name, int wall, float from, float to)
        {
            var node = new GameObject(name) { tag = WorldMovementTagDefinitions.Solid };
            node.transform.SetParent(root, false);
            int steps = Mathf.Max(1, Mathf.CeilToInt((to - from) / 1.5f));
            var outline = new Vector2[(steps + 1) * 2];
            for (int i = 0; i <= steps; i++)
            {
                float x = Mathf.Lerp(from, to, i / (float)steps), top = RimAt(wall, x);
                outline[i] = new Vector2(x, top - .1f);
                outline[outline.Length - 1 - i] = new Vector2(x, top - WallHeight + .05f);
            }
            node.AddComponent<PolygonCollider2D>().points = outline;
            return node;
        }

        /// <summary>Places beside the lanes for lamps, one side and then the other: the first spot and the one across the way.</summary>
        public IEnumerable<(Vector2 Near, Vector2 Across)> LampSpots(int every = 15)
        {
            int n = 0;
            foreach (WorldPath lane in Lanes)
                for (int i = 6; i < lane.Line.Count - 4; i += every)
                {
                    Vector2 along = (lane.Line[i + 1] - lane.Line[i - 1]).normalized;
                    Vector2 side = new Vector2(-along.y, along.x) * ((n++ % 2 == 0 ? 1f : -1f) * (LaneHalfWidth + .3f));
                    yield return (lane.Line[i] + side, lane.Line[i] - side);
                }
        }

        /// <summary>A round pond, solid along its bank, with slow ripples on it.</summary>
        public static PolygonCollider2D Pond(Transform root, string name, Vector2 middle, Vector2 size)
        {
            var node = new GameObject(name) { tag = WorldMovementTagDefinitions.Solid };
            node.transform.SetParent(root, false);
            var bank = new Vector2[20];
            for (int i = 0; i < bank.Length; i++)
            {
                float a = i * Mathf.PI * 2f / bank.Length;
                bank[i] = middle + new Vector2(Mathf.Cos(a) * size.x * .5f, Mathf.Sin(a) * size.y * .5f);
            }
            var solid = node.AddComponent<PolygonCollider2D>();
            solid.points = bank;
            WorldCurrent.Still(root, middle, size * 1.2f);
            return solid;
        }

        public static bool InPond(Vector2 point, Vector2 middle, Vector2 size, float margin)
        {
            Vector2 at = point - middle;
            float rx = size.x * .5f + margin, ry = size.y * .5f + margin;
            return at.x * at.x / (rx * rx) + at.y * at.y / (ry * ry) < 1f;
        }
    }
}
