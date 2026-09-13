using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Hero-bag equip rows for <see cref="EquipmentCharacterPanel"/> (icon + details + Equip).</summary>
    public static class EquipmentCharacterPanelBagRowBridge
    {
        public const float RowPreferredHeight = 42f;

        public static GameObject Build(
            RectTransform parent,
            Font font,
            string itemId,
            int quantity,
            int upgradeTier,
            string detailText,
            System.Action refreshPanel,
            System.Action<string> setStatus)
        {
            if (parent == null || string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            GameObject rowGo = new GameObject("InventoryRow_" + itemId.Trim());
            rowGo.transform.SetParent(parent, false);
            RectTransform rt = rowGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, RowPreferredHeight);

            LayoutElement layout = rowGo.AddComponent<LayoutElement>();
            layout.preferredHeight = RowPreferredHeight;
            layout.minHeight = RowPreferredHeight;

            Image rowBg = rowGo.AddComponent<Image>();
            rowBg.color = new Color(0.15f, 0.15f, 0.2f, 0.92f);

            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(rowGo.transform, false);
            RectTransform iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.sizeDelta = new Vector2(32f, 32f);
            iconRt.anchoredPosition = new Vector2(8f, 0f);
            Image icon = iconGo.AddComponent<Image>();
            icon.sprite = ShopPlaceholderSprites.GetOrCreate(itemId.Trim(), 32);
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(rowGo.transform, false);
            RectTransform lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(46f, 4f);
            lrt.offsetMax = new Vector2(-84f, -4f);
            Text label = labelGo.AddComponent<Text>();
            label.font = font;
            label.fontSize = 14;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            label.text = detailText;
            label.raycastTarget = false;

            EquipmentPanelRowInteractBridge.BindRow(rowGo, itemId, quantity, upgradeTier, refreshPanel, setStatus);
            EquipmentPanelRowEquipButtonBridge.Attach(rowGo, itemId, upgradeTier, font, refreshPanel, setStatus);
            return rowGo;
        }
    }
}
