using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Resolve actor from child movement colliders (MovementBlockCollider).</summary>
    public static class WorldMovementActorRootRules
    {
        public static bool TryResolveActorRoot(Collider2D hit, out GameObject actorRoot)
        {
            actorRoot = null;
            if (hit == null)
            {
                return false;
            }

            Transform t = hit.transform;
            while (t != null)
            {
                if (IsActorRoot(t.gameObject))
                {
                    actorRoot = t.gameObject;
                    return true;
                }

                t = t.parent;
            }

            if (hit.attachedRigidbody != null)
            {
                actorRoot = hit.attachedRigidbody.gameObject;
                return IsActorRoot(actorRoot);
            }

            actorRoot = hit.gameObject;
            return IsActorRoot(actorRoot);
        }

        public static bool IsActorRoot(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            return go.GetComponent<NpcShopMerchantNpc>() != null
                || go.GetComponent<ShopNpcWander>() != null
                || go.GetComponent<WeddingShopNpc>() != null
                || go.GetComponent<KappaNpc>() != null
                || go.GetComponent<EnemyChaseAI>() != null
                || go.GetComponent<SimpleEnemy>() != null
                || go.GetComponent<RaidBossEnemy>() != null
                || go.CompareTag("Player")
                || go.name.StartsWith("Pedestrian_", System.StringComparison.Ordinal);
        }

        public static bool SharesMovementBody(Collider2D hit, Collider2D self)
        {
            if (hit == null || self == null)
            {
                return false;
            }

            if (hit == self)
            {
                return true;
            }

            Transform t = hit.transform;
            while (t != null)
            {
                if (t.gameObject == self.gameObject)
                {
                    return true;
                }

                if (self.attachedRigidbody != null)
                {
                    Rigidbody2D rb = t.GetComponent<Rigidbody2D>();
                    if (rb != null && rb == self.attachedRigidbody)
                    {
                        return true;
                    }
                }

                t = t.parent;
            }

            return false;
        }
    }
}
