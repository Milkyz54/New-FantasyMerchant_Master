using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The pictures only the open sea needs: the islands, the sunset, the pages of the Sea Book. They are large, so they are read when the boat sails and let go
    /// when it is home; the boat itself is in the game's own sheets because it lies at the lake too.
    /// </summary>
    public static class SeaArt
    {
        private const string Isles = "PixelArt/LongBlueIsles", Evening = "PixelArt/LongBlueSunset", Fish = "PixelArt/LongBlueFish", Joy = "PixelArt/LongBlueJoy";
        private static readonly Dictionary<string, Sprite> pictures = new();

        public static Sprite Get(string id)
        {
            bool Of(string kind) => id.StartsWith(kind, System.StringComparison.Ordinal);
            string sheet = Of("sunset") ? Evening : Of("big_") || Of("sea_") ? Fish : Of("joy_") ? Joy : Isles;
            if (pictures.TryGetValue(id, out var known) && known) return known;
            Read(sheet);
            return pictures.TryGetValue(id, out known) && known ? known : null;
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
            if (!Application.isPlaying) return;
            foreach (var sheet in sheets) Resources.UnloadAsset(sheet);
        }

        // The same list as WorldArt reads: name, place from the top left, size, and the point it stands on.
        private static void Read(string path)
        {
            var sheet = Resources.Load<Texture2D>(path);
            var list = Resources.Load<TextAsset>(path);
            if (!sheet || !list) return;
            foreach (var line in list.text.Split('\n'))
            {
                var part = line.Trim().Split(' ');
                if (part.Length != 7 || part[0] == "@" || pictures.TryGetValue(part[0], out var known) && known) continue;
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
