using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Appends Zincrae card to the R-key relationship panel (§HS10).</summary>
    public static class RelationshipPanelZincraeCardBridge
    {
        public static bool TryAppend(RectTransform listContentRt, List<GameObject> cards, Font uiFont)
        {
            if (listContentRt == null || cards == null || uiFont == null)
            {
                return false;
            }

            if (!RelationshipPanelZincraeBridge.TryGetCardSnapshot(
                    out int hearts,
                    out int maxHearts,
                    out string tierLabel,
                    out string stageTag))
            {
                return false;
            }

            const float cardHeight = 76f;
            GameObject cardGo = new GameObject("Card_zincrae");
            cardGo.transform.SetParent(listContentRt, false);
            LayoutElement le = cardGo.AddComponent<LayoutElement>();
            le.minHeight = cardHeight;
            le.preferredHeight = cardHeight;

            Image cardBg = cardGo.AddComponent<Image>();
            cardBg.color = new Color(0.55f, 0.35f, 0.85f, 0.14f);

            Text nameTxt = CreateChildText(
                cardGo.transform,
                RelationshipPanelZincraeBridge.DisplayName,
                uiFont,
                18,
                FontStyle.Bold,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(12f, -30f),
                new Vector2(-150f, -4f),
                TextAnchor.MiddleLeft);
            nameTxt.color = new Color(0.92f, 0.82f, 1f, 1f);

            Text stageTxt = CreateChildText(
                cardGo.transform,
                stageTag,
                uiFont,
                13,
                FontStyle.Italic,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-150f, -30f),
                new Vector2(-12f, -4f),
                TextAnchor.MiddleRight);
            stageTxt.color = new Color(0.75f, 0.55f, 0.95f, 1f);

            BuildHeartRow(
                cardGo.transform,
                uiFont,
                hearts,
                maxHearts,
                tierLabel,
                new Color(0.90f, 0.20f, 0.25f, 1f),
                new Color(0.25f, 0.25f, 0.28f, 1f),
                new Vector2(12f, -56f),
                new Vector2(-12f, -34f));

            cards.Add(cardGo);
            return true;
        }

        private static void BuildHeartRow(
            Transform parent,
            Font uiFont,
            int filled,
            int max,
            string tierLabel,
            Color filledColor,
            Color emptyColor,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            GameObject rowGo = new GameObject("HeartRow_Zincrae");
            rowGo.transform.SetParent(parent, false);
            RectTransform rowRt = rowGo.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 1f);
            rowRt.anchorMax = new Vector2(1f, 1f);
            rowRt.offsetMin = offsetMin;
            rowRt.offsetMax = offsetMax;

            HorizontalLayoutGroup hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(rowGo.transform, false);
            LayoutElement lblLe = lblGo.AddComponent<LayoutElement>();
            lblLe.preferredWidth = 48f;
            lblLe.minHeight = 18f;
            Text lblTxt = lblGo.AddComponent<Text>();
            lblTxt.font = uiFont;
            lblTxt.fontSize = 12;
            lblTxt.color = filledColor;
            lblTxt.alignment = TextAnchor.MiddleLeft;
            lblTxt.text = "Red";

            int clampedFilled = Mathf.Clamp(filled, 0, max);
            for (int i = 0; i < max; i++)
            {
                GameObject heartGo = new GameObject("Heart_" + i);
                heartGo.transform.SetParent(rowGo.transform, false);
                LayoutElement heartLe = heartGo.AddComponent<LayoutElement>();
                heartLe.preferredWidth = 18f;
                heartLe.preferredHeight = 18f;
                heartLe.minWidth = 18f;
                heartLe.minHeight = 18f;
                Image img = heartGo.AddComponent<Image>();
                img.color = i < clampedFilled ? filledColor : emptyColor;
            }

            GameObject countGo = new GameObject("Count");
            countGo.transform.SetParent(rowGo.transform, false);
            LayoutElement countLe = countGo.AddComponent<LayoutElement>();
            countLe.preferredWidth = 200f;
            countLe.minHeight = 18f;
            Text countTxt = countGo.AddComponent<Text>();
            countTxt.font = uiFont;
            countTxt.fontSize = 12;
            countTxt.color = Color.white;
            countTxt.alignment = TextAnchor.MiddleLeft;
            countTxt.text = clampedFilled + "/" + max + " · " + (tierLabel ?? string.Empty);
        }

        private static Text CreateChildText(
            Transform parent,
            string text,
            Font uiFont,
            int size,
            FontStyle style,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            TextAnchor anchor)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
            t.text = text ?? string.Empty;
            return t;
        }
    }
}
