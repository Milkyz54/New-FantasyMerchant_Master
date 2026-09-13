using UnityEngine;

namespace FantasyMerchant.UI
{
    public static class FurnitureDetailPanelOpenBridge
    {
        public static void Show(string furnitureId, int quantity = 1)
        {
            if (FurnitureDetailPanel.Instance == null && Application.isPlaying)
            {
                new GameObject("__FurnitureDetailPanelHost").AddComponent<FurnitureDetailPanel>();
            }

            FurnitureDetailPanel.Instance?.ShowFurniture(furnitureId, quantity);
        }

        public static void Close()
        {
            FurnitureDetailPanel.Instance?.Close();
        }
    }
}
