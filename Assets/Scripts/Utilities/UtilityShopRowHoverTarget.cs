using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Utilities
{
    /// <summary>Shop icon/name right-click opens InfoPanel (§U3) — does not block Buy buttons.</summary>
    public sealed class UtilityShopRowHoverTarget : MonoBehaviour, IPointerClickHandler
    {
        private string buildingCode = string.Empty;
        private MikChangShop boundShop;

        public void Configure(string code, MikChangShop shop)
        {
            buildingCode = code?.Trim() ?? string.Empty;
            boundShop = shop;
        }

        public void BindShop(MikChangShop shop)
        {
            boundShop = shop;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null
                || eventData.button != PointerEventData.InputButton.Right
                || !MikChangShopPanel.IsShopOpen
                || boundShop == null
                || string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            UtilityTooltip.EnsureInstance().HideImmediate();
            UtilityInfoPanel.EnsureInstance().Open(buildingCode, boundShop);
        }
    }
}
