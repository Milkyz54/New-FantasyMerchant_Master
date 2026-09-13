using TMPro;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelHintBuildBridge
    {
        private const string HintObjectName = "PlacementHint";

        public static void EnsureAndUpdateHint(Transform panelRoot, RobinTabPanelCategoryRules.Category category)
        {
            if (panelRoot == null)
            {
                return;
            }

            Transform hintTf = panelRoot.Find(HintObjectName);
            TextMeshProUGUI hint;
            if (hintTf == null)
            {
                GameObject hintGo = new GameObject(HintObjectName);
                hintGo.transform.SetParent(panelRoot, false);
                RectTransform hintRt = hintGo.AddComponent<RectTransform>();
                hintRt.anchorMin = new Vector2(0f, 0f);
                hintRt.anchorMax = new Vector2(1f, 0f);
                hintRt.pivot = new Vector2(0.5f, 0f);
                hintRt.sizeDelta = new Vector2(-12f, 52f);
                hintRt.anchoredPosition = new Vector2(0f, 6f);
                hint = hintGo.AddComponent<TextMeshProUGUI>();
                hint.fontSize = 11f;
                hint.alignment = TextAlignmentOptions.Center;
                hint.enableWordWrapping = true;
                hint.color = new Color(0.82f, 0.86f, 0.92f, 1f);
            }
            else
            {
                hint = hintTf.GetComponent<TextMeshProUGUI>();
            }

            if (hint != null)
            {
                hint.text = ResolveHintText(category);
            }
        }

        private static string ResolveHintText(RobinTabPanelCategoryRules.Category category)
        {
            if (category == RobinTabPanelCategoryRules.Category.HouseInterior)
            {
                return FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior()
                    ? "Place → Q/R rotate · LMB place · LMB piece = pick up to Tab"
                    : "Place (in house) · icon/name = detail · Tab toggles panel";
            }

            return "Place -> RMB rotate · green ghost · LMB place · icon/name = detail";
        }
    }
}
