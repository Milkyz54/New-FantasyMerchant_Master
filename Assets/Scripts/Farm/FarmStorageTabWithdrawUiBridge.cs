using System;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Warehouse Storage tab — row with Take button per stack.</summary>
    public static class FarmStorageTabWithdrawUiBridge
    {
        public static void AddWithdrawRow(Transform parent, Font font, string itemId, int quantity, Action refresh)
        {
            if (parent == null || string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            string id = itemId.Trim();
            string label = ItemDatabase.GetItemDisplayName(id);

            GameObject row = new GameObject("StorageRow_" + id);
            row.transform.SetParent(parent, false);
            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleLeft;
            h.spacing = 8f;
            h.childControlHeight = true;
            h.childControlWidth = true;
            h.childForceExpandHeight = false;
            h.childForceExpandWidth = false;
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 30f;
            rowLe.flexibleWidth = 1f;

            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(row.transform, false);
            Text t = textGo.AddComponent<Text>();
            t.font = font;
            t.fontSize = 14;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleLeft;
            t.text = $"{label} x{quantity}";
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            LayoutElement textLe = textGo.AddComponent<LayoutElement>();
            textLe.flexibleWidth = 1f;
            textLe.minHeight = 24f;

            GameObject btnGo = new GameObject("TakeBtn");
            btnGo.transform.SetParent(row.transform, false);
            LayoutElement btnLe = btnGo.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 72f;
            btnLe.minHeight = 26f;
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.35f, 0.55f, 0.38f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            GameObject btnLabel = new GameObject("Label");
            btnLabel.transform.SetParent(btnGo.transform, false);
            Text bt = btnLabel.AddComponent<Text>();
            bt.font = font;
            bt.fontSize = 13;
            bt.alignment = TextAnchor.MiddleCenter;
            bt.color = Color.white;
            bt.text = "Take";
            RectTransform blrt = btnLabel.GetComponent<RectTransform>();
            blrt.anchorMin = Vector2.zero;
            blrt.anchorMax = Vector2.one;
            blrt.offsetMin = Vector2.zero;
            blrt.offsetMax = Vector2.zero;

            string capturedId = id;
            btn.onClick.AddListener(() =>
            {
                if (WarehouseStorageTransferBridge.TryWithdrawOneToHeroBag(capturedId, out string msg))
                {
                    UIManager.Instance?.ShowPrompt(msg);
                    refresh?.Invoke();
                }
                else
                {
                    UIManager.Instance?.ShowPrompt(msg);
                }
            });
        }
    }
}
