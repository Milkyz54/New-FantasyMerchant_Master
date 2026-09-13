using System;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Explicit Place button on Tab panel rows (icon/name = detail only).</summary>
    public static class RobinTabPanelRowPlaceButtonBridge
    {
        public const float PlaceColumnWidth = 64f;

        public static Button CreatePlaceButton(Transform rowParent, bool isHouseFurniture, Action onPlace)
        {
            bool canPlaceNow = RobinTabPanelRowPlaceButtonRules.CanPlaceNow(isHouseFurniture);
            string label = RobinTabPanelRowPlaceButtonRules.ResolveButtonLabel(isHouseFurniture, canPlaceNow);

            GameObject btnGo = new GameObject("Place");
            btnGo.transform.SetParent(rowParent, false);
            LayoutElement le = btnGo.AddComponent<LayoutElement>();
            le.preferredWidth = PlaceColumnWidth;
            le.minWidth = PlaceColumnWidth;
            Image bg = btnGo.AddComponent<Image>();
            bg.color = canPlaceNow
                ? new Color(0.22f, 0.42f, 0.62f, 1f)
                : new Color(0.28f, 0.3f, 0.34f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onPlace?.Invoke());

            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(btnGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(2f, 2f);
            textRt.offsetMax = new Vector2(-2f, -2f);
            Text txt = textGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 12);
            txt.fontSize = 12;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = label;
            return btn;
        }
    }
}
