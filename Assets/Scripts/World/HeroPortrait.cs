using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The heroes, large, from Resources/PixelArt/Heroes (painted by Doc/Dev/PixelArt/heroes.py): eyes open on the left half of a picture, shut on
    /// the right. The merchant looks the way the player made them.
    /// </summary>
    public static class HeroPortrait
    {
        public const string Folder = "PixelArt/Heroes/", Merchant = "HR000", Zincrae = "zincrae", Near = "large_";
        public const int Width = WeddingLook.StandWidth, Height = WeddingLook.StandHeight;

        private const byte Body = 30, Rim = 255;

        private static readonly Rect Open = new(0f, 0f, .5f, 1f), Shut = new(.5f, 0f, .5f, 1f), Whole = new(0f, 0f, 1f, 1f);
        private static readonly System.Collections.Generic.Dictionary<string, Texture2D> shades = new();
        private static readonly Texture2D[] merchant = new Texture2D[2];
        private static MerchantChoice made;

        public static bool Knows(string id) => !string.IsNullOrWhiteSpace(id) && (id.Trim() == Merchant || Sheet(id));

        private static Texture2D Sheet(string id) => Resources.Load<Texture2D>(Folder + id.Trim());

        /// <summary>The picture, and the part of it to show. Null when there is none.</summary>
        public static (Texture2D picture, Rect part) Get(string id, bool shut = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return (null, Whole);
            if (id.Trim() != Merchant) return (Sheet(id), shut ? Shut : Open);
            MerchantChoice now = MerchantLook.Current;
            if (!now.Equals(made))
            {
                for (int i = 0; i < merchant.Length; i++) Forget(ref merchant[i]);
                made = now;
            }

            int which = shut ? 1 : 0;
            if (!merchant[which]) merchant[which] = WeddingLook.Traveller(now, shut ? WeddingLook.Pose.Blink : WeddingLook.Pose.Stand);
            return (merchant[which], Whole);
        }

        /// <summary>The same person half as large again, lit from behind (painted by splash.py). Null when there is none.</summary>
        public static (Texture2D picture, Rect part) Large(string id, bool shut = false) => string.IsNullOrWhiteSpace(id) ? (null, Whole) : (Sheet(Near + id.Trim()), shut ? Shut : Open);

        /// <summary>The outline of the large picture.</summary>
        public static Texture2D LargeShade(string id) => string.IsNullOrWhiteSpace(id) ? null : Shade(Near + id.Trim());

        /// <summary>Only the outline of a hero nobody has met: dark, with a white rim where light would fall. Made to be coloured.</summary>
        public static Texture2D Shade(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Trim() == Merchant) return null;
            id = id.Trim();
            if (shades.TryGetValue(id, out Texture2D known) && known) return known;
            Texture2D from = Sheet(id);
            if (!from) return null;
            Color32[] all = from.GetPixels32();
            int wide = from.width / 2, high = from.height;
            var to = new Color32[wide * high];
            bool Solid(int x, int y) => x >= 0 && x < wide && y >= 0 && y < high && all[y * from.width + x].a > 0;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    if (!Solid(x, y)) continue;
                    bool edge = !Solid(x - 1, y) || !Solid(x + 1, y) || y + 1 < high && !Solid(x, y + 1);
                    Color32 p = all[y * from.width + x];
                    byte tone = edge ? Rim : (byte)(Body + (p.r + p.g + p.b) / 24);
                    to[y * wide + x] = new Color32(tone, tone, tone, 255);
                }

            var shade = new Texture2D(wide, high, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Shade_" + id, hideFlags = HideFlags.DontSave };
            shade.SetPixels32(to);
            shade.Apply(false, false);
            return shades[id] = shade;
        }

        private static void Forget(ref Texture2D picture)
        {
            if (picture)
            {
                if (Application.isPlaying) Object.Destroy(picture);
                else Object.DestroyImmediate(picture);
            }

            picture = null;
        }
    }
}
