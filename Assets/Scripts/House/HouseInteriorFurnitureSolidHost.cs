using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// §NC — gives house interior furniture a solid, so the player stops at the bed, the wardrobe and
    /// placed decorations instead of walking through them, while their [E] triggers keep working.
    ///
    /// Same shape as <see cref="WorldMovementCoverageSolidHost"/>: a self-installed host that rescans
    /// every half second, because the interior is rebuilt whenever the player enters it or the house
    /// is redecorated. Only objects under <c>HouseInterior_Runtime</c> are touched, so the city's own
    /// <c>Placed_*</c> buildings are left to the systems that already own them.
    /// </summary>
    [DefaultExecutionOrder(212)]
    [DisallowMultipleComponent]
    public sealed class HouseInteriorFurnitureSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 0.5f;
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<HouseInteriorFurnitureSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(HouseInteriorFurnitureSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<HouseInteriorFurnitureSolidHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking()
                || Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;
            Rescan();
        }

        public static void Rescan()
        {
            GameObject rootGo = GameObject.Find(HouseInteriorFurnitureSolidRules.InteriorRootName);
            if (rootGo == null)
            {
                return;
            }

            ApplyToInterior(rootGo.transform);
        }

        public static void ApplyToInterior(Transform interiorRoot)
        {
            if (interiorRoot == null)
            {
                return;
            }

            for (int i = 0; i < interiorRoot.childCount; i++)
            {
                Transform child = interiorRoot.GetChild(i);
                if (child != null && HouseInteriorFurnitureSolidRules.ShouldBlock(child.name))
                {
                    EnsureFurnitureSolid(child.gameObject);
                }
            }
        }

        /// <summary>Adds the non-trigger child. Returns null when there is no trigger to inset from.</summary>
        public static BoxCollider2D EnsureFurnitureSolid(GameObject furniture)
        {
            if (furniture == null || !HouseInteriorFurnitureSolidRules.ShouldBlock(furniture.name))
            {
                return null;
            }

            BoxCollider2D trigger = ResolveTrigger(furniture);
            if (trigger == null)
            {
                return null;
            }

            Transform existing = furniture.transform.Find(SolidChildName);
            GameObject child;
            if (existing != null)
            {
                child = existing.gameObject;
            }
            else
            {
                child = new GameObject(SolidChildName);
                child.transform.SetParent(furniture.transform, false);
                child.transform.localPosition = Vector3.zero;
            }

            BoxCollider2D solid = child.GetComponent<BoxCollider2D>();
            if (solid == null)
            {
                if (child.GetComponent<Collider2D>() != null)
                {
                    return null; // another solid shape is already there — leave it
                }

                solid = child.AddComponent<BoxCollider2D>();
            }

            solid.isTrigger = false;
            solid.offset = trigger.offset;
            solid.size = HouseInteriorFurnitureSolidRules.ResolveSolidLocalSize(trigger.size);

            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            if (child.GetComponent<WorldMovementBlockingColliderMarker>() == null)
            {
                child.AddComponent<WorldMovementBlockingColliderMarker>();
            }

            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
            return solid;
        }

        private static BoxCollider2D ResolveTrigger(GameObject furniture)
        {
            BoxCollider2D[] cols = furniture.GetComponents<BoxCollider2D>();
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i] != null && cols[i].isTrigger)
                {
                    return cols[i];
                }
            }

            return null;
        }
    }
}
