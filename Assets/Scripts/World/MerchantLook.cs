using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>What the player chose for the merchant on the New Game screen. Every number runs from 0 to 9.</summary>
    public readonly struct MerchantChoice : IEquatable<MerchantChoice>
    {
        public readonly int Skin, Hair, HairColour, Shirt, Trousers, Extra;
        public readonly bool Lady;

        public MerchantChoice(int skin, int hair, int hairColour, int shirt, int trousers, int extra, bool lady)
        {
            Skin = Limit(skin);
            Hair = Limit(hair);
            HairColour = Limit(hairColour);
            Shirt = Limit(shirt);
            Trousers = Limit(trousers);
            Extra = Limit(extra);
            Lady = lady;
        }

        private static int Limit(int value) => Mathf.Clamp(value, 0, MerchantLook.Choices - 1);

        public bool Equals(MerchantChoice other) => Skin == other.Skin && Hair == other.Hair && HairColour == other.HairColour
            && Shirt == other.Shirt && Trousers == other.Trousers && Extra == other.Extra && Lady == other.Lady;
        public override bool Equals(object other) => other is MerchantChoice choice && Equals(choice);
        public override int GetHashCode() => HashCode.Combine(Skin, Hair, HairColour, Shirt, Trousers, Extra, Lady);
    }

    /// <summary>
    /// Puts the merchant together from the layers in Resources/PixelArt/Merchant (drawn by Doc/Dev/PixelArt/merchant.py): hair behind,
    /// body, hair in front, one extra. The finished pictures go into <see cref="WorldArt"/> as "hero", where every other figure is.
    /// </summary>
    public static class MerchantLook
    {
        public const string Id = "hero";
        public const int Choices = 10;
        public const string SheetPath = "PixelArt/Merchant";

        /// <summary>The kinds of colour a layer can hold, in the order of their opacity: 254, 253, 252, 251.</summary>
        public enum Dye { Skin, Hair, Shirt, Trousers }

        private const int W = 34, H = 46, Foot = 44, Middle = 17;                 // rows count from the top, like the drawings
        private const int BentW = 46, LyingW = 50, LyingH = 36, SoulH = 50;
        private const int WorkPoses = WorldArms.Poses, WorkFrom = 266, WalkFrom = WorkFrom + WorkPoses * W, BackFrom = WalkFrom + WalkSteps * W, SitFrom = BackFrom + (1 + WalkSteps) * W, SheetW = SitFrom + 3 * W, SheetH = 52;
        private const int WalkSteps = 8;
        private static readonly Color32[] Pale = { new(95, 139, 224, 255), new(156, 194, 250, 255), new(212, 232, 255, 255), new(242, 249, 255, 255), new(255, 255, 255, 255) };

        private static Dictionary<string, Vector2Int> cells;
        private static readonly Dictionary<Dye, List<Color32[]>> dyes = new();
        private static readonly Dictionary<Dye, Color32[]> swatches = new();
        private static Color32[] layers;
        private static int layersW, layersH;
        private static Texture2D sheet;
        private static Color32[] page;

        public static MerchantChoice Current { get; private set; }

        /// <summary>The colour of a choice, for the buttons of the New Game screen.</summary>
        public static Color32 Swatch(Dye kind, int choice) => Load() ? swatches[kind][Mathf.Clamp(choice, 0, Choices - 1)] : new Color32(200, 200, 200, 255);

        /// <summary>Dresses the merchant. The pictures stay the same objects, so everyone who shows them changes at once.</summary>
        public static bool Wear(MerchantChoice choice) => Wear(choice, 0);

        private static int outfit;
        internal static bool Wear(MerchantChoice choice, int row)
        {
            if (!Load()) return false;
            if (sheet && choice.Equals(Current) && outfit == row) return true;
            outfit = row;
            bool first = !sheet;
            if (first)
            {
                sheet = new Texture2D(SheetW, SheetH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "MerchantOwnLook", hideFlags = HideFlags.DontSave };
                page = new Color32[SheetW * SheetH];
            }
            Current = choice;
            Array.Clear(page, 0, page.Length);
            for (int pose = 0; pose < 3; pose++) Put(Figure(choice, pose), W, H, pose * W);
            Put(Bend(Figure(choice, 3)), BentW, H, 3 * W);
            Color32[] calm = Figure(choice, 4);
            for (int f = 0; f < 2; f++) Put(Soul(calm, f), W, SoulH, 3 * W + BentW + f * W);
            Put(Fall(Figure(choice, 5)), LyingW, LyingH, 5 * W + BentW);
            for (int work = 0; work < WorkPoses; work++) Put(Figure(choice, 6 + work), W, H, WorkFrom + work * W);
            for (int step = 0; step < WalkSteps; step++) Put(Walking(choice, step), W, H, WalkFrom + step * W);
            for (int step = 0; step <= WalkSteps; step++) Put(Behind(choice, step), W, H, BackFrom + step * W);
            for (int breath = 0; breath < 3; breath++) Put(Sitting(choice, breath), W, H, SitFrom + breath * W);
            sheet.SetPixels32(page);
            sheet.Apply(false, false);
            if (!first) return true;
            for (int pose = 0; pose < 3; pose++) Name($"{Id}-{pose}", pose * W, W, H, Middle, Foot);
            Name(Id + "_hurt", 3 * W, BentW, H, Middle + 6, Foot);
            for (int f = 0; f < 2; f++) Name($"{Id}_soul-{f}", 3 * W + BentW + f * W, W, SoulH, Middle, Foot);
            Name(Id + "_down", 5 * W + BentW, LyingW, LyingH, 24, 33);
            for (int work = 0; work < WorkPoses; work++) Name($"{Id}{WorldArms.Suffix}-{work}", WorkFrom + work * W, W, H, Middle, Foot);
            for (int step = 0; step < WalkSteps; step++) Name($"{Id}{WorldArtSkin.WalkSuffix}-{step}", WalkFrom + step * W, W, H, Middle, Foot);
            for (int step = 0; step <= WalkSteps; step++) Name($"{Id}{WorldArtSkin.BackSuffix}-{step}", BackFrom + step * W, W, H, Middle, Foot);
            for (int breath = 0; breath < 3; breath++) Name($"{Id}{WorldArtSkin.SitSuffix}-{breath}", SitFrom + breath * W, W, H, Middle, Foot);
            return true;
        }

        private static void Name(string id, int x, int w, int h, int px, int py)
        {
            var sprite = Sprite.Create(sheet, new Rect(x, SheetH - h, w, h), new Vector2((float)px / w, 1f - (float)py / h), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = id;
            sprite.hideFlags = HideFlags.DontSave;
            WorldArt.Put(id, sprite);
        }

        private static void Put(Color32[] picture, int w, int h, int x)
        {
            for (int y = 0; y < h; y++) Array.Copy(picture, y * w, page, (SheetH - 1 - y) * SheetW + x, w);
        }

        // Poses: 0 stands, 1 and 2 step, 3 is struck, 4 has closed eyes, 5 has fallen, from 6 on at work (folk.py: WORK).
        private static readonly int[] Sinks = { -1, 0, 1, 1, 3, 3, 0, 1, 3, -1, 3, 3, 0, 1, 2, -1, 0, 0, 0, -1, -1, -1, -1, -1, 0, 0, 1, 1, 1, 2, 2, 1, 1, 1 };

        private static Color32[] Figure(MerchantChoice look, int pose)
        {
            var picture = new Color32[W * H];
            int step = pose is 1 or 2 ? pose : 0, up = step > 0 ? -1 : pose >= 6 ? Sinks[pose - 6] : 0;
            Layer(picture, $"back{look.Hair}-{step}", step > 0 ? 0 : up, look);
            Layer(picture, $"body{(look.Lady ? 1 : 0)}-{pose}", 0, look);
            Layer(picture, "hair" + look.Hair, up, look);
            Layer(picture, "extra" + look.Extra, up, look);
            HeroOutfit.Paint(picture, outfit, up, false);
            Layer(picture, $"arm{(look.Lady ? 1 : 0)}-{pose}", 0, look);              // lifted in front of the hair
            return picture;
        }

        // How high the head is and which way the hair swings in each picture of the walk (folk.py: RISE, TRAIL).
        private static readonly int[] Rise = { 0, 0, -1, -1, 0, 0, -1, -1 }, Trail = { 0, 1, 1, 1, 0, -1, -1, -1 };

        private static Color32[] Walking(MerchantChoice look, int step)
        {
            var picture = new Color32[W * H];
            int hair = Trail[step] switch { 1 => 1, -1 => 2, _ => 0 };        // the two swinging ones are drawn one row up already
            Layer(picture, $"back{look.Hair}-{hair}", Rise[step] + (hair > 0 ? 1 : 0), look);
            Layer(picture, $"body{(look.Lady ? 1 : 0)}-w{step}", 0, look);
            Layer(picture, "hair" + look.Hair, Rise[step], look);
            Layer(picture, "extra" + look.Extra, Rise[step], look);
            HeroOutfit.Paint(picture, outfit, Rise[step], false);
            return picture;
        }

        // How far the head sinks when the merchant sits down to rest: breathing in, breathing out, blinking (folk.py: LOWER).
        private static readonly int[] Lower = { 4, 5, 5 };

        private static Color32[] Sitting(MerchantChoice look, int breath)
        {
            var picture = new Color32[W * H];
            Layer(picture, $"back{look.Hair}-0", Lower[breath], look);
            Layer(picture, $"body{(look.Lady ? 1 : 0)}-s{breath}", 0, look);
            Layer(picture, "hair" + look.Hair, Lower[breath], look);
            Layer(picture, "extra" + look.Extra, Lower[breath], look);
            HeroOutfit.Paint(picture, outfit, Lower[breath], false);
            return picture;
        }

        /// <summary>Seen from behind: 0 stands, from 1 on walks away from us (folk.py: behind, crown).</summary>
        private static Color32[] Behind(MerchantChoice look, int step)
        {
            var picture = new Color32[W * H];
            int up = step > 0 ? Rise[step - 1] : 0, sway = step > 0 ? Trail[step - 1] switch { 1 => 1, -1 => 2, _ => 0 } : 0;
            Layer(picture, $"body{(look.Lady ? 1 : 0)}-a{step}", 0, look);
            Layer(picture, $"crown{look.Hair}-{sway}", up, look);
            Layer(picture, $"extra{look.Extra}-a", up, look);
            HeroOutfit.Paint(picture, outfit, up, true);
            return picture;
        }

        /// <summary>The merchant in wedding clothes for the walk down the carpet: 0 stands, 1 and 2 step. The caller owns the picture.</summary>
        public static Texture2D WeddingWalk(MerchantChoice look, int step)
        {
            if (!Load()) return null;
            var picture = new Color32[W * H];
            int up = step > 0 ? -1 : 0;
            if (look.Lady) Layer(picture, "wedveil-" + step, 0, look);
            Layer(picture, $"back{look.Hair}-{step}", 0, look);
            Layer(picture, $"wed{(look.Lady ? 1 : 0)}-{step}", 0, look);
            Layer(picture, "hair" + look.Hair, up, look);
            if (look.Lady) Layer(picture, "wedtop", up, look);
            var to = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "MerchantWedding", hideFlags = HideFlags.DontSave };
            var rows = new Color32[W * H];
            for (int y = 0; y < H; y++) Array.Copy(picture, y * W, rows, (H - 1 - y) * W, W);
            to.SetPixels32(rows);
            to.Apply(false, false);
            return to;
        }

        private static void Layer(Color32[] picture, string cell, int up, MerchantChoice look)
        {
            if (!cells.TryGetValue(cell, out Vector2Int at)) return;
            for (int y = Mathf.Max(0, up); y < H + Mathf.Min(0, up); y++)
                for (int x = 0; x < W; x++)
                {
                    Color32 p = layers[(layersH - 1 - (at.y + y - up)) * layersW + at.x + x];
                    if (p.a == 0) continue;
                    if (p.a is >= 251 and <= 254)
                    {
                        var kind = (Dye)(254 - p.a);
                        p = dyes[kind][p.r + p.g * 256][kind switch { Dye.Skin => look.Skin, Dye.Hair => look.HairColour, Dye.Shirt => look.Shirt, _ => look.Trousers }];
                    }
                    if (p.a == 255 || picture[y * W + x].a == 0) picture[y * W + x] = p;
                }
        }

        // The three below do in the game what folk.py does for the other heroes: reel(), fall() and clay.py's spirit().
        private static Color32[] Bend(Color32[] from)
        {
            var to = new Color32[BentW * H];
            for (int y = 0; y < H; y++)
            {
                int shift = y >= 40 ? 6 : 6 - Mathf.RoundToInt((40 - y) * .13f);
                for (int x = 0; x < W; x++) to[y * BentW + x + shift] = from[y * W + x];
            }
            void Star(int x, int y, Color32 c)
            {
                for (int i = -1; i < 2; i++) { to[y * BentW + x + i] = c; to[(y + i) * BentW + x] = c; }
            }
            Star(37, 12, Color.white);
            Star(41, 7, new Color32(255, 228, 90, 255));
            Star(42, 15, Color.white);
            return to;
        }

        private static Color32[] Fall(Color32[] from)
        {
            var to = new Color32[LyingW * LyingH];
            for (int y = 0; y < LyingH; y++)
                for (int x = 0; x < LyingW; x++)
                    if (Mathf.Pow((x - 24f) / 21f, 2) + Mathf.Pow((y - 32f) / 2.4f, 2) <= 1f) to[y * LyingW + x] = new Color32(48, 33, 53, 80);
            for (int y = 0; y < H; y++)
                for (int x = 0; x + 3 < LyingH && x < W; x++)
                    if (from[y * W + x].a > 200) to[(x + 3) * LyingW + y + 1] = from[y * W + x];
            return to;
        }

        private static Color32[] Soul(Color32[] from, int frame)
        {
            var to = new Color32[W * SoulH];
            bool Solid(int x, int y) => x >= 0 && x < W && y >= 0 && y < H && from[y * W + x].a > 200;
            int x0 = W, x1 = 0, y0 = H, y1 = 0;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    if (Solid(x, y)) { x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
            float middle = (x0 + x1) * .5f, tail = y0 + (y1 - y0) * .58f;
            for (int y = y0; y <= y1; y++)
            {
                float k = Mathf.Max(0f, (y - tail) / (y1 - tail + 1f)), thin = 1f - .82f * k, sway = Mathf.Sin(y * .42f + frame * Mathf.PI) * 3.2f * k;
                for (int x = 0; x < W; x++)
                {
                    int a = Mathf.RoundToInt(middle + (x - middle - sway) / thin);
                    if (!Solid(a, y)) continue;
                    Color32 p = from[y * W + a];
                    float v = (.3f * p.r + .59f * p.g + .11f * p.b) / 255f;
                    bool rim = !Solid(a + 1, y) || !Solid(a - 1, y) || !Solid(a, y - 1);
                    Color32 light = Pale[rim ? 4 : v < .16f ? 0 : v < .42f ? 2 : v < .7f ? 3 : 4];
                    light.a = (byte)Mathf.RoundToInt((rim ? 250 : 226) * (1f - k * .7f));
                    to[y * W + x] = light;
                }
            }
            return to;
        }

        private static bool Load()
        {
            if (cells != null) return true;
            var picture = Resources.Load<Texture2D>(SheetPath);
            var list = Resources.Load<TextAsset>(SheetPath);
            if (!picture || !list || !picture.isReadable) return false;
            layers = picture.GetPixels32();
            layersW = picture.width;
            layersH = picture.height;
            var found = new Dictionary<string, Vector2Int>(StringComparer.Ordinal);
            foreach (Dye kind in Enum.GetValues(typeof(Dye))) dyes[kind] = new List<Color32[]>();
            foreach (string line in list.text.Split('\n'))
            {
                string[] part = line.Trim().Split(' ');
                if (part.Length == 3) found[part[0]] = new Vector2Int(int.Parse(part[1], CultureInfo.InvariantCulture), int.Parse(part[2], CultureInfo.InvariantCulture));
                else if (part.Length == Choices + 2)
                {
                    bool swatch = part[0] == "swatch";
                    var kind = (Dye)Enum.Parse(typeof(Dye), part[swatch ? 1 : 0], true);
                    var colours = new Color32[Choices];
                    for (int i = 0; i < Choices; i++)
                    {
                        int rgb = int.Parse(part[i + 2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        colours[i] = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
                    }
                    if (swatch) swatches[kind] = colours;
                    else dyes[kind].Add(colours); // listed in the order of their numbers
                }
            }
            cells = found;
            return true;
        }
    }
}
