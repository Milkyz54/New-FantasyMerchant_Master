using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>The city's own sheets: its people, houses, things and painted scenes. They are large, so they are read when somebody goes there and let go afterwards.</summary>
    public static class PearlArt
    {
        private static readonly (string Kind, string Sheet)[] Sheets = { ("mer_", "PixelArt/Merfolk"), ("h_", "PixelArt/PearlTown"), ("o_", "PixelArt/PearlTown"), ("pv_", "PixelArt/PearlScenes"), ("", "PixelArt/PearlThings") };
        private static readonly Dictionary<string, Sprite> pictures = new();
        private static readonly Dictionary<string, Sprite[]> frames = new();
        private static readonly Dictionary<string, List<WorldGlow.Lamp>> lamps = new();
        private static readonly HashSet<string> read = new();
        private static Material water;

        public static Sprite Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            Read(id);
            if (pictures.TryGetValue(id, out var one) && one) return one;
            return pictures.TryGetValue(id + "-0", out one) && one ? one : null;
        }

        /// <summary>All pictures of a movement, or the one picture there is.</summary>
        public static Sprite[] Frames(string id)
        {
            if (frames.TryGetValue(id, out var known) && known.Length > 0 && known[0]) return known;
            Read(id);
            var list = new List<Sprite>();
            while (pictures.TryGetValue(id + "-" + list.Count, out var one) && one) list.Add(one);
            if (list.Count == 0 && Get(id) is { } single) list.Add(single);
            return frames[id] = list.ToArray();
        }

        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) => lamps.TryGetValue(id, out var list) || lamps.TryGetValue(id + "-0", out list) ? list : System.Array.Empty<WorldGlow.Lamp>();

        /// <summary>The material of everything in the water: light runs over it, and it can lose its colours (PixelArt/PearlCity.shader).</summary>
        public static Material Water
        {
            get
            {
                if (water) return water;
                var shader = Resources.Load<Shader>("PixelArt/PearlCity");
                return shader && shader.isSupported ? water = new Material(shader) { name = "PearlCity" } : null;
            }
        }

        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order)
        {
            var picture = new GameObject(name).AddComponent<SpriteRenderer>();
            picture.transform.SetParent(parent, false);
            picture.transform.localPosition = at;
            picture.sprite = sprite;
            picture.sortingOrder = order;
            picture.spriteSortPoint = SpriteSortPoint.Pivot;
            if (Water) picture.sharedMaterial = Water;
            return picture;
        }

        /// <summary>A picture that stands in the city, with its lamps, and moving when it has more than one frame.</summary>
        public static SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f)
        {
            var picture = Put(parent, id, Get(id), at, order);
            WorldGlow.With(picture, Lamps(id));
            if (speed > 0f && Frames(id).Length > 1) picture.gameObject.AddComponent<PearlLoop>().Set(picture, Frames(id), speed, at.x * 1.7f + at.y);
            return picture;
        }

        public static void Forget()
        {
            var sheets = new HashSet<Texture2D>();
            foreach (var one in pictures.Values)
            {
                if (!one) continue;
                sheets.Add(one.texture);
                if (Application.isPlaying) Object.Destroy(one);
            }
            pictures.Clear();
            frames.Clear();
            lamps.Clear();
            read.Clear();
            if (!Application.isPlaying) return;
            foreach (var sheet in sheets) Resources.UnloadAsset(sheet);
        }

        private static void Read(string id)
        {
            string path = System.Array.Find(Sheets, one => id.StartsWith(one.Kind, System.StringComparison.Ordinal)).Sheet;
            if (read.Contains(path) && pictures.Count > 0) return;
            var sheet = Resources.Load<Texture2D>(path);
            var list = Resources.Load<TextAsset>(path);
            if (!sheet || !list) return;
            read.Add(path);
            foreach (var line in list.text.Split('\n'))
            {
                var part = line.Trim().Split(' ');
                if (part.Length >= 5 && part[0] == "@")
                {
                    if (!lamps.TryGetValue(part[1], out var lit)) lamps[part[1]] = lit = new List<WorldGlow.Lamp>();
                    float N(int i) => float.Parse(part[i], CultureInfo.InvariantCulture) / WorldArt.PixelsPerUnit;
                    lit.Add(new WorldGlow.Lamp(new Vector2(N(2), N(3)), N(4), part.Length > 5 ? part[5][0] : 'l'));
                    continue;
                }
                if (part.Length != 7) continue;
                var n = new int[6];
                for (int i = 0; i < 6; i++) n[i] = int.Parse(part[i + 1], CultureInfo.InvariantCulture);
                var one = Sprite.Create(sheet, new Rect(n[0], sheet.height - n[1] - n[3], n[2], n[3]), new Vector2((float)n[4] / n[2], 1f - (float)n[5] / n[3]), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
                one.name = part[0];
                pictures[part[0]] = one;
            }
        }
    }

    /// <summary>Plays the frames of something that moves by itself: weed, water, a fish.</summary>
    public sealed class PearlLoop : MonoBehaviour
    {
        private SpriteRenderer picture;
        private Sprite[] frames;
        private float speed, start;

        public void Set(SpriteRenderer on, Sprite[] of, float perSecond, float from) => (picture, frames, speed, start) = (on, of, perSecond, from);

        private void Update()
        {
            if (frames is { Length: > 1 }) picture.sprite = frames[(int)Mathf.Repeat(PearlCity.Beat * speed + start, frames.Length) % frames.Length];
        }
    }
}
