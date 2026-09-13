using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    public static class UtilityPlacedBuildingPointerRules
    {
        public const float PickRadius = 1.75f;

        public static bool IsCityIndoorActive()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPointerOverGameUI()
        {
            if (MikChangShopPanel.IsShopOpen
                || UtilityServicePanel.IsPanelOpen
                || UtilityInfoPanel.IsPanelOpen
                || FantasyMerchant.City.CommercialPadPlacedBuildingPanel.IsPanelOpen)
            {
                return true;
            }

            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(-1);
        }

        public static bool TryGetMouseWorld(out Vector2 world)
        {
            world = Vector2.zero;
            Camera cam = Camera.main;
            if (cam == null)
            {
                return false;
            }

            Vector3 screen = Input.mousePosition;
            screen.z = Mathf.Abs(cam.transform.position.z);
            Vector3 w = cam.ScreenToWorldPoint(screen);
            world = new Vector2(w.x, w.y);
            return true;
        }

        public static void EnsurePickCollider(BoxCollider2D box)
        {
            if (box == null)
            {
                return;
            }

            // Trigger = player can walk through; click router uses queriesHitTriggers.
            box.isTrigger = true;
            box.size = new Vector2(3f, 3f);
        }
    }
}
