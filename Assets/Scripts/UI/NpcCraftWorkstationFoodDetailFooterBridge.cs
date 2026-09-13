using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Food craft hint + craft button — fixed above Close on panel root (§FC).</summary>
    public static class NpcCraftWorkstationFoodDetailFooterBridge
    {
        private const string HostName = "FoodCraftDetailFooterHost";

        public static void Hide(RectTransform panelRoot)
        {
            if (panelRoot == null)
            {
                return;
            }

            Transform host = panelRoot.Find(HostName);
            if (host != null)
            {
                host.gameObject.SetActive(false);
            }
        }

        public static void Show(
            RectTransform panelRoot,
            Font font,
            string hint,
            string actionLabel,
            bool canCraft,
            System.Action onCraft)
        {
            if (panelRoot == null)
            {
                return;
            }

            RectTransform host = EnsureHost(panelRoot);
            host.gameObject.SetActive(true);
            ClearChildren(host);

            float halfH = panelRoot.sizeDelta.y * 0.5f;
            float posX = NpcCraftWorkstationFoodTabLayoutRules.DetailOffsetX;
            float contentW = NpcCraftWorkstationFoodTabLayoutRules.DetailWidth - 20f;

            BuildHint(host, font, hint, posX, NpcCraftWorkstationFoodDetailFooterLayoutRules.GetHintCenterY(halfH), contentW);
            BuildAction(host, font, actionLabel, canCraft, posX,
                NpcCraftWorkstationFoodDetailFooterLayoutRules.GetActionCenterY(halfH), onCraft);
        }

        private static RectTransform EnsureHost(RectTransform panelRoot)
        {
            Transform existing = panelRoot.Find(HostName);
            if (existing != null)
            {
                return existing as RectTransform;
            }

            GameObject go = new GameObject(HostName, typeof(RectTransform));
            go.transform.SetParent(panelRoot, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        private static void ClearChildren(RectTransform host)
        {
            for (int i = host.childCount - 1; i >= 0; i--)
            {
                Transform ch = host.GetChild(i);
                if (ch != null)
                {
                    Object.Destroy(ch.gameObject);
                }
            }
        }

        private static void BuildHint(RectTransform host, Font font, string text, float posX, float posY, float width)
        {
            GameObject go = new GameObject("Hint", typeof(RectTransform));
            go.transform.SetParent(host, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(width, NpcCraftWorkstationFoodDetailFooterLayoutRules.HintHeight);
            rt.anchoredPosition = new Vector2(posX, posY);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = 12;
            t.color = new Color(0.3f, 0.45f, 0.6f, 1f);
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.text = text ?? string.Empty;
            t.raycastTarget = false;
        }

        private static void BuildAction(
            RectTransform host,
            Font font,
            string label,
            bool enabled,
            float posX,
            float posY,
            System.Action onClick)
        {
            GameObject go = new GameObject("Action", typeof(RectTransform));
            go.transform.SetParent(host, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(220f, NpcCraftWorkstationFoodDetailFooterLayoutRules.ActionHeight);
            rt.anchoredPosition = new Vector2(posX, posY);
            Image img = go.AddComponent<Image>();
            img.color = enabled
                ? NpcCraftWorkstationLayoutRules.ActionButton
                : NpcCraftWorkstationLayoutRules.ActionDisabled;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            CraftStationCraftButtonInteractRules.Apply(btn, enabled);
            btn.onClick.AddListener(() => onClick?.Invoke());
            GameObject lbl = new GameObject("Label", typeof(RectTransform));
            lbl.transform.SetParent(go.transform, false);
            RectTransform lrt = lbl.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text t = lbl.AddComponent<Text>();
            t.font = font;
            t.fontSize = 16;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = label;
            t.raycastTarget = false;
        }
    }
}
