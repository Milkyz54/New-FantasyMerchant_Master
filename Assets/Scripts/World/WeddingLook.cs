using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The wedding couple in suit and gown, from Resources/PixelArt/Wedding (painted by Doc/Dev/PixelArt/couple.py, hands.py, kiss.py and wedding.py).
    /// The hero's pictures hold numbers instead of colours wherever the player had a choice; they are dyed here. The hands hold numbers only,
    /// so one set of them serves everybody. All sizes are in pixels of the stage.
    /// </summary>
    public static class WeddingLook
    {
        public enum Pose { Stand, Blink }

        public const string Folder = "PixelArt/Wedding/";
        public const int StandWidth = 180, StandHeight = 190;

        /// <summary>Pictures in one movement of a hand (hands.py). The hand that takes the ring has two: it is held out, and it rests with the ring on.</summary>
        public const int HandFrames = 18;
        /// <summary>Where the hands lie on the stage: left, top, width, height, as in BOX of hands.py.</summary>
        public static readonly RectInt Taking = new(150, 30, 330, 190), Giving = new(-110, 14, 390, 222);
        public const int RingSize = 60;
        /// <summary>Pictures in the kiss (kiss.py): both turn to each other, the lips touch, they stay, then rest brow against brow.</summary>
        public const int KissFrames = 48, KissTouch = 24, KissClosest = 30, KissStays = 34, KissParted = 46;
        /// <summary>One picture of the kiss, and the column its lips are over in every frame.</summary>
        public const int KissWidth = 250, KissHeight = 236, LipsColumn = 178;

        private const byte Numbered = 254, HandNumber = 253;
        private const int GlassesExtra = 1, PatchExtra = 6;

        private static List<(MerchantLook.Dye kind, Color32[] colours)> dyes;
        private static Dictionary<string, bool> ladies;
        private static Dictionary<string, string[]> hands;
        private static readonly Dictionary<string, byte[]> books = new();
        private static Texture2D opened;

        /// <summary>Can this person be shown at the altar?</summary>
        public static bool Knows(string npcId) => Load() && !string.IsNullOrWhiteSpace(npcId) && ladies.ContainsKey(npcId.Trim());

        public static bool IsLady(string npcId) => Load() && !string.IsNullOrWhiteSpace(npcId) && ladies.TryGetValue(npcId.Trim(), out bool lady) && lady;

        public static IReadOnlyCollection<string> Everyone => Load() ? ladies.Keys : Array.Empty<string>();

        public static Texture2D Hero(MerchantChoice look, Pose pose) => Cell(HeroPicture(look), pose, look, look.Lady, Worn(look));

        /// <summary>The merchant dressed for the road (heroes.py), for the hero window.</summary>
        public static Texture2D Traveller(MerchantChoice look, Pose pose) => Cell($"{HeroPortrait.Folder}trip_{look.Hair}{(look.Lady ? 'd' : 'g')}", pose, look, false, Worn(look));

        private static string HeroPicture(MerchantChoice look) => $"hero_{look.Hair}{(look.Lady ? 'd' : 'g')}";

        private static string Worn(MerchantChoice look) => look.Extra switch { GlassesExtra => "glasses", PatchExtra => "patch", _ => null };

        public static Texture2D Spouse(string npcId, Pose pose) => Cell("npc_" + npcId.Trim(), pose, default, IsLady(npcId), null);

        /// <summary>The hero's hand: in the first frame thumb and finger hold the ring, in the last they have let go.</summary>
        public static Texture2D GivingHand(MerchantChoice look, int frame) => Hand("give_", look.Lady, "hero", frame, HandFrames, Giving, look);

        /// <summary>The hand that takes the ring: at ease to held out, then once more as many with the ring on the finger.</summary>
        public static Texture2D TakingHand(string npcId, int frame) => Hand("take_", IsLady(npcId), npcId.Trim(), frame, HandFrames * 2, Taking, default);

        public static Texture2D HeroKiss(MerchantChoice look, int frame) => Kissing(HeroPicture(look), frame, look, look.Lady ? "kiss_veil_hero" : null, Worn(look));

        public static Texture2D SpouseKiss(string npcId, int frame) => Kissing("npc_" + npcId.Trim(), frame, default, IsLady(npcId) ? "kiss_veil_spouse" : null, null);

        /// <summary>Lets go of the files the frames were taken from.</summary>
        public static void Forget()
        {
            books.Clear();
            if (!opened) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(opened);
            else UnityEngine.Object.DestroyImmediate(opened);
            opened = null;
        }

        /// <summary>One step of the walk down the carpet: 0 stands, 1 and 2 step.</summary>
        public static Texture2D SpouseWalk(string npcId, int step) => Whole($"walk_{npcId.Trim()}-{step}", default);

        public static Texture2D Ring(bool front) => Whole(front ? "ring_front" : "ring_back", default);

        private static Texture2D Whole(string picture, MerchantChoice look)
        {
            var from = Resources.Load<Texture2D>(Folder + picture);
            return from && Load() ? Finish(Dyed(from, 0, from.width, from.height, look), from.width, from.height, picture) : null;
        }

        /// <summary>A hand in this person's colours. Pixels are numbers from 1; the palette says a colour, or #n for one of the player's own.</summary>
        private static Texture2D Hand(string movement, bool lady, string who, int frame, int frames, RectInt box, MerchantChoice look)
        {
            frame = Mathf.Clamp(frame, 0, frames - 1);
            if (!Load() || !hands.TryGetValue(who, out string[] paints) || Open(movement + (lady ? 'd' : 'g'), frame) is not { } to) return null;
            var palette = new Color32[paints.Length];
            for (int i = 0; i < palette.Length; i++) palette[i] = paints[i][0] == '#' ? Dyed(int.Parse(paints[i].Substring(1), CultureInfo.InvariantCulture), look) : Colour(paints[i]);
            for (int i = 0; i < to.Length; i++) to[i] = to[i].a == HandNumber ? palette[to[i].r - 1] : default;
            return Finish(to, box.width, box.height, movement + who + "_" + frame);
        }

        private static Texture2D Kissing(string who, int frame, MerchantChoice look, string veil, string extra)
        {
            frame = Mathf.Clamp(frame, 0, KissFrames - 1);
            if (!Load() || Open("kiss_" + who, frame) is not { } to) return null;
            for (int i = 0; i < to.Length; i++) if (to[i].a == Numbered) to[i] = Dyed(to[i].r + to[i].g * 256, look);
            if (extra != null && Open("kiss_" + extra, frame) is { } worn) Over(to, worn);
            if (veil != null && Open(veil, frame) is { } sheer) Over(to, sheer);
            return Finish(to, KissWidth, KissHeight, "kiss_" + who + "_" + frame);
        }

        /// <summary>One frame of a movement. A .bytes file holds how many there are, how long each one is, and then the frames as small PNG pictures.</summary>
        private static Color32[] Open(string book, int frame)
        {
            if (!books.TryGetValue(book, out byte[] all))
            {
                var file = Resources.Load<TextAsset>(Folder + book);
                if (!file) return null;
                books[book] = all = file.bytes;
            }
            int count = BitConverter.ToInt32(all, 0), at = 4 + count * 4;
            if (frame >= count) return null;
            for (int i = 0; i < frame; i++) at += BitConverter.ToInt32(all, 4 + i * 4);
            var one = new byte[BitConverter.ToInt32(all, 4 + frame * 4)];
            Buffer.BlockCopy(all, at, one, 0, one.Length);
            if (!opened) opened = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
            return opened.LoadImage(one) ? opened.GetPixels32() : null;
        }

        private static Texture2D Cell(string picture, Pose pose, MerchantChoice look, bool veiled, string extra)
        {
            var from = Resources.Load<Texture2D>(picture.StartsWith(HeroPortrait.Folder, StringComparison.Ordinal) ? picture : Folder + picture);
            if (!from || !Load()) return null;
            const int w = StandWidth, h = StandHeight;
            int x = (int)pose * w;
            Color32[] to = Dyed(from, x, w, h, look);
            if (extra != null && Resources.Load<Texture2D>(Folder + extra) is { } worn && worn) Over(to, Dyed(worn, x, w, h, look));
            if (veiled && Resources.Load<Texture2D>(Folder + "veil_stand") is { } veil && veil) Over(to, Dyed(veil, 0, w, h, look));
            return Finish(to, w, h, picture + "_" + pose);
        }

        // Rows are counted from the top of the picture, as painted; textures count from the bottom.
        private static Color32[] Dyed(Texture2D from, int x, int w, int h, MerchantChoice look) => Dyed(from.GetPixels32(), from.width, x, from.height - h, w, h, look);

        private static Color32[] Dyed(Color32[] all, int width, int x, int y, int w, int h, MerchantChoice look)
        {
            var to = new Color32[w * h];
            for (int row = 0; row < h; row++)
                for (int column = 0; column < w; column++)
                {
                    Color32 p = all[(y + row) * width + x + column];
                    to[row * w + column] = p.a == Numbered ? Dyed(p.r + p.g * 256, look) : p;
                }
            return to;
        }

        private static Color32 Dyed(int number, MerchantChoice look)
        {
            var (kind, colours) = dyes[number];
            return colours[kind switch { MerchantLook.Dye.Skin => look.Skin, MerchantLook.Dye.Hair => look.HairColour, _ => look.Shirt }];
        }

        private static Color32 Colour(string hex)
        {
            int rgb = int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }

        private static void Over(Color32[] to, Color32[] sheer)
        {
            for (int i = 0; i < to.Length; i++)
            {
                Color32 s = sheer[i], d = to[i];
                if (s.a == 0) continue;
                if (d.a == 0) { to[i] = s; continue; }
                to[i] = Color32.Lerp(d, new Color32(s.r, s.g, s.b, 255), s.a / 255f);
            }
        }

        private static Texture2D Finish(Color32[] pixels, int w, int h, string name)
        {
            var picture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Wedding_" + name, hideFlags = HideFlags.DontSave };
            picture.SetPixels32(pixels);
            picture.Apply(false, Application.isPlaying);                        // there are many: in the game they lie with the graphics card only
            return picture;
        }

        private static bool Load()
        {
            if (dyes != null) return true;
            var list = Resources.Load<TextAsset>(Folder + "Dyes");
            if (!list) return false;
            var found = new List<(MerchantLook.Dye, Color32[])>();
            var who = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            var palettes = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in list.text.Split('\n'))
            {
                string[] part = line.Trim().Split(' ');
                if (part.Length == 3 && part[0] == "who") who[part[1]] = part[2] == "1";
                if (part[0] == "hand") { palettes[part[1]] = part[2..]; continue; }
                if (part.Length != MerchantLook.Choices + 1) continue;
                var colours = new Color32[MerchantLook.Choices];
                for (int i = 0; i < colours.Length; i++) colours[i] = Colour(part[i + 1]);
                found.Add(((MerchantLook.Dye)Enum.Parse(typeof(MerchantLook.Dye), part[0], true), colours));
            }
            ladies = who;
            hands = palettes;
            dyes = found;
            return true;
        }
    }
}
