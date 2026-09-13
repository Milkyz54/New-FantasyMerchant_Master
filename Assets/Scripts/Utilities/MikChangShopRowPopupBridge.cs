using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Utilities
{
    /// <summary>Attaches §U3 right-click on icon/name only (does not cover Buy buttons).</summary>
    public static class MikChangShopRowPopupBridge
    {
        public static void AttachDetailsTarget(GameObject targetObject, string buildingCode)
        {
            if (targetObject == null || string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            Graphic graphic = targetObject.GetComponent<Graphic>();
            if (graphic != null)
            {
                graphic.raycastTarget = true;
            }

            UtilityShopRowHoverTarget target = targetObject.GetComponent<UtilityShopRowHoverTarget>();
            if (target == null)
            {
                target = targetObject.AddComponent<UtilityShopRowHoverTarget>();
            }

            target.Configure(buildingCode, null);
        }

        public static void BindShopToRows(MikChangShop shop)
        {
            UtilityShopRowHoverTarget[] rows = Object.FindObjectsByType<UtilityShopRowHoverTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < rows.Length; i++)
            {
                UtilityShopRowHoverTarget row = rows[i];
                if (row != null)
                {
                    row.BindShop(shop);
                }
            }
        }
    }
}
