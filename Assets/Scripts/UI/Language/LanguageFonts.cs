using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The game's own letters are Latin, Cyrillic and Thai. The thousands of Chinese, Japanese and Korean ones come from Fusion Pixel Font (by TakWolf, SIL
    /// Open Font License; made ready by Doc/Dev/Languages/fonts.py), whose dots are as large as those of the game. The fonts every Windows, Mac and Linux
    /// has are only asked for a rare sign that is not in there, such as one in a name somebody typed.
    /// </summary>
    internal static class LanguageFonts
    {
        private static readonly string[] Simplified = { "Microsoft YaHei UI", "Microsoft YaHei", "PingFang SC", "Hiragino Sans GB", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "WenQuanYi Micro Hei", "SimHei", "SimSun" };
        private static readonly string[] Traditional = { "Microsoft JhengHei UI", "Microsoft JhengHei", "PingFang TC", "Noto Sans CJK TC", "Noto Sans TC", "Source Han Sans TC", "MingLiU" };
        private static readonly string[] Japanese = { "Yu Gothic UI", "Yu Gothic", "Meiryo", "Hiragino Sans", "Hiragino Kaku Gothic ProN", "Noto Sans CJK JP", "Noto Sans JP", "MS Gothic" };
        private static readonly string[] Korean = { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR", "NanumGothic", "Gulim" };

        private static readonly Dictionary<string, TMP_FontAsset> lent = new();
        private static HashSet<string> here;
        private static string now;

        internal static void Use(string code)
        {
            Font before = PixelUi.Font;
            if (now == code || !before) return;
            now = code;
            Font mine = PixelUi.Letter(code);
            var names = new List<string> { "Merchant Pixel" };
            foreach (string own in Own(code)) names.Add("Fusion Pixel " + own);
            names.AddRange(OfTheMachine(code));
            mine.fontNames = names.ToArray();
            Lend(code);
            if (mine == before) return;
            foreach (Text text in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (text.font == before) text.font = mine;
        }

        /// <summary>The game's fonts for these signs. The first of two holds only what is drawn in another way there than in China.</summary>
        private static string[] Own(string code) => code is "zh-Hant" or "ja" ? new[] { code, "zh-Hans" } : new[] { "zh-Hans" };

        private static List<string> OfTheMachine(string code)
        {
            var all = new List<string>();
            foreach (string[] some in Order(code))
                foreach (string name in some)
                    if (Here(name) && !all.Contains(name)) all.Add(name);
            return all;
        }

        private static IEnumerable<string[]> Order(string code)
        {
            string[] first = code switch { "zh-Hant" => Traditional, "ja" => Japanese, "ko" => Korean, _ => Simplified };
            yield return first;
            foreach (string[] some in new[] { Simplified, Traditional, Japanese, Korean }) if (some != first) yield return some;
        }

        private static bool Here(string name)
        {
            here ??= new HashSet<string>(Font.GetOSInstalledFontNames());
            return here.Contains(name);
        }

        // The other kind of text has a list of its own.
        private static void Lend(string code)
        {
            TMP_FontAsset mine = PixelUi.TmpFont;
            if (!mine) return;
            mine.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
            mine.fallbackFontAssetTable.RemoveAll(lent.ContainsValue);
            if (code is not ("zh-Hans" or "zh-Hant" or "ja" or "ko")) return;
            int at = 0;
            foreach (string own in Own(code)) Add("FusionPixel-" + own, name => TMP_FontAsset.CreateFontAsset(Resources.Load<Font>("PixelArt/" + name), 60, 6, GlyphRenderMode.SDFAA, 2048, 2048));
            List<string> others = OfTheMachine(code);
            if (others.Count > 0) Add(others[0], name => TMP_FontAsset.CreateFontAsset(name, "Regular", 60));

            void Add(string name, System.Func<string, TMP_FontAsset> make)
            {
                if (!lent.TryGetValue(name, out TMP_FontAsset font) || !font)
                {
                    font = make(name);
                    if (!font) return;
                    font.name = name;
                    lent[name] = font;
                }
                mine.fallbackFontAssetTable.Insert(at++, font);
            }
        }
    }
}
