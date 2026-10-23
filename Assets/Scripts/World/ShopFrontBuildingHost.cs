using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Builds one solid shop front behind every commerce-lane door so shops read as buildings the hero
    /// bumps into instead of dots they walk over. Deliberately a separate object rather than a child of
    /// the door: the warp rules treat the whole door hierarchy as walkable and delete any
    /// MovementBlockCollider they find on it, so a solid parented there would be removed every tag pass.
    /// Doors are created a few frames into the scene by <c>CityIndoorShopDoorBootstrap</c> and moved again
    /// by the layout bridge, hence the rescan.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class ShopFrontBuildingHost : MonoBehaviour
    {
        private const float RescanInterval = 1f;

        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<ShopFrontBuildingHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(ShopFrontBuildingHost));
            DontDestroyOnLoad(go);
            go.AddComponent<ShopFrontBuildingHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;

            if (!IsCommerceScene())
            {
                return;
            }

            ShopInteriorDoor[] doors = FindObjectsByType<ShopInteriorDoor>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < doors.Length; i++)
            {
                EnsureShopFront(doors[i]);
            }
        }

        private static bool IsCommerceScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(
                    scene.name,
                    CityNavContext.CityIndoorSceneName,
                    System.StringComparison.OrdinalIgnoreCase);
        }

        private static void EnsureShopFront(ShopInteriorDoor door)
        {
            if (door == null)
            {
                return;
            }

            string frontName = ShopFrontBuildingRules.ResolveShopFrontName(door.gameObject.name);
            if (string.IsNullOrEmpty(frontName))
            {
                return;
            }

            if (!TryResolveDoorVisibleSize(door, out Vector2 doorVisibleWorldSize))
            {
                return;
            }

            Vector3 position = ShopFrontBuildingRules.ResolveShopFrontPosition(door.transform.position);
            Vector2 solidWorldSize = ShopFrontBuildingRules.ResolveSolidWorldSize(doorVisibleWorldSize);

            GameObject front = GameObject.Find(frontName);
            if (front != null)
            {
                front.transform.position = position;
                front.transform.localScale = new Vector3(solidWorldSize.x, solidWorldSize.y, 1f);

                // An earlier build drew this body as a separate brown block behind the door; the door art
                // is the shop now, so drop a renderer left over from that shape.
                SpriteRenderer stale = front.GetComponent<SpriteRenderer>();
                if (stale != null)
                {
                    Destroy(stale);
                }

                return;
            }

            front = new GameObject(frontName);
            SceneManager.MoveGameObjectToScene(front, SceneManager.GetActiveScene());
            front.transform.position = position;

            // No renderer of its own: the door sprite is the shop the player sees, and this collision body
            // is sized to match it, so it can never read as an invisible wall.
            front.transform.localScale = new Vector3(solidWorldSize.x, solidWorldSize.y, 1f);

            BoxCollider2D box = front.AddComponent<BoxCollider2D>();
            box.isTrigger = false;

            // localScale carries the footprint, so the collider stays one unit in its own space —
            // setting the world size here as well would square it.
            box.size = Vector2.one;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(front);
            front.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(front, WorldMovementTagDefinitions.Solid);
        }

        /// <summary>The door's own rendered size is what the collision must match.</summary>
        private static bool TryResolveDoorVisibleSize(ShopInteriorDoor door, out Vector2 visibleWorldSize)
        {
            visibleWorldSize = Vector2.zero;
            SpriteRenderer sr = door.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
            {
                return false;
            }

            visibleWorldSize = sr.bounds.size;
            return visibleWorldSize.x > 0.0001f && visibleWorldSize.y > 0.0001f;
        }
    }
}
