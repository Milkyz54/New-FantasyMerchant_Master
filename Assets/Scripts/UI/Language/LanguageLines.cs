using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Where the lines of Thai, Chinese and Japanese end. Unity ends a line at a blank; where there is none it cuts at whatever letter reaches the edge, in
    /// the middle of a Thai word or right before a full stop. The words come with marks of no width where a line may end (<see cref="LanguageScript.Joint"/>),
    /// and here the last one that still has room is made the end of the line.
    /// </summary>
    internal static class LanguageLines
    {
        private static readonly StringBuilder build = new();

        /// <summary>The words with their lines ended, as many letters as before.</summary>
        public static string Broken(string words, TextGenerationSettings set, float wide, TextGenerator by)
        {
            if (wide < 2f || words.IndexOf(LanguageScript.Joint) < 0) return words;
            set.horizontalOverflow = HorizontalWrapMode.Overflow;
            set.verticalOverflow = VerticalWrapMode.Overflow;
            set.generationExtents = Vector2.zero;
            set.textAnchor = TextAnchor.UpperLeft;
            set.generateOutOfBounds = true;
            set.resizeTextForBestFit = false;
            by.Invalidate();
            if (!by.Populate(words, set)) return words;
            IList<UICharInfo> letters = by.characters;
            if (letters.Count < words.Length) return words;
            wide = wide * set.scaleFactor - .25f;
            build.Clear().Append(words);
            int cut = -1;
            bool fresh = true;
            float start = 0f;
            for (int i = 0; i < words.Length;)
            {
                int tag = LanguageScript.TagEnd(words, i);
                if (tag > i)
                {
                    i = tag;
                    continue;
                }
                char c = words[i];
                if (c == '\n')
                {
                    fresh = true;
                    cut = -1;
                    i++;
                    continue;
                }
                if (fresh) start = letters[i].cursorPos.x;
                fresh = false;
                if (c is LanguageScript.Joint or ' ') cut = i;                                         // a blank may reach over the edge
                else if (cut >= 0 && letters[i].cursorPos.x + letters[i].charWidth - start > wide)
                {
                    build[cut] = '\n';
                    i = cut + 1;                                                                        // the new line is measured from its first letter
                    cut = -1;
                    fresh = true;
                    continue;
                }
                i++;
            }
            return build.ToString();
        }
    }
}
