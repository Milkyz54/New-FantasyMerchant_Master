using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A/C — solid movement colliders on NPCs that only had trigger interact volumes.</summary>
    public static class WorldMovementActorColliderBridge
    {
        public const string ChildName = "MovementBlockCollider";
        private const float DefaultNpcRadius = 0.3f;

        public static void EnsureAllActorColliders()
        {
            EnsureOnType<NpcShopMerchantNpc>();
            EnsureOnType<ShopNpcWander>();
            EnsureOnType<WeddingShopNpc>();
            EnsureOnType<KappaNpc>();
            EnsureOnPedestrians();
            EnsureOnType<EnemyChaseAI>();
            EnsureOnType<SimpleEnemy>();
            EnsureGiftInteractionColliders();
            EnsureLoanSharkColliders();
        }

        private static void EnsureOnPedestrians()
        {
            GameObject[] all = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go != null && go.name.StartsWith("Pedestrian_", System.StringComparison.Ordinal))
                {
                    EnsureMovementCollider(go, DefaultNpcRadius);
                }
            }
        }

        private static void EnsureOnType<T>() where T : Component
        {
            T[] actors = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < actors.Length; i++)
            {
                T actor = actors[i];
                if (actor != null)
                {
                    EnsureMovementCollider(actor.gameObject, DefaultNpcRadius);
                }
            }
        }

        private static void EnsureGiftInteractionColliders()
        {
            GiftInteraction[] gifts = Object.FindObjectsByType<GiftInteraction>(FindObjectsSortMode.None);
            for (int i = 0; i < gifts.Length; i++)
            {
                GiftInteraction gift = gifts[i];
                if (gift == null)
                {
                    continue;
                }

                EnsureMovementCollider(gift.gameObject, DefaultNpcRadius);
                PreserveRootBoxTrigger(gift.gameObject);
            }
        }

        private static void EnsureLoanSharkColliders()
        {
            LoanSharkApeNpc[] sharks = Object.FindObjectsByType<LoanSharkApeNpc>(FindObjectsSortMode.None);
            for (int i = 0; i < sharks.Length; i++)
            {
                LoanSharkApeNpc shark = sharks[i];
                if (shark == null)
                {
                    continue;
                }

                EnsureMovementCollider(shark.gameObject, DefaultNpcRadius);
            }
        }

        private static void PreserveRootBoxTrigger(GameObject owner)
        {
            BoxCollider2D box = owner.GetComponent<BoxCollider2D>();
            if (box != null)
            {
                box.isTrigger = true;
            }
        }

        private static void EnsureMovementCollider(GameObject owner, float radius)
        {
            if (owner == null || WorldMovementWarpWalkableRules.IsWarpWalkableObject(owner))
            {
                return;
            }

            Transform existing = owner.transform.Find(ChildName);
            if (existing != null)
            {
                return;
            }

            GameObject child = new GameObject(ChildName);
            child.transform.SetParent(owner.transform, false);
            child.transform.localPosition = Vector3.zero;

            CircleCollider2D col = child.AddComponent<CircleCollider2D>();
            col.isTrigger = false;
            col.radius = radius;
            // Townsfolk bar the way, but never shove: the circle may appear when the hero already stands beside them.
            if (!owner.GetComponent<EnemyChaseAI>() && !owner.GetComponent<SimpleEnemy>()) col.forceSendLayers = 0;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            child.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(owner, WorldMovementTagDefinitions.Solid);
            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
        }
    }
}
