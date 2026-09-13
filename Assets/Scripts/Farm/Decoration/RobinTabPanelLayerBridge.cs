using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelLayerBridge
    {
        public static void ApplyForCurrentContext(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            canvas.sortingOrder = RobinTabPanelLayerRules.ResolveSortingOrder(
                DecorationShopPanelVisibilityRules.IsAnyOpen);
        }
    }
}
