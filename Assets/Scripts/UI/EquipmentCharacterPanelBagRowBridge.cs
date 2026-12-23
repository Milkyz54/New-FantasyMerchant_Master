using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Hero-bag equip rows for <see cref="EquipmentCharacterPanel"/> (icon + details + Equip).</summary>
    public static class EquipmentCharacterPanelBagRowBridge
    {
        public const float RowPreferredHeight = 66f;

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

            Image card = PixelUi.Frame(parent, "InventoryRow_" + itemId.Trim(), PixelUi.Skin.Card);
            GameObject rowGo = card.gameObject;
            LayoutElement layout = rowGo.AddComponent<LayoutElement>();
            layout.preferredHeight = RowPreferredHeight;
            layout.minHeight = RowPreferredHeight;

            Image slot = PixelUi.Frame(rowGo.transform, "Slot", PixelUi.Skin.Slot);
            slot.raycastTarget = false;
            PixelUi.At(slot, 8f, 6f, 52f, 52f);
            PixelUi.Stretch(PixelUi.Icon(slot.transform, "Icon", ShopPlaceholderSprites.GetOrCreate(itemId.Trim(), 32)).rectTransform, 8f, 8f, 8f, 8f);

            Text label = PixelUi.Label(rowGo.transform, "Label", detailText, PixelUi.BodyText, PixelUi.Ink);
            PixelUi.Stretch(label.rectTransform, 72f, 4f, 132f, 6f);

            EquipmentPanelRowInteractBridge.BindRow(rowGo, itemId, quantity, upgradeTier, refreshPanel, setStatus);
            EquipmentPanelRowEquipButtonBridge.Attach(rowGo, itemId, upgradeTier, font, refreshPanel, setStatus);
            return rowGo;
        }
    }
}
