using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The game's own letters are Latin, Cyrillic and Thai. The thousands of Chinese, Japanese and Korean ones come from the fonts every Windows, Mac and
    /// Linux has for them; which ones are asked first depends on the language, because the same sign is drawn a little differently in each.
    /// </summary>
    internal static class LanguageFonts
    {
        private static readonly string[] Simplified = { "Microsoft YaHei UI", "Microsoft YaHei", "PingFang SC", "Hiragino Sans GB", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "WenQuanYi Micro Hei", "SimHei", "SimSun" };
        private static readonly string[] Traditional = { "Microsoft JhengHei UI", "Microsoft JhengHei", "PingFang TC", "Noto Sans CJK TC", "Noto Sans TC", "Source Han Sans TC", "MingLiU" };
        private static readonly string[] Japanese = { "Yu Gothic UI", "Yu Gothic", "Meiryo", "Hiragino Sans", "Hiragino Kaku Gothic ProN", "Noto Sans CJK JP", "Noto Sans JP", "MS Gothic" };
        private static readonly string[] Korean = { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR", "NanumGothic", "Gulim" };

        private static readonly List<TMP_FontAsset> lent = new();
        private static HashSet<string> here;
        private static string now;

        internal static void Use(string code)
        {
            if (now == code || !PixelUi.Font) return;
            now = code;
            PixelUi.Font.fontNames = Names(code);
            Lend(code);
        }

        /// <summary>The names of the languages, each in its own letters, are drawn while any language is chosen, also English.</summary>
        internal static void ForTheNames()
        {
            if (now == null) Use(GameLanguage.Code);
        }

        private static string[] Names(string code)
        {
            var all = new List<string> { "Merchant Pixel" };
            void Add(string[] some) { foreach (string name in some) if (Here(name) && !all.Contains(name)) all.Add(name); }
            foreach (string[] some in Order(code)) Add(some);
            return all.ToArray();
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
            mine.fallbackFontAssetTable.RemoveAll(lent.Contains);
            lent.Clear();
            if (code is not ("zh-Hans" or "zh-Hant" or "ja" or "ko")) return;
            int at = 0;
            foreach (string name in Names(code))
            {
                if (name == "Merchant Pixel") continue;
                TMP_FontAsset other = TMP_FontAsset.CreateFontAsset(name, "Regular", 60);
                if (!other) continue;
                other.name = name;
                lent.Add(other);
                mine.fallbackFontAssetTable.Insert(at++, other);
                if (at == 2) return;
            }
        }
    }
}
