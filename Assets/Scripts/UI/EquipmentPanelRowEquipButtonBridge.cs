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

            Button btn = PixelUi.Press(rowRoot.transform, "EquipButton", "Equip", PixelUi.Skin.Green);
            RectTransform rt = (RectTransform)btn.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(112f, 46f);
            rt.anchoredPosition = new Vector2(-10f, 1f);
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
        }
    }
}
