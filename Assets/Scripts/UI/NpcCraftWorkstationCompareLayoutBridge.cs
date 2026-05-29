using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Compare-column height + stat box layout for <see cref="NpcCraftWorkstationDetailBridge"/> (§HS9b).</summary>
    public static class NpcCraftWorkstationCompareLayoutBridge
    {
        public const float StatBoxTitleHeight = 20f;
        public const float StatBoxLineHeight = 15f;
        public const float StatBoxMinBodyHeight = 48f;

        public static float ComputeBlockHeight(string leftBody, string rightBody)
        {
            int lines = Mathf.Max(CountLines(leftBody), CountLines(rightBody));
            float bodyHeight = Mathf.Max(StatBoxMinBodyHeight, lines * StatBoxLineHeight + 8f);
            return StatBoxTitleHeight + bodyHeight + 8f;
        }

        public static void ApplyTitleRect(RectTransform rt)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, StatBoxTitleHeight);
            rt.anchoredPosition = Vector2.zero;
        }

        public static void ApplyBodyRect(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(6f, 6f);
            rt.offsetMax = new Vector2(-6f, -(StatBoxTitleHeight + 4f));
        }

        private static int CountLines(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 1;
            }

            int lines = 1;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\n')
                {
                    lines++;
                }
            }

            return lines;
        }
    }
}
