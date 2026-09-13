using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Robin shop rows — horizontal layout so price/Buy do not overlap.</summary>
    public static class DecorationShopItemRowLayoutBridge
    {
        public const float RowHeight = 84f;
        public const float IconSize = 72f;
        public const float BuyColumnWidth = 100f;
        public const float PriceColumnWidth = 80f;
        public const float OwnedColumnWidth = 88f;

        public sealed class RowHost
        {
            public GameObject Row;
            public GameObject IconGo;
            public GameObject NameGo;
            public Text NameText;
            public Text OwnedText;
            public Text PriceText;
            public Button BuyButton;
        }

        public static RowHost BuildRow(Transform parent, Font font, string rowName)
        {
            GameObject row = new GameObject(rowName);
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.preferredHeight = RowHeight;
            rowLe.minHeight = RowHeight;
            rowLe.flexibleWidth = 1f;
            Image rowBg = row.AddComponent<Image>();
            rowBg.color = new Color(1f, 1f, 1f, 0.06f);

            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 14, 8, 8);
            h.spacing = 12f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(row.transform, false);
            LayoutElement iconLe = iconGo.AddComponent<LayoutElement>();
            iconLe.preferredWidth = IconSize;
            iconLe.preferredHeight = IconSize;
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;

            GameObject nameGo = new GameObject("Name");
            nameGo.transform.SetParent(row.transform, false);
            LayoutElement nameLe = nameGo.AddComponent<LayoutElement>();
            nameLe.flexibleWidth = 1f;
            nameLe.minWidth = 180f;
            Text nameText = CreateText(nameGo.transform, font, string.Empty, 15, TextAnchor.MiddleLeft);

            GameObject ownedGo = new GameObject("Owned");
            ownedGo.transform.SetParent(row.transform, false);
            LayoutElement ownedLe = ownedGo.AddComponent<LayoutElement>();
            ownedLe.preferredWidth = OwnedColumnWidth;
            Text ownedText = CreateText(ownedGo.transform, font, string.Empty, 12, TextAnchor.MiddleCenter);

            GameObject priceGo = new GameObject("Price");
            priceGo.transform.SetParent(row.transform, false);
            LayoutElement priceLe = priceGo.AddComponent<LayoutElement>();
            priceLe.preferredWidth = PriceColumnWidth;
            Text priceText = CreateText(priceGo.transform, font, string.Empty, 14, TextAnchor.MiddleRight);
            priceText.color = new Color(1f, 0.9f, 0.5f, 1f);

            GameObject buyGo = new GameObject("Buy");
            buyGo.transform.SetParent(row.transform, false);
            LayoutElement buyLe = buyGo.AddComponent<LayoutElement>();
            buyLe.preferredWidth = BuyColumnWidth;
            Image buyBg = buyGo.AddComponent<Image>();
            buyBg.color = new Color(0.2f, 0.45f, 0.28f, 1f);
            Button buyBtn = buyGo.AddComponent<Button>();
            buyBtn.targetGraphic = buyBg;
            Text buyLabel = CreateText(buyGo.transform, font, "Buy", 13, TextAnchor.MiddleCenter);
            buyLabel.color = Color.white;

            return new RowHost
            {
                Row = row,
                IconGo = iconGo,
                NameGo = nameGo,
                NameText = nameText,
                OwnedText = ownedText,
                PriceText = priceText,
                BuyButton = buyBtn
            };
        }

        public static void BindHouseFurnitureDetailTargets(GameObject iconGo, GameObject nameGo, string furnitureId)
        {
            if (string.IsNullOrWhiteSpace(furnitureId))
            {
                return;
            }

            FurnitureDetailPanelClickBindBridge.BindLeftClick(iconGo, furnitureId, 1);
            FurnitureDetailPanelClickBindBridge.BindLeftClick(nameGo, furnitureId, 1);
        }

        public static void BindFarmDecorationDetailTargets(GameObject iconGo, GameObject nameGo, string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            ItemDetailPanelClickBindBridge.BindLeftClick(iconGo, itemId, 1);
            ItemDetailPanelClickBindBridge.BindLeftClick(nameGo, itemId, 1);
        }

        public static void SetIconSprite(Image iconImg, string spriteKey)
        {
            if (iconImg == null)
            {
                return;
            }

            iconImg.sprite = ShopPlaceholderSprites.GetOrCreate(spriteKey, (int)IconSize);
        }

        private static Text CreateText(Transform parent, Font font, string text, int size, TextAnchor align)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.text = text ?? string.Empty;
            return t;
        }
    }
}
