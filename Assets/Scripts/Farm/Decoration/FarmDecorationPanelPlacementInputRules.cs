using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationPanelPlacementInputRules
    {
        public static bool TryResolveMouseWorldPosition(Camera camera, out Vector2 worldPosition)
        {
            worldPosition = Vector2.zero;
            if (camera == null)
            {
                return false;
            }

            Vector3 screen = Input.mousePosition;
            screen.z = 0f - camera.transform.position.z;
            Vector3 world = camera.ScreenToWorldPoint(screen);
            worldPosition = new Vector2(world.x, world.y);
            return true;
        }

        public static bool ShouldHandlePlacementClick(bool panelOpen, bool hasPendingItem, int mouseButton) =>
            hasPendingItem && mouseButton == 0;
    }
}
