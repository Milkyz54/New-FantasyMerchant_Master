using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Left-click → <see cref="ItemDetailPanel"/> (HS6 inventory UX).</summary>
    public static class ItemDetailPanelClickBindBridge
    {
        public static void BindLeftClick(GameObject target, string itemId, int quantity)
        {
            if (target == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            Image bg = target.GetComponent<Image>();
            if (bg == null)
            {
                bg = target.AddComponent<Image>();
                bg.color = new Color(1f, 1f, 1f, 0.02f);
            }

            bg.raycastTarget = true;

            Button btn = target.GetComponent<Button>();
            if (btn == null)
            {
                btn = target.AddComponent<Button>();
            }

            btn.transition = Selectable.Transition.None;
            string capturedId = itemId.Trim();
            int capturedQty = Mathf.Max(1, quantity);
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => ItemDetailPanelOpenBridge.Show(capturedId, capturedQty));
        }
    }
}
