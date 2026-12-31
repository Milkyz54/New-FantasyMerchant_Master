using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// Puts Plumhollow together from <see cref="PlumMap"/>: the ground with its river, the rock with the five faces, the falls, the bridges, the houses and
    /// whatever stands in the streets. What moves by itself afterwards is kept in lists for those who move it.
    /// </summary>
    public sealed class PlumBuild
    {
        /// <summary>The falls hang behind the gallery and in front of the rock; boats go under the bridges.</summary>
        public const int Rock = WorldArt.Path, Falls = WorldArt.Path + 1, Under = WorldArt.Flat - 1, Bridge = WorldArt.Flat;

        /// <summary>Something tall that is seen through while the hero stands behind it.</summary>
        public readonly struct Tall
        {
            public readonly SpriteRenderer Picture;
            public readonly Rect Behind;
            public Tall(SpriteRenderer picture, Rect behind) => (Picture, Behind) = (picture, behind);
        }

        public readonly List<Tall> Talls = new();
        public readonly List<SpriteRenderer> Stars = new(), Glows = new();
        public readonly List<(SpriteRenderer Picture, Vector2 At)> Afloat = new(), Moored = new();
        public NightpawWagon Wagon { get; }
        public PlumStream Stream { get; }
        public PlumMeadow Meadow { get; }
        public readonly Dictionary<string, SpriteRenderer> Houses = new();
        /// <summary>The trees: blossoms of paper on threads, and in their place real ones once spring is back.</summary>
        public readonly List<SpriteRenderer> Blossoms = new();
        public SpriteRenderer Last { get; private set; }
        public SpriteRenderer Farlight { get; private set; }

        private readonly Transform root;

        public PlumBuild(Transform root)
        {
            this.root = root;
            WorldArt.LayGround(root, "Hollow", PlumMap.Painted.center + new Vector2(PlumMap.Beyond * .5f, 0f));
            // The river goes round the market and nowhere else: ripples over all the water, and on it the light and the foam that run with the stream.
            WorldCurrent.Still(root, PlumMap.Painted.center, PlumMap.Painted.size);
            Stream = PlumStream.Run(root);
            Heights();
            foreach (var house in PlumMap.Houses) Houses[house.Art] = Raise(house);
            foreach (var thing in PlumMap.Laid)
            {
                var picture = Raise(thing);
                if (thing.Art == "p_last") Last = picture;
                else if (thing.Art == "p_farlight") Farlight = picture;
                else if (thing.Art.StartsWith("p_plum", System.StringComparison.Ordinal)) Blossoms.Add(picture);
            }
            foreach (var one in PlumMap.Afloat) Afloat.Add((PlumArt.Stand(root, one.Art, one.At, Under), one.At));
            foreach (var one in PlumMap.Moored) Moored.Add((PlumArt.Stand(root, one.Art, one.At), one.At));
            Wagon = NightpawWagon.Put(root, PlumMap.Wagon);
            foreach (var one in PlumMap.Waiting)
            {
                var stop = new GameObject(one.Art) { tag = WorldMovementTagDefinitions.Solid };
                stop.transform.SetParent(root, false);
                stop.transform.localPosition = one.At;
                Hard(stop, Lines(PlumGround.Of(one.Art)));
            }
            foreach (float x in new[] { -33f, 33f }) PlumArt.Stand(root, "h_bridgerail", new Vector2(x, -9.1f));
            Meadow = PlumMeadow.Grow(root, Blossoms);
            var ground = new GameObject("TheEdgeOfTheGround") { tag = WorldMovementTagDefinitions.Solid };
            ground.transform.SetParent(root, false);
            Hard(ground, PlumGround.Walls());
        }

        // Everything above the town: the sky, the rock, the water that comes down from it and the red gallery under the faces.
        private void Heights()
        {
            Sheet("Hollow_Sky", 65.5f, WorldArt.Ground - 1);
            Sheet("Hollow_Cliff", 63f, Rock);
            PlumArt.Stand(root, "c_fall54", new Vector2(-24.375f, 32.17f), Falls, 9f);
            PlumArt.Stand(root, "c_fall54", new Vector2(24.375f, 31.25f), Falls, 9f);
            PlumArt.Stand(root, "c_fall92", new Vector2(-46f, 31.58f), Falls, 9f);
            PlumArt.Stand(root, "c_fall92", new Vector2(46f, 31f), Falls, 9f);
            PlumArt.Stand(root, "g_gallery", new Vector2(PlumMap.Gallery.center.x, PlumMap.Gallery.yMin), Bridge);
            foreach (float x in new[] { -PlumMap.StairX, PlumMap.StairX }) PlumArt.Stand(root, "g_stair", new Vector2(x, 29.1f), Bridge);
            PlumArt.Stand(root, "g_south", new Vector2(PlumMap.SouthBridge.x, PlumMap.SouthBridge.y - 3f), Bridge);
            PlumArt.Stand(root, "g_grand", new Vector2(PlumMap.GrandBridge.x, PlumMap.GrandBridge.y - 3f), Bridge);
            PlumArt.Stand(root, "g_west", new Vector2(-33f, -9.1f), Bridge);
            PlumArt.Stand(root, "g_east", new Vector2(33f, -9.1f), Bridge);
            if (!WorldGlow.Shining) return;
            for (int i = 0; i < PlumMap.Faces.Length; i++)
            {
                var glow = PlumArt.Put(root, "Firelight", PlumArt.Get("c_glow" + i), new Vector2(PlumMap.Faces[i], 35.29f), WorldMood.Order + 4);
                glow.sharedMaterial = WorldGlow.Shining;
                Glows.Add(glow);
            }
            foreach (var at in PlumMap.Stars)
            {
                var star = PlumArt.Put(root, "Star", PlumLights.Star, at, WorldMood.Order + 3);
                star.sharedMaterial = WorldGlow.Shining;
                Stars.Add(star);
            }
        }

        private void Sheet(string file, float top, int order)
        {
            var sheet = Resources.Load<Texture2D>("PixelArt/" + file);
            if (!sheet) return;
            var sprite = Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), new Vector2(.5f, 1f), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            PlumArt.Put(root, file, sprite, new Vector2(PlumMap.Painted.center.x, top), order);
        }

        private SpriteRenderer Raise(PearlThing thing)
        {
            var picture = PlumArt.Stand(root, thing.Art, thing.At, WorldArt.Standing, thing.Speed);
            var edges = PlumGround.Of(thing.Art);
            if (edges.Count > 0)
            {
                picture.gameObject.tag = WorldMovementTagDefinitions.Solid;
                Hard(picture.gameObject, Lines(edges));
            }
            if (picture.sprite && Behind(thing, picture.sprite.bounds, edges) is { } behind) Talls.Add(new Tall(picture, behind));
            return picture;
        }

        // Where somebody's feet are while the upper part of a picture hides them. A post hides nobody, and under the great gate one is seen between its pillars.
        private static Rect? Behind(PearlThing thing, Bounds picture, IReadOnlyList<SolidEdge> edges)
        {
            if (thing.Art.StartsWith("p_string", System.StringComparison.Ordinal)) return null;
            float hard = 0f;
            foreach (var edge in edges) hard = Mathf.Max(hard, edge.Room.yMax);
            float from = thing.Art == "h_paifang" ? 3.3f : hard, to = picture.max.y - .6f, side = picture.extents.x - .5f;
            if (side < .7f || to - from < 1.2f) return null;
            return Rect.MinMaxRect(thing.At.x + picture.center.x - side, thing.At.y + from, thing.At.x + picture.center.x + side, thing.At.y + to);
        }

        private static List<Vector2[]> Lines(IReadOnlyList<SolidEdge> edges)
        {
            var lines = new List<Vector2[]>();
            foreach (var edge in edges) lines.Add(edge.Points);
            return lines;
        }

        /// <summary>Makes a thing hard along these lines. They are drawn where feet are; the hero is stopped by their own place, which is higher.</summary>
        public static void Hard(GameObject node, IReadOnlyList<Vector2[]> lines)
        {
            var wall = node.AddComponent<PolygonCollider2D>();
            wall.pathCount = lines.Count;
            for (int i = 0; i < lines.Count; i++) wall.SetPath(i, lines[i]);
            wall.offset = Vector2.up * PlumGround.Lift;
        }
    }

    /// <summary>Lights that are made and not painted.</summary>
    public static class PlumLights
    {
        private static Sprite star, haze;

        /// <summary>A star of five dots.</summary>
        public static Sprite Star => star ? star : star = Make("Star", 5, 5, WorldArt.PixelsPerUnit, FilterMode.Point, (x, y) =>
        {
            int d = Mathf.Abs(x - 2) + Mathf.Abs(y - 2);
            return new Color(1f, 1f, 1f, d == 0 ? 1f : d == 1 ? .5f : d == 2 && (x == 2 || y == 2) ? .16f : 0f);
        });

        /// <summary>A soft white bank of haze, one unit across.</summary>
        public static Sprite Haze => haze ? haze : haze = Make("Haze", 48, 48, 48f, FilterMode.Bilinear, (x, y) =>
        {
            float d = Mathf.Clamp01(1f - new Vector2(x - 23.5f, y - 23.5f).magnitude / 24f);
            return new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, d));
        });

        private static Sprite Make(string name, int w, int h, float unit, FilterMode filter, System.Func<int, int, Color> dot)
        {
            var sheet = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = filter, wrapMode = TextureWrapMode.Clamp, name = name };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) sheet.SetPixel(x, y, dot(x, y));
            sheet.Apply(false, true);
            return Sprite.Create(sheet, new Rect(0, 0, w, h), Vector2.one * .5f, unit, 0, SpriteMeshType.FullRect);
        }
    }
}
