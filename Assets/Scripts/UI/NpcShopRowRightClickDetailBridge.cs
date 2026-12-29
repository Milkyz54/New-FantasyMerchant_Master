using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>NPC shop row icon/name — right-click opens <see cref="ItemDetailPanel"/> (§HS12 UX).</summary>
    public static class NpcShopRowRightClickDetailBridge
    {
        public static void AttachDetailTargets(GameObject iconGo, GameObject textColumnGo, string detailId)
        {
            if (string.IsNullOrWhiteSpace(detailId))
            {
                return;
            }

            string id = detailId.Trim();
            AttachTarget(iconGo, id);
            AttachTarget(textColumnGo, id);
        }

        private static void AttachTarget(GameObject go, string itemId)
        {
            if (go == null)
            {
                return;
            }

            Graphic graphic = go.GetComponent<Graphic>();
            if (graphic != null)
            {
                graphic.raycastTarget = true;
            }

            NpcShopRowDetailClickTarget target = go.GetComponent<NpcShopRowDetailClickTarget>();
            if (target == null)
            {
                target = go.AddComponent<NpcShopRowDetailClickTarget>();
            }

            target.Configure(itemId);
        }
    }

    /// <summary>Right-click handler on shop icon/name — does not cover Buy/Sell buttons.</summary>
    public sealed class NpcShopRowDetailClickTarget : MonoBehaviour, IPointerClickHandler
    {
        private string detailId = string.Empty;

        public void Configure(string id)
        {
            detailId = id?.Trim() ?? string.Empty;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null || eventData.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(detailId))
            {
                return;
            }

            // What Noland builds is furniture: it has a card of its own.
            if (House.HouseDecorationSystem.Instance && House.HouseDecorationSystem.Instance.TryGetDefinition(detailId, out _)) FurnitureDetailPanelOpenBridge.Show(detailId);
            else ItemDetailPanelOpenBridge.Show(detailId, 1, 0);
        }
    }
}
