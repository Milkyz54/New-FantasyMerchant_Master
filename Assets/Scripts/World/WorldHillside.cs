using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Dresses terraced land: things with a solid foot, lamps beside the lanes, flower borders along the walls, then trees, bushes
    /// and flowers wherever they hide neither a lane nor anything that was put there to be seen.
    /// </summary>
    public sealed class WorldHillside
    {
        public static readonly Vector2 TreeFoot = new(.64f, .5f);
        private static readonly Vector2 BushFoot = new(1f, .45f);
        private const float Step = .7f;

        private readonly Transform root;
        private readonly WorldTerraces land;
        private readonly Func<Vector2, float, bool> keepClear;
        private readonly System.Random random;
        private readonly List<Rect> taken = new();
        private readonly List<(Vector2 Foot, float Half)> seen = new();
        private readonly Dictionary<Vector2Int, List<Vector2>> trunks = new();
        private int count;

        /// <summary>Changes what grows at a place, for ground where the usual plants would look wrong.</summary>
        public Func<string, Vector2, string> Turn;

        /// <summary>Everything solid, for whoever has to take it away again: the object, the middle of its foot and its size.</summary>
        public readonly List<(GameObject Node, Vector2 Centre, Vector2 Size)> Planted = new();

        /// <param name="keepClear">True where nothing may grow: lanes, water, fields, gates; asked with a margin.</param>
        public WorldHillside(Transform root, WorldTerraces land, Func<Vector2, float, bool> keepClear, int seed)
        {
            this.root = root;
            this.land = land;
            this.keepClear = keepClear;
            random = new System.Random(seed);
        }

        public float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

        public string Pick(string[] from) => from[random.Next(from.Length)];

        /// <summary>
        /// Puts one thing on the land if there is room for its foot. With <paramref name="half"/> above zero it is something to look
        /// at, so no tree will be planted in front of it within that many units to either side.
        /// </summary>
        public SpriteRenderer Put(string id, Vector2 spot, Vector2 foot, float half = 0f, string name = null)
        {
            var area = new Rect(spot.x - foot.x * .5f - .08f, spot.y - .05f, foot.x + .16f, foot.y + .1f);
            foreach (Rect other in taken) if (other.Overlaps(area)) return null;
            foreach (float x in new[] { area.xMin, area.center.x, area.xMax })
                foreach (float y in new[] { area.yMin, area.yMax })
                    if (land.OnLane(new Vector2(x, y)) || land.OnWall(new Vector2(x, y)) || land.OnFlight(new Vector2(x, y), .2f)) return null;
            SpriteRenderer art = WorldScenery.Plant(root, name ?? id + "_" + count++, id, spot, foot);
            if (!art) return null;
            taken.Add(area);
            Planted.Add((art.gameObject, spot + Vector2.up * foot.y * .5f, foot));
            if (half > 0f) seen.Add((spot, half));
            return art;
        }

        /// <summary>Puts a house on the land and keeps the step before its door free.</summary>
        public SpriteRenderer House(string id, Vector2 door, Vector2 foot, string name)
        {
            SpriteRenderer art = Put(id, door, foot, foot.x * .5f + .8f, name);
            if (art) Reserve(new Rect(door.x - 1f, door.y - 1.5f, 2f, 1.45f));
            return art;
        }

        /// <summary>Marks something that stands there already, so nothing grows on it or in front of it.</summary>
        public void Reserve(Rect ground, float half = 0f)
        {
            taken.Add(ground);
            if (half > 0f) seen.Add((new Vector2(ground.center.x, ground.yMin), half));
        }

        /// <summary>Keeps tall trees from standing in front of or right beside a whole stretch of ground.</summary>
        public void Show(Rect ground)
        {
            for (float y = ground.yMin; y < ground.yMax; y += 3f) seen.Add((new Vector2(ground.center.x, y), ground.width * .5f));
        }

        public void Lamps(int every = 15)
        {
            foreach (var (near, across) in land.LampSpots(every))
                foreach (Vector2 spot in new[] { near, across })
                    if (!keepClear(spot, .05f) && Put("lamp", spot, new Vector2(.3f, .16f))) break;
        }

        /// <summary>Flowers along the foot of every wall and on its rim.</summary>
        public void Borders(Rect area, string[] below, string[] above)
        {
            for (float x = area.xMin + 1.5f; x < area.xMax - 1f; x += 2.7f)
                for (int wall = 0; wall < land.Rims.Length; wall++)
                {
                    float top = land.RimAt(wall, x);
                    Bloom(Pick(below), new Vector2(x, top - WorldTerraces.WallHeight - .42f), .02f);
                    Bloom(Pick(above), new Vector2(x + Next(.6f, 1.8f), top + .28f), .02f);
                }
        }

        /// <summary>
        /// Woods: full-grown trees where they hide nothing, low growth elsewhere. <paramref name="thick"/> says how close the wood
        /// stands at a place, 0 for open meadow to 1, so that it gathers in groves with clearings between them.
        /// </summary>
        public void Trees(Rect area, int many, float spacing, string[] tall, string[] low, Func<Vector2, float> thick, float height = 4.1f, float half = 1.4f)
        {
            for (int i = 0, n = 0; i < many * 14 && n < many; i++)
            {
                var spot = new Vector2(Next(area.xMin + .8f, area.xMax - .8f), Next(area.yMin + .4f, area.yMax - .4f));
                if (random.NextDouble() > thick(spot) || Crowded(spot, spacing)) continue;
                bool big = !Hides(spot, height, half);
                if (!big && Hides(spot, 1.1f, .6f)) continue;
                string kind = Pick(big ? tall : low);
                if (!Put(Turn?.Invoke(kind, spot) ?? kind, spot, big ? TreeFoot : BushFoot)) continue;
                Cell(spot).Add(spot);
                n++;
            }
        }

        public void Blooms(Rect area, int many, string[] floor)
        {
            for (int i = 0; i < many; i++) Bloom(Pick(floor), new Vector2(Next(area.xMin + 1f, area.xMax - 1f), Next(area.yMin + .4f, area.yMax - 1f)), .1f);
        }

        public void Bloom(string id, Vector2 spot, float margin)
        {
            if (land.OnWall(spot + Vector2.up * .1f) || land.OnFlight(spot, .8f) || land.OnLane(spot, margin) || land.OnLane(spot + Vector2.up * .7f, margin)
                || margin > .05f && (keepClear(spot, margin) || keepClear(spot + Vector2.up * .8f, 0f))) return;
            foreach (Rect other in taken) if (other.Contains(spot)) return;
            WorldArt.Place(root, "Bloom" + count++, Turn?.Invoke(id, spot) ?? id, spot, WorldArt.Flat);
        }

        /// <summary>Rows of the same plant over a field, to walk through.</summary>
        public void Rows(Rect field, float across, float down, int order, params string[] plants)
        {
            int row = 0;
            for (float y = field.yMin + .35f; y < field.yMax - .1f; y += down, row++)
                for (float x = field.xMin + across * (row % 2 == 0 ? .5f : .75f); x < field.xMax - across * .35f; x += across)
                    if (!land.OnLane(new Vector2(x, y), .5f)) WorldArt.Place(root, "Row" + count++, plants[random.Next(plants.Length)], new Vector2(x + Next(-.1f, .1f), y), order);
        }

        // A crown over a lane, the steps or something worth seeing would hide it.
        private bool Hides(Vector2 foot, float height, float half)
        {
            for (int side = -1; side <= 1; side++) if (keepClear(foot + Vector2.right * (side * half * .5f), .3f)) return true;
            for (float y = Step; y <= height; y += Step)
                for (int side = -1; side <= 1; side++)
                {
                    Vector2 leaf = foot + new Vector2(side * half, y);
                    if (land.OnLane(leaf) || land.OnFlight(leaf)) return true;
                }
            foreach (var (at, wide) in seen)
                if (foot.y < at.y && foot.y + height > at.y && Mathf.Abs(foot.x - at.x) < wide + half) return true;
            return false;
        }

        private const float CellSize = 3f;

        private List<Vector2> Cell(Vector2 spot)
        {
            var cell = Vector2Int.FloorToInt(spot / CellSize);
            if (!trunks.TryGetValue(cell, out List<Vector2> near)) trunks[cell] = near = new List<Vector2>();
            return near;
        }

        private bool Crowded(Vector2 spot, float spacing)
        {
            var cell = Vector2Int.FloorToInt(spot / CellSize);
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                    if (trunks.TryGetValue(cell + new Vector2Int(x, y), out List<Vector2> near))
                        foreach (Vector2 other in near) if ((other - spot).sqrMagnitude < spacing * spacing) return true;
            return false;
        }

        /// <summary>1 at the edge of the land and 0 some way in, for a wood that closes towards the end of the map.</summary>
        public static float Rim(Rect area, Vector2 spot) =>
            1f - Mathf.Clamp01((Mathf.Min(spot.x - area.xMin, area.xMax - spot.x, spot.y - area.yMin, area.yMax - spot.y) - 1.5f) / 4f);

        /// <summary>Soft patches between 0 and 1, about <paramref name="size"/> units across.</summary>
        public static float Patches(Vector2 at, float size, float shift = 0f) => Mathf.Clamp01(Mathf.PerlinNoise(at.x / size + 71.3f + shift, at.y / size + 38.7f + shift));
    }
}
