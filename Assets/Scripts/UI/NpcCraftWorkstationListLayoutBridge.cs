using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>List column layout helpers for <see cref="NpcCraftWorkstationPanel"/> (§HS9b).</summary>
    public static class NpcCraftWorkstationListLayoutBridge
    {
        public static void ApplyRowLabel(GameObject rowGo, string label, Font font)
        {
            if (rowGo == null)
            {
                return;
            }

            Font useFont = font;
            if (useFont == null)
            {
                useFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            GameObject lblGo = new GameObject("Label", typeof(RectTransform));
            lblGo.transform.SetParent(rowGo.transform, false);
            RectTransform lrt = lblGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(8f, 2f);
            lrt.offsetMax = new Vector2(-6f, -2f);
            Text t = lblGo.AddComponent<Text>();
            t.font = useFont;
            t.fontSize = NpcCraftWorkstationFoodTabLayoutRules.ListRowFontSize;
            t.fontStyle = FontStyle.Bold;
            t.color = new Color(0.1f, 0.14f, 0.22f, 1f);
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.text = label ?? string.Empty;
            t.raycastTarget = false;
        }

        public static void FinishListRebuild(RectTransform listContent)
        {
            if (listContent == null)
            {
                return;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(listContent);
            listContent.anchoredPosition = Vector2.zero;
            ScrollRect scroll = listContent.GetComponentInParent<ScrollRect>();
            if (scroll != null)
            {
                NpcCraftWorkstationListScrollBridge.Configure(scroll);
                scroll.verticalNormalizedPosition = 1f;
            }
        }

        public static void BringListAboveDetail(RectTransform listScrollRoot, RectTransform detailRoot)
        {
            if (listScrollRoot != null && detailRoot != null)
            {
                listScrollRoot.SetSiblingIndex(detailRoot.GetSiblingIndex() + 1);
            }
        }
    }
}
