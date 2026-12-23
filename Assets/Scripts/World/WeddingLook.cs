using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The wedding couple in suit and gown, from Resources/PixelArt/Wedding (painted by Doc/Dev/PixelArt/couple.py and wedding.py).
    /// The hero's pictures hold numbers instead of colours wherever the player had a choice; they are dyed here.
    /// </summary>
    public static class WeddingLook
    {
        public enum Pose { Stand, Blink, Look, Kiss }

        public const string Folder = "PixelArt/Wedding/";
        public const int StandWidth = 180, StandHeight = 190, CloseWidth = 250, CloseHeight = 236;

        /// <summary>Pictures in one movement of a hand (hands.py). The hand that takes the ring has two: it is held out, and it rests with the ring on.</summary>
        public const int HandFrames = 18;
        /// <summary>Where the hands lie on the stage: left, top, width, height, as in BOX of hands.py.</summary>
        public static readonly RectInt Taking = new(150, 30, 330, 190), Giving = new(-110, 14, 390, 222);
        public const int RingSize = 60;
        private const int TakingRow = 6, GivingRow = 5;                       // frames side by side on the sheet

        private const byte Numbered = 254;
        private const int GlassesExtra = 1, PatchExtra = 6;

        private static List<(MerchantLook.Dye kind, Color32[] colours)> dyes;
        private static Dictionary<string, bool> ladies;
        private static readonly Dictionary<string, (Color32[] pixels, int width, int height)> sheets = new();

        /// <summary>Can this person be shown at the altar?</summary>
        public static bool Knows(string npcId) => Load() && !string.IsNullOrWhiteSpace(npcId) && ladies.ContainsKey(npcId.Trim());

        public static bool IsLady(string npcId) => Load() && !string.IsNullOrWhiteSpace(npcId) && ladies.TryGetValue(npcId.Trim(), out bool lady) && lady;

        public static IReadOnlyCollection<string> Everyone => Load() ? ladies.Keys : Array.Empty<string>();

        public static Texture2D Hero(MerchantChoice look, Pose pose)
        {
            string extra = look.Extra switch { GlassesExtra => "glasses", PatchExtra => "patch", _ => null };
            return Cell($"hero_{look.Hair}{(look.Lady ? 'd' : 'g')}", pose, look, look.Lady, extra);
        }

        public static Texture2D Spouse(string npcId, Pose pose) => Cell("npc_" + npcId.Trim(), pose, default, IsLady(npcId), null);

        /// <summary>The hero's hand: in the first frame thumb and finger hold the ring, in the last they have let go.</summary>
        public static Texture2D GivingHand(MerchantChoice look, int frame) => Frame("give_" + (look.Lady ? 'd' : 'g'), frame, HandFrames, GivingRow, Giving, look);

        /// <summary>The hand that takes the ring: at ease to held out, then once more as many with the ring on the finger.</summary>
        public static Texture2D TakingHand(string npcId, int frame) => Frame("take_" + npcId.Trim(), frame, HandFrames * 2, TakingRow, Taking, default);

        /// <summary>Lets go of the sheets the frames were cut from.</summary>
        public static void Forget() => sheets.Clear();

        /// <summary>One step of the walk down the carpet: 0 stands, 1 and 2 step.</summary>
        public static Texture2D SpouseWalk(string npcId, int step) => Whole($"walk_{npcId.Trim()}-{step}", default);

        public static Texture2D Ring(bool front) => Whole(front ? "ring_front" : "ring_back", default);

        private static Texture2D Whole(string picture, MerchantChoice look)
        {
            var from = Resources.Load<Texture2D>(Folder + picture);
            return from && Load() ? Finish(Dyed(from, 0, from.width, from.height, look), from.width, from.height, picture) : null;
        }

        private static Texture2D Frame(string picture, int frame, int frames, int row, RectInt box, MerchantChoice look)
        {
            if (!Load()) return null;
            if (!sheets.TryGetValue(picture, out var sheet))
            {
                var from = Resources.Load<Texture2D>(Folder + picture);
                if (!from) return null;
                sheets[picture] = sheet = (from.GetPixels32(), from.width, from.height);
            }
            frame = Mathf.Clamp(frame, 0, frames - 1);
            Color32[] to = Dyed(sheet.pixels, sheet.width, frame % row * box.width, sheet.height - (frame / row + 1) * box.height, box.width, box.height, look);
            return Finish(to, box.width, box.height, picture + "_" + frame);
        }

        private static Texture2D Cell(string picture, Pose pose, MerchantChoice look, bool veiled, string extra)
        {
            var from = Resources.Load<Texture2D>(Folder + picture);
            if (!from || !Load()) return null;
            bool close = pose >= Pose.Look;
            int w = close ? CloseWidth : StandWidth, h = close ? CloseHeight : StandHeight, x = close ? StandWidth * 2 + (pose - Pose.Look) * CloseWidth : (int)pose * StandWidth;
            Color32[] to = Dyed(from, x, w, h, look);
            if (extra != null && Resources.Load<Texture2D>(Folder + extra) is { } worn && worn) Over(to, Dyed(worn, x, w, h, look));
            if (veiled && Resources.Load<Texture2D>(Folder + (close ? "veil_close" : "veil_stand")) is { } veil && veil) Over(to, Dyed(veil, 0, w, h, look));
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
                    if (p.a == Numbered)
                    {
                        var (kind, colours) = dyes[p.r + p.g * 256];
                        p = colours[kind switch { MerchantLook.Dye.Skin => look.Skin, MerchantLook.Dye.Hair => look.HairColour, _ => look.Shirt }];
                    }
                    to[row * w + column] = p;
                }
            return to;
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
            picture.Apply(false, false);
            return picture;
        }

        private static bool Load()
        {
            if (dyes != null) return true;
            var list = Resources.Load<TextAsset>(Folder + "Dyes");
            if (!list) return false;
            var found = new List<(MerchantLook.Dye, Color32[])>();
            var who = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in list.text.Split('\n'))
            {
                string[] part = line.Trim().Split(' ');
                if (part.Length == 3 && part[0] == "who") who[part[1]] = part[2] == "1";
                if (part.Length != MerchantLook.Choices + 1) continue;
                var colours = new Color32[MerchantLook.Choices];
                for (int i = 0; i < colours.Length; i++)
                {
                    int rgb = int.Parse(part[i + 1], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    colours[i] = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
                }
                found.Add(((MerchantLook.Dye)Enum.Parse(typeof(MerchantLook.Dye), part[0], true), colours));
            }
            ladies = who;
            dyes = found;
            return true;
        }
    }
}
