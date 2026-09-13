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
            if (bg == null && target.GetComponent<Graphic>() == null)
            {
                bg = target.AddComponent<Image>();
                if (bg != null)
                {
                    bg.color = new Color(1f, 1f, 1f, 0.02f);
                }
            }

            Graphic graphic = bg != null ? bg : target.GetComponent<Graphic>();
            if (graphic == null)
            {
                return;
            }

            graphic.raycastTarget = true;

            Button btn = target.GetComponent<Button>();
            if (btn == null)
            {
                btn = target.AddComponent<Button>();
            }

            if (btn == null)
            {
                return;
            }

            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = graphic;
            string capturedId = itemId.Trim();
            int capturedQty = Mathf.Max(1, quantity);
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => ItemDetailPanelOpenBridge.Show(capturedId, capturedQty));
        }
    }
}
