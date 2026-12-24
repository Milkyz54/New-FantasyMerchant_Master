using System;
using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Pictures from Resources/PixelArt/World (drawn by Doc/Dev/PixelArt/pack.py), 24 pixels to one unit.
    ///
    /// A picture is always a child of the object it belongs to. The object keeps its own renderer, scale,
    /// colour, collider and interaction point, so nothing that measures or tints it has to change; only its
    /// own square stops being drawn. When a picture is missing the square simply stays visible.
    /// </summary>
    public static class WorldArt
    {
        public const string ChildName = "PixelArt";
        public const string AtlasPath = "PixelArt/World";
        /// <summary>The bosses of the dungeon floors have a sheet of their own (Doc/Dev/PixelArt/bosses.py); the first one is full.</summary>
        public const string BossAtlasPath = "PixelArt/Bosses";
        public const float PixelsPerUnit = 24f;

        /// <summary>Everything that stands up shares one order; the renderer then sorts by where the feet are.</summary>
        public const int Standing = 10;
        public const int Ground = 0;
        public const int Path = 1;
        public const int Flat = 4;

        private static readonly Dictionary<string, Sprite> sprites = new(StringComparer.Ordinal);
        private static readonly Dictionary<string, Sprite> made = new(StringComparer.Ordinal);
        private static readonly Dictionary<string, Sprite[]> frames = new(StringComparer.Ordinal);
        private static readonly Dictionary<string, List<WorldGlow.Lamp>> lamps = new(StringComparer.Ordinal);
        private static Dictionary<string, int[]> places;
        private static Texture2D atlas, bosses;

        public static Texture2D Atlas => Load() ? atlas : null;

        public static bool Has(string id) => Load() && !string.IsNullOrEmpty(id) && (Known(id) || Known(id + "-0"));

        private static bool Known(string id) => places.ContainsKey(id) || made.TryGetValue(id, out Sprite own) && own;

        /// <summary>Adds a picture that is put together in the game instead of drawn in the sheet.</summary>
        internal static void Put(string id, Sprite sprite)
        {
            made[id] = sprite;
            int dash = id.LastIndexOf('-');
            frames.Remove(dash > 0 ? id.Substring(0, dash) : id);
        }

        /// <summary>The picture itself, or its first frame.</summary>
        public static Sprite Get(string id)
        {
            if (!Load() || string.IsNullOrEmpty(id)) return null;
            if (!Known(id)) id += "-0";
            if (made.TryGetValue(id, out Sprite own) && own) return own;
            if (!places.TryGetValue(id, out int[] p)) return null;
            if (sprites.TryGetValue(id, out Sprite known) && known) return known;
            // The list counts pixels from the top left, Unity from the bottom left.
            Texture2D sheet = p[6] == 0 ? atlas : bosses;
            var sprite = Sprite.Create(sheet, new Rect(p[0], sheet.height - p[1] - p[3], p[2], p[3]),
                new Vector2((float)p[4] / p[2], 1f - (float)p[5] / p[3]), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = id;
            sprites[id] = sprite;
            return sprite;
        }

        /// <summary>The lights drawn in a picture: its lit windows, lanterns and fires.</summary>
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) =>
            Load() && !string.IsNullOrEmpty(id) && (lamps.TryGetValue(id, out var list) || lamps.TryGetValue(id + "-0", out list)) ? list : Array.Empty<WorldGlow.Lamp>();

        public static Sprite[] Frames(string id)
        {
            if (string.IsNullOrEmpty(id)) return Array.Empty<Sprite>();
            if (frames.TryGetValue(id, out Sprite[] known) && known.Length > 0 && known[0]) return known;
            var list = new List<Sprite>();
            for (int i = 0; Load() && Known(id + "-" + i); i++) list.Add(Get(id + "-" + i));
            if (list.Count == 0 && Get(id) is { } single) list.Add(single);
            return frames[id] = list.ToArray();
        }

        /// <summary>Stands the picture on the middle of the object's bottom edge.</summary>
        public static WorldArtSkin Stand(GameObject host, string id, Vector2 offset = default, int order = Standing, float alpha = 1f)
        {
            if (!host || !Has(id)) return null;
            Bounds area = Area(host);
            return Attach(host, id, new Vector2(area.center.x, area.min.y) + offset, order, alpha);
        }

        /// <summary>Stands the picture on a given world point instead of the object's own bottom edge.</summary>
        public static WorldArtSkin StandAt(GameObject host, string id, Vector2 world, int order = Standing, float alpha = 1f)
        {
            return host && Has(id) ? Attach(host, id, world, order, alpha) : null;
        }

        /// <summary>Lays the picture flat over the object's centre.</summary>
        public static WorldArtSkin Lay(GameObject host, string id, int order = Flat, float alpha = 1f, Vector2 offset = default)
        {
            if (!host || !Has(id)) return null;
            return Attach(host, id, (Vector2)Area(host).center + offset, order, alpha);
        }

        /// <summary>Covers the object's area with a repeating picture at its true pixel size.</summary>
        public static WorldArtSkin Cover(GameObject host, string id, int order = Ground)
        {
            if (!host || !Has(id)) return null;
            Bounds area = Area(host);
            WorldArtSkin skin = Attach(host, id, area.center, order, 1f);
            Repeat(skin.Picture, area.size);
            return skin;
        }

        /// <summary>Stops drawing an object whose place is taken by a picture that belongs to something else.</summary>
        public static void Hide(GameObject host)
        {
            if (host && Load() && host.TryGetComponent<SpriteRenderer>(out var sr)) sr.forceRenderingOff = true;
        }

        /// <summary>Scenery with no gameplay object behind it. Position is in world units.</summary>
        public static SpriteRenderer Place(Transform parent, string objectName, string id, Vector2 world, int order = Standing)
        {
            Sprite sprite = Get(id);
            if (!sprite) return null;
            Transform node = parent.Find(objectName);
            if (!node)
            {
                node = new GameObject(objectName, typeof(SpriteRenderer)).transform;
                node.SetParent(parent, false);
            }
            Pin(node, parent, world);
            var sr = node.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            Lit(sr, id);
            return sr;
        }

        /// <summary>Gives a picture its cast shadow and its lights.</summary>
        internal static void Lit(SpriteRenderer sr, string id)
        {
            WorldShade.Under(sr, id);
            WorldGlow.On(sr, id);
            WorldWeather.Touch(sr, id);
        }

        /// <summary>Lays a zone's painted ground, centred on its parent. Null when that zone has no painting, so callers can fall back to tiles.</summary>
        public static SpriteRenderer LayGround(Transform parent, string zone, Vector2 middle = default)
        {
            string name = "Ground_" + zone;
            if (parent.Find(name) is { } known) return known.GetComponent<SpriteRenderer>();
            var picture = Resources.Load<Texture2D>("PixelArt/" + name);
            if (!picture) return null;
            var ground = new GameObject(name).AddComponent<SpriteRenderer>();
            ground.transform.SetParent(parent, false);
            ground.transform.localPosition = middle;
            ground.sprite = Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), Vector2.one * .5f, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            ground.sortingOrder = Ground;
            WorldWeather.TouchGround(ground);
            return ground;
        }

        public static SpriteRenderer PlaceArea(Transform parent, string objectName, string id, Rect world, int order = Ground)
        {
            SpriteRenderer sr = Place(parent, objectName, id, world.center, order);
            if (sr) Repeat(sr, world.size);
            return sr;
        }

        /// <summary>A block the hero cannot walk through, in world units around the object's position.</summary>
        public static BoxCollider2D Block(GameObject node, Vector2 size, Vector2 offset)
        {
            node.tag = WorldMovementTagDefinitions.Solid;
            var box = node.TryGetComponent<BoxCollider2D>(out var own) ? own : node.AddComponent<BoxCollider2D>();
            Vector3 scale = node.transform.lossyScale;
            box.isTrigger = false;
            box.size = new Vector2(size.x / scale.x, size.y / scale.y);
            box.offset = new Vector2(offset.x / scale.x, offset.y / scale.y);
            return box;
        }

        /// <summary>
        /// The solid part of something that is also used, on the same child the movement bootstrap would add. That
        /// bootstrap sizes it from the object's square and leaves it alone when it is already there.
        /// </summary>
        public static BoxCollider2D Footing(GameObject host, Vector2 foot, Vector2 size)
        {
            Transform node = host.transform.Find(SolidChildName);
            if (!node)
            {
                node = new GameObject(SolidChildName).transform;
                node.SetParent(host.transform, false);
            }
            BoxCollider2D box = Block(node.gameObject, size, foot + Vector2.up * size.y * .5f - (Vector2)host.transform.position);
            DungeonFloorLayoutPhysics.ApplyGroundLayer(node.gameObject);
            if (!node.TryGetComponent<WorldMovementBlockingColliderMarker>(out _)) node.gameObject.AddComponent<WorldMovementBlockingColliderMarker>();
            return box;
        }

        private const string SolidChildName = "MovementBlockCollider";

        private static WorldArtSkin Attach(GameObject host, string id, Vector2 world, int order, float alpha)
        {
            Transform node = host.transform.Find(ChildName);
            if (!node)
            {
                node = new GameObject(ChildName, typeof(SpriteRenderer)).transform;
                node.SetParent(host.transform, false);
            }
            Pin(node, host.transform, world);
            var skin = node.TryGetComponent<WorldArtSkin>(out var known) ? known : node.gameObject.AddComponent<WorldArtSkin>();
            skin.Wear(host.GetComponent<SpriteRenderer>(), id, order, alpha);
            return skin;
        }

        private static void Pin(Transform node, Transform parent, Vector2 world)
        {
            node.position = new Vector3(world.x, world.y, parent.position.z);
            node.rotation = Quaternion.identity;
            Vector3 scale = parent.lossyScale;
            node.localScale = new Vector3(Inverse(scale.x), Inverse(scale.y), 1f);
        }

        private static float Inverse(float value) => Mathf.Abs(value) < 1e-4f ? 1f : 1f / value;

        private static void Repeat(SpriteRenderer sr, Vector2 size)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
        }

        private static Bounds Area(GameObject host)
        {
            return host.TryGetComponent<SpriteRenderer>(out var sr) && sr.sprite
                ? sr.bounds : new Bounds(host.transform.position, Vector3.zero);
        }

        private static bool Load()
        {
            if (atlas && places != null) return true;
            atlas = Resources.Load<Texture2D>(AtlasPath);
            var list = Resources.Load<TextAsset>(AtlasPath);
            if (!atlas || !list) return false;
            places = new Dictionary<string, int[]>(StringComparer.Ordinal);
            sprites.Clear();
            frames.Clear();
            lamps.Clear();
            Read(list.text, 0);
            bosses = Resources.Load<Texture2D>(BossAtlasPath);
            if (bosses && Resources.Load<TextAsset>(BossAtlasPath) is { } more) Read(more.text, 1);
            MerchantLook.Wear(MerchantLook.Current);
            return true;
        }

        private static void Read(string list, int sheet)
        {
            foreach (string line in list.Split('\n'))
            {
                string[] part = line.Trim().Split(' ');
                if (part.Length == 6 && part[0] == "@")
                {
                    float Units(int i) => int.Parse(part[i], CultureInfo.InvariantCulture) / PixelsPerUnit;
                    if (!lamps.TryGetValue(part[1], out var own)) lamps[part[1]] = own = new List<WorldGlow.Lamp>();
                    own.Add(new WorldGlow.Lamp(new Vector2(Units(2), Units(3)), Units(4), part[5][0]));
                }
                if (part.Length != 7) continue;
                var numbers = new int[7];
                numbers[6] = sheet;
                for (int i = 0; i < 6; i++) numbers[i] = int.Parse(part[i + 1], CultureInfo.InvariantCulture);
                places[part[0]] = numbers;
            }
        }
    }
}
