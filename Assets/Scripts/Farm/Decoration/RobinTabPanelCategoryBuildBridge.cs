using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelCategoryBuildBridge
    {
        public sealed class CategoryStripHost
        {
            public RectTransform StripRoot;
            public Button FarmButton;
            public Button HouseButton;
            public Image FarmBg;
            public Image HouseBg;
        }

        public static CategoryStripHost EnsureCategoryStrip(Transform panelRoot, Action<RobinTabPanelCategoryRules.Category> onCategorySelected)
        {
            Transform existing = panelRoot.Find("CategoryStrip");
            if (existing != null)
            {
                return RebindExisting(existing, onCategorySelected);
            }

            GameObject stripGo = new GameObject("CategoryStrip");
            stripGo.transform.SetParent(panelRoot, false);
            RectTransform stripRt = stripGo.AddComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0f, 1f);
            stripRt.anchorMax = new Vector2(1f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.anchoredPosition = new Vector2(0f, -36f);
            stripRt.sizeDelta = new Vector2(-16f, 30f);

            HorizontalLayoutGroup h = stripGo.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 6f;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;

            CategoryStripHost host = new CategoryStripHost { StripRoot = stripRt };
            host.FarmButton = CreateCategoryButton(stripGo.transform, "FarmBtn", "Farm (outdoor)", out host.FarmBg);
            host.HouseButton = CreateCategoryButton(stripGo.transform, "HouseBtn", "House (interior)", out host.HouseBg);
            Wire(host, onCategorySelected);
            return host;
        }

        public static void ApplyActiveStyle(CategoryStripHost host, RobinTabPanelCategoryRules.Category active)
        {
            if (host == null)
            {
                return;
            }

            Color activeColor = new Color(0.28f, 0.46f, 0.72f, 1f);
            Color idleColor = new Color(0.16f, 0.19f, 0.26f, 1f);
            if (host.FarmBg != null)
            {
                host.FarmBg.color = active == RobinTabPanelCategoryRules.Category.FarmOutdoor
                    ? activeColor
                    : idleColor;
            }

            if (host.HouseBg != null)
            {
                host.HouseBg.color = active == RobinTabPanelCategoryRules.Category.HouseInterior
                    ? activeColor
                    : idleColor;
            }
        }

        private static CategoryStripHost RebindExisting(Transform existing, Action<RobinTabPanelCategoryRules.Category> onCategorySelected)
        {
            Button farm = existing.Find("FarmBtn")?.GetComponent<Button>();
            Button house = existing.Find("HouseBtn")?.GetComponent<Button>();
            var host = new CategoryStripHost
            {
                StripRoot = existing as RectTransform,
                FarmButton = farm,
                HouseButton = house,
                FarmBg = farm != null ? farm.GetComponent<Image>() : null,
                HouseBg = house != null ? house.GetComponent<Image>() : null
            };
            Wire(host, onCategorySelected);
            return host;
        }

        private static void Wire(CategoryStripHost host, Action<RobinTabPanelCategoryRules.Category> onCategorySelected)
        {
            if (host.FarmButton != null)
            {
                host.FarmButton.onClick.RemoveAllListeners();
                host.FarmButton.onClick.AddListener(() =>
                    onCategorySelected?.Invoke(RobinTabPanelCategoryRules.Category.FarmOutdoor));
            }

            if (host.HouseButton != null)
            {
                host.HouseButton.onClick.RemoveAllListeners();
                host.HouseButton.onClick.AddListener(() =>
                    onCategorySelected?.Invoke(RobinTabPanelCategoryRules.Category.HouseInterior));
            }
        }

        private static Button CreateCategoryButton(Transform parent, string name, string label, out Image bg)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            bg = btnGo.AddComponent<Image>();
            bg.color = new Color(0.16f, 0.19f, 0.26f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = bg;

            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(btnGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(4f, 2f);
            textRt.offsetMax = new Vector2(-4f, -2f);
            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 13f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.text = label;
            return btn;
        }
    }
}
