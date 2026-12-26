using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Tab panel rows — detail click without adding Image onto TMP/duplicate Graphic.</summary>
    public static class RobinTabPanelRowDetailClickBridge
    {
        public static void BindDetailTargets(
            GameObject iconGo,
            GameObject labelGo,
            string entryId,
            int quantity,
            bool isHouseFurniture)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return;
            }

            string capturedId = entryId.Trim();
            int capturedQty = Mathf.Max(1, quantity);
            BindExistingGraphicTarget(iconGo, capturedId, capturedQty, isHouseFurniture);
            BindChildOverlayTarget(labelGo, capturedId, capturedQty, isHouseFurniture);
        }

        private static void BindExistingGraphicTarget(
            GameObject target,
            string entryId,
            int quantity,
            bool isHouseFurniture)
        {
            if (target == null)
            {
                return;
            }

            Graphic graphic = target.GetComponent<Graphic>();
            if (graphic == null)
            {
                BindChildOverlayTarget(target, entryId, quantity, isHouseFurniture);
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
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OpenDetail(entryId, quantity, isHouseFurniture));
        }

        private static void BindChildOverlayTarget(
            GameObject target,
            string entryId,
            int quantity,
            bool isHouseFurniture)
        {
            if (target == null)
            {
                return;
            }

            Transform existing = target.transform.Find("DetailHit");
            GameObject hitGo;
            if (existing != null)
            {
                hitGo = existing.gameObject;
            }
            else
            {
                hitGo = new GameObject("DetailHit");
                hitGo.transform.SetParent(target.transform, false);
                RectTransform rt = hitGo.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                Image img = hitGo.AddComponent<Image>();
                img.color = new Color(1f, 1f, 1f, 0.01f);       // from 0.02 up the window style takes it for a button and paints wood over the name
                img.raycastTarget = true;
            }

            Button btn = hitGo.GetComponent<Button>();
            if (btn == null)
            {
                btn = hitGo.AddComponent<Button>();
            }

            if (btn == null)
            {
                return;
            }

            Graphic hitGraphic = hitGo.GetComponent<Graphic>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = hitGraphic;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OpenDetail(entryId, quantity, isHouseFurniture));
        }

        private static void OpenDetail(string entryId, int quantity, bool isHouseFurniture)
        {
            if (isHouseFurniture)
            {
                FurnitureDetailPanelOpenBridge.Show(entryId, quantity);
            }
            else
            {
                ItemDetailPanelOpenBridge.Show(entryId, quantity);
            }
        }
    }
}
