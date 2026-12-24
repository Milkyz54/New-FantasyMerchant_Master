using FantasyMerchant.World;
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
                    RaiseShop(door);
            }
        }

        /// <summary>Puts the whole building, sign included, behind its door and makes the walls solid.</summary>
        private static void RaiseShop(GameObject door)
        {
            WorldArtSkin shop = WorldArt.Stand(door, "shop_" + door.name.Substring("Door_".Length));
            if (shop != null)
            {
                // Shops differ in width: a barn or a store is wider than a bakery.
                float width = shop.Picture.sprite.bounds.size.x - Eaves;
                WorldArt.Block(shop.gameObject, new Vector2(width, WallDepth), new Vector2(0f, Doorstep + WallDepth * .5f));
            }

            // E works from a step away, not only with the nose against the door.
            if (door.TryGetComponent(out BoxCollider2D use) && use.isTrigger)
                use.size = new Vector2(use.size.x, Mathf.Max(use.size.y, UseDepth / door.transform.lossyScale.y));
        }

        private const float WallDepth = 3.2f;

        // How deep the ground is on which the door can be used, to both sides of it.
        private const float UseDepth = 4.4f;

        // How far roof and ground shadow reach past the walls, both sides together.
        private const float Eaves = .5f;

        // The walls start behind the step, so the hero can stand on it and touch the door.
        private const float Doorstep = .4f;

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
