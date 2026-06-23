using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Left nav buttons must render above the full-panel item scroll hit area.</summary>
    public static class DecorationShopPanelLeftNavLayerBridge
    {
        private static readonly string[] NavigationChildNames =
        {
            "OwnedFurniture",
            "DecorateHouse",
            "CloseButton"
        };

        public static void BringNavigationAboveScroll(Transform panelRoot)
        {
            if (panelRoot == null)
            {
                return;
            }

            for (int i = 0; i < NavigationChildNames.Length; i++)
            {
                Transform nav = panelRoot.Find(NavigationChildNames[i]);
                if (nav != null)
                {
                    nav.SetAsLastSibling();
                }
            }
        }
    }
}
