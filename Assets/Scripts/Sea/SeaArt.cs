using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The pictures only the open sea needs: the islands, the sunset, the pages of the Sea Book, who comes by out there. They are large, so they are read when
    /// they are first asked for and let go when the boat is home; the boat itself is in the game's own sheets because it lies at the lake too.
    /// </summary>
    public static class SeaArt
    {
        private const string Fish = "PixelArt/LongBlueFish", Folk = "PixelArt/LongBlueFolk";
        private static readonly (string Kind, string Sheet)[] Sheets =
        {
            ("sunset", "PixelArt/LongBlueSunset"), ("big_", Fish), ("sea_", Fish), ("joy_", "PixelArt/LongBlueJoy"), ("ink_", Folk), ("sam", Folk), ("margo", Folk), ("ditto", Folk), ("carry", Folk), ("dolphin", Folk),
            ("lf_", "PixelArt/LongBlueFleet"), ("st_", "PixelArt/LongBlueTales"), ("lb_sun", "PixelArt/LongBlueSails"), ("", "PixelArt/LongBlueIsles"),
        };
        private static readonly Dictionary<string, Sprite> pictures = new();
        private static readonly Dictionary<string, Sprite[]> frames = new();
        private static readonly Dictionary<string, List<WorldGlow.Lamp>> lamps = new();
        private static readonly HashSet<string> read = new();

        public static Sprite Get(string id)
        {
            Read(id);
            return pictures.TryGetValue(id, out var one) && one || pictures.TryGetValue(id + "-0", out one) && one ? one : null;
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

        /// <summary>The lamps that are painted in a picture.</summary>
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id)
        {
            Read(id);
            return lamps.TryGetValue(id, out var list) ? list : System.Array.Empty<WorldGlow.Lamp>();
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

        // The same lists as WorldArt reads: name, place from the top left, size, and the point it stands on; and the lamps, which begin with @.
        private static void Read(string id)
        {
            string path = System.Array.Find(Sheets, one => id.StartsWith(one.Kind, System.StringComparison.Ordinal)).Sheet;
            if (read.Contains(path)) return;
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

        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order)
        {
            var picture = new GameObject(name).AddComponent<SpriteRenderer>();
            picture.transform.SetParent(parent, false);
            picture.transform.localPosition = at;
            picture.sprite = sprite;
            picture.sortingOrder = order;
            picture.spriteSortPoint = SpriteSortPoint.Pivot;
            return picture;
        }
    }
}
