using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — farm plot colliders must not inherit Solid from Warehouse parent.</summary>
    public static class WorldMovementFarmTileSolidInheritanceRules
    {
        public static bool HasSolidTagOnCollider(Transform colliderTransform)
        {
            if (colliderTransform == null)
            {
                return false;
            }

            if (colliderTransform.GetComponent<FarmTile>() != null)
            {
                return colliderTransform.CompareTag(WorldMovementTagDefinitions.Solid);
            }

            Transform t = colliderTransform;
            while (t != null)
            {
                if (t.CompareTag(WorldMovementTagDefinitions.Solid))
                {
                    return true;
                }

                t = t.parent;
            }

            return false;
        }
    }
}
