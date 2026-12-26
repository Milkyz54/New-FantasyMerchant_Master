using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Whose level has gone up. The greatest news comes first.</summary>
    public enum LevelKind { Hero, Merchant, Farming, Fishing }

    /// <summary>
    /// How the light of a new level goes (owner 2026-12-26). Its tune climbs until the beat, and so long the light winds up round the hero; on the
    /// chord it bursts over the hero's head. A level of a hero or of the merchant is a great show, one of a skill a small one. Lengths are pixels of
    /// the drawing, counted from the hero's feet and upwards. Nothing here changes a level: it has already gone up.
    /// </summary>
    public static class LevelUpRules
    {
        /// <summary>When the chord comes in both tunes (Doc/Dev/Sound/jingles.py: levelup and skillup).</summary>
        public const float GreatBeat = .47f, SmallBeat = .36f;
        /// <summary>When the light goes out; the words stay a little longer.</summary>
        public const float GreatDims = 1.55f, SmallDims = 1.15f;
        public const float GreatLasts = 2.5f, SmallLasts = 1.9f;

        /// <summary>A circle on the ground, seen from where we see the world (Doc/Dev/PixelArt/glory.py).</summary>
        public const float Flat = .38f;
        /// <summary>Where the star stands that the hero holds up, and the middle of it.</summary>
        public const float StarFoot = 41f, StarHeart = 51f;
        /// <summary>The lowest line of the words over a great show and over a small one, and how far one line is above the other.</summary>
        public const float GreatWords = 67f, SmallWords = 55f, LineHigh = 10f, BigHigh = 16f;
        public const string Cheer = "LEVEL UP!";
        /// <summary>The box with a message at the top of the screen: where it ends and half its width, in widths of the screen (UI/ToastQueueDisplayBridge.cs).</summary>
        public const float MessageEnds = 168f / 1920f, MessageHalf = 260f / 1920f;

        private const float Turns = 1.5f, Round = 20f, Slack = 6f, Under = 19f;
        private const string Gold = "HR000";

        public static bool Great(LevelKind kind) => kind is LevelKind.Hero or LevelKind.Merchant;

        public static float Beat(bool great) => great ? GreatBeat : SmallBeat;

        public static float Dims(bool great) => great ? GreatDims : SmallDims;

        public static float Lasts(bool great) => great ? GreatLasts : SmallLasts;

        /// <summary>The name of the colours: every hero shines as their blows do, the merchant's trade is gold, a skill has the colour of its work.</summary>
        public static string Dye(LevelKind kind, string hero) => kind switch
        {
            LevelKind.Farming => "farm",
            LevelKind.Fishing => "fish",
            LevelKind.Merchant => Gold,
            _ => WorldArt.Has("lv_seal_" + hero) ? hero : Gold,
        };

        /// <summary>The clearest of those colours, for light that is painted white.</summary>
        public static Color Light(string dye) => dye switch
        {
            "HR001" => new Color(1f, .72f, .30f),
            "HR002" => new Color(.72f, 1f, .60f),
            "HR003" => new Color(.62f, .74f, 1f),
            "HR004" => new Color(1f, .97f, .78f),
            "HR005" => new Color(1f, .42f, .54f),
            "HR006" => new Color(1f, .56f, .34f),
            "farm" => new Color(.80f, 1f, .45f),
            "fish" => new Color(.52f, .88f, 1f),
            _ => new Color(1f, .86f, .42f),
        };

        /// <summary>The line under the great words, or the only one of a skill.</summary>
        public static string Words(LevelKind kind, int level, int most)
        {
            string whose = kind switch { LevelKind.Merchant => "MERCHANT ", LevelKind.Farming => "FARMING ", LevelKind.Fishing => "FISHING ", _ => string.Empty };
            return whose + "LV. " + level + (level >= most ? " MAX" : string.Empty);
        }

        /// <summary>What a letter's picture is called.</summary>
        public static string Letter(char sign, bool big) => (big ? "lv_big_" : "lv_small_") + (sign switch { '.' => "dot", '!' => "bang", _ => sign.ToString() });

        /// <summary>
        /// A message that tells of a new level (UI/HeroLevelUpToastUiRules.cs). Its tune comes with the light, which may have to wait until the hero can
        /// be seen; other glad news keep the tune for themselves.
        /// </summary>
        public static bool IsOfALevel(string message) => message != null && message.Contains("Lv.", System.StringComparison.Ordinal);

        /// <summary>Where one of the two ribbons is with this much of its way behind it, 0 to 1: from the rim of the seal round and round the hero into the star.</summary>
        public static Vector2 Ribbon(int which, float way, out bool behind)
        {
            float turn = (which * .5f + Turns * way - .25f) * Mathf.PI * 2f, wide = Round * (1f - way * way * way);
            behind = Mathf.Sin(turn) > 0f;
            return new Vector2(Mathf.Cos(turn) * wide, Mathf.Sin(turn) * wide * Flat + StarHeart * way);
        }

        /// <summary>
        /// How far the words are moved from their place over the star. A message or the edge of the view may be in the way: then they hang a little lower,
        /// and where that is not enough, under the seal.
        /// </summary>
        /// <param name="top">Where the words end above.</param><param name="high">How high they are.</param>
        /// <param name="room">How much can be seen over the hero's feet.</param><param name="below">And how much under them.</param>
        public static float Moved(float top, float high, float room, float below)
        {
            float over = top - room;
            return over <= 0f ? 0f : over <= Slack || below < Under + high ? -over : -Under - top;
        }

        /// <summary>From nothing to its full size and a little beyond before it settles.</summary>
        public static float Pop(float t)
        {
            t = Mathf.Clamp01(t) - 1f;
            return 1f + 2.9f * t * t * t + 1.9f * t * t;
        }
    }
}
