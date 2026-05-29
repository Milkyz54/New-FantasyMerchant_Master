using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>While inside the Ape loan interior, other CityIndoor shop doors cannot steal E.</summary>
    public static class LoanSharkShopInteriorDoorSuppressBridge
    {
        private static int s_suppressDepth;

        public static bool AreCityDoorsSuppressed => s_suppressDepth > 0;

        public static void EnterApeShopScope()
        {
            s_suppressDepth++;
            if (s_suppressDepth != 1)
            {
                return;
            }

            ApplySuppression(true);
        }

        public static void ExitApeShopScope()
        {
            if (s_suppressDepth <= 0)
            {
                return;
            }

            s_suppressDepth--;
            if (s_suppressDepth == 0)
            {
                ApplySuppression(false);
            }
        }

        public static void ForceClear()
        {
            s_suppressDepth = 0;
            ApplySuppression(false);
        }

        private static void ApplySuppression(bool suppress)
        {
            Scene scene = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                ShopInteriorDoor[] doors = roots[r].GetComponentsInChildren<ShopInteriorDoor>(true);
                for (int i = 0; i < doors.Length; i++)
                {
                    ShopInteriorDoor door = doors[i];
                    if (door == null)
                    {
                        continue;
                    }

                    Collider2D col = door.GetComponent<Collider2D>();
                    if (col != null)
                    {
                        col.enabled = !suppress;
                    }
                }
            }
        }
    }
}
