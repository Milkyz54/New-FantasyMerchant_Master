using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Moves ShopInterior doors onto the left shop lane after bootstrap.</summary>
    public static class CityIndoorShopDoorLayoutBridge
    {
        public static void ApplyLayout(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            System.Collections.Generic.IReadOnlyList<ShopInteriorDef> interiors = ShopInteriorRegistry.Interiors;
            for (int i = 0; i < interiors.Count; i++)
            {
                ShopInteriorDef def = interiors[i];
                if (!CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition(def.DoorName, out Vector3 pos))
                {
                    continue;
                }

                GameObject door = FindDoorInScene(scene, def.DoorName);
                if (door == null)
                {
                    continue;
                }

                pos.z = 0f;
                door.transform.position = pos;
                if (Application.isPlaying)
                    CoastMarketArt.Cover(door.transform, CoastMarketArt.Cut(680 + i % 5 * 62,220 + i / 5 * 42,60,40), 2.58f,1.72f,5);
            }
        }

        private static GameObject FindDoorInScene(Scene scene, string doorName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, doorName, System.StringComparison.Ordinal))
                    {
                        return all[i].gameObject;
                    }
                }
            }

            return null;
        }
    }
}
