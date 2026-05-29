using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Adds an explicit Equip button on equipment panel rows (§HS9 Q).</summary>
    public static class EquipmentPanelRowEquipButtonBridge
    {
        public static void Attach(
            GameObject rowRoot,
            string itemId,
            int upgradeTier,
            Font font,
            System.Action refreshPanel,
            System.Action<string> setStatus)
        {
            if (rowRoot == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            GameObject btnGo = new GameObject("EquipButton");
            btnGo.transform.SetParent(rowRoot.transform, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0.5f);
            rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(72f, 28f);
            rt.anchoredPosition = new Vector2(-6f, 0f);

            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.15f, 0.55f, 0.28f, 1f);
            img.raycastTarget = true;

            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            string capturedId = itemId.Trim();
            int capturedTier = upgradeTier;
            btn.onClick.AddListener(() =>
            {
                if (HeroFiveSlotEquipBridge.TryEquipFromHeroBag(capturedId, capturedTier, out string message))
                {
                    setStatus?.Invoke(message);
                }
                else if (!string.IsNullOrWhiteSpace(message))
                {
                    setStatus?.Invoke(message);
                }

                refreshPanel?.Invoke();
                EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            });

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lblGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text lbl = lblGo.AddComponent<Text>();
            lbl.font = font;
            lbl.fontSize = 14;
            lbl.fontStyle = FontStyle.Bold;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = "Equip";
            lbl.raycastTarget = false;
        }
    }
}
