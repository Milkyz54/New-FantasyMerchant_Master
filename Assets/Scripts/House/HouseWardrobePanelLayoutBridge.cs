using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.House
{
    /// <summary>Forces wardrobe panel list layout to refresh after dynamic rows.</summary>
    public static class HouseWardrobePanelLayoutBridge
    {
        public static void ForceRebuild(RectTransform heroContent, RectTransform wardrobeContent)
        {
            if (heroContent != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(heroContent);
            }

            if (wardrobeContent != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(wardrobeContent);
            }
        }
    }
}
