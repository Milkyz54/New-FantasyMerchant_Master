using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Builds shop interior NPC GameObjects from <see cref="ShopInteriorRegistry"/> defs.</summary>
    public static class ShopInteriorNpcSpawner
    {
        public static Bounds EnsureInteriorShell(Scene scene, ShopInteriorDef def, Transform root)
        {
            EnsureFloor(scene, root, def.PatrolHalfExtents);
            SyncFloorScale(root, def.PatrolHalfExtents);
            ShopInteriorBoundaryVisuals.EnsureVisibleWalls(root, def.PatrolHalfExtents);
            EnsurePatrolZone(scene, root, def.PatrolHalfExtents, out Bounds patrolBounds);
            EnsureExitPortal(scene, root, def.ExitLocalPosition);
            return patrolBounds;
        }

        public static void SpawnNpcs(Scene scene, ShopInteriorDef def, Bounds patrolBounds)
        {
            if (def.Npcs == null)
            {
                return;
            }

            for (int i = 0; i < def.Npcs.Length; i++)
            {
                SpawnOne(scene, def.Npcs[i], patrolBounds);
            }
        }

        private static void SpawnOne(Scene scene, ShopNpcSpawnDef npc, Bounds patrolBounds)
        {
            if (HasNamedObjectInScene(scene, npc.ObjectName))
            {
                return;
            }

            switch (npc.Role)
            {
                case ShopNpcSpawnRole.ServiceWedding:
                    SpawnServiceWedding(scene, npc);
                    return;
                case ShopNpcSpawnRole.ServiceConstruction:
                    SpawnServiceConstruction(scene, npc);
                    return;
                case ShopNpcSpawnRole.LoanApeBroker:
                    ShopInteriorApeLoanNpcSpawnBridge.Spawn(scene, npc, patrolBounds);
                    return;
            }

            GameObject go = new GameObject(npc.ObjectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = npc.LocalPosition;

            AddVisual(go, npc.Color);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.8f, 1.8f);

            // Cashier (dual-shop interiors) keeps GiftInteraction only — no NpcShopMerchantNpc here so E does
            // not open Material/Seed panels on counter NPCs meant for relationship play (gift F, talk T).
            bool opensShop = npc.Role == ShopNpcSpawnRole.MerchantOnly
                || npc.Role == ShopNpcSpawnRole.RelationshipSingle;

            if (opensShop && npc.ShopKind.HasValue)
            {
                NpcShopMerchantNpc merchant = go.AddComponent<NpcShopMerchantNpc>();
                merchant.Configure(npc.ShopKind.Value);
            }

            bool hasGift = npc.Role == ShopNpcSpawnRole.RelationshipSingle
                || npc.Role == ShopNpcSpawnRole.Cashier
                || npc.Role == ShopNpcSpawnRole.Partner;

            if (hasGift && !string.IsNullOrWhiteSpace(npc.NpcId))
            {
                GiftInteraction gift = go.AddComponent<GiftInteraction>();
                gift.Configure(npc.NpcId);
            }

            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            wander.Configure(patrolBounds);
        }

        private static void SpawnServiceWedding(Scene scene, ShopNpcSpawnDef npc)
        {
            if (Object.FindFirstObjectByType<WeddingShopNpc>() != null)
            {
                return;
            }

            GameObject go = new GameObject(npc.ObjectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = npc.LocalPosition;
            AddVisual(go, npc.Color);
            go.AddComponent<WeddingShopNpc>();
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            wander.Configure(new Bounds(npc.LocalPosition, new Vector3(6f, 4f, 0f)));
        }

        private static void SpawnServiceConstruction(Scene scene, ShopNpcSpawnDef npc)
        {
            if (Object.FindFirstObjectByType<ConstructionShopNpc>() != null)
            {
                return;
            }

            GameObject go = new GameObject(npc.ObjectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = npc.LocalPosition;
            AddVisual(go, npc.Color);
            go.AddComponent<ConstructionShopNpc>();
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            wander.Configure(new Bounds(npc.LocalPosition, new Vector3(6f, 4f, 0f)));
        }

        private static void AddVisual(GameObject go, Color color)
        {
            go.transform.localScale = new Vector3(2.2f, 2.2f, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;

            // Pixels-per-unit is the texture width so the sprite is exactly one unit before scaling:
            // at the old fixed 64 ppu this 4x4 texture rendered 0.06 units, which left every shop NPC a
            // 0.14-unit speck on screen while its movement solid (r=0.3, scaled) was ten times that.
            // One unit here means the NPC fills its 2.2 scale and the solid sits comfortably inside it.
            sr.sprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                tex.width);
            sr.color = color;
            sr.sortingOrder = 6;
        }

        private static void SyncFloorScale(Transform root, Vector2 halfExtents)
        {
            GameObject floor = FindChild(root, "InteriorFloor");
            if (floor == null)
            {
                return;
            }

            floor.transform.localScale = new Vector3(halfExtents.x * 2.2f, halfExtents.y * 2.2f, 1f);
        }

        private static void EnsureFloor(Scene scene, Transform root, Vector2 halfExtents)
        {
            if (HasNamedChild(root, "InteriorFloor"))
            {
                return;
            }

            GameObject floor = new GameObject("InteriorFloor");
            floor.transform.SetParent(root, false);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(halfExtents.x * 2.2f, halfExtents.y * 2.2f, 1f);
            SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            sr.color = new Color(0.42f, 0.40f, 0.36f, 1f);
            sr.sortingOrder = 0;
        }

        private static void EnsurePatrolZone(Scene scene, Transform root, Vector2 halfExtents, out Bounds bounds)
        {
            GameObject zone = FindChild(root, "PatrolZone");
            if (zone == null)
            {
                zone = new GameObject("PatrolZone");
                zone.transform.SetParent(root, false);
                zone.transform.localPosition = Vector3.zero;
            }

            BoxCollider2D col = zone.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = zone.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = new Vector2(halfExtents.x * 2f, halfExtents.y * 2f);
            bounds = col.bounds;
        }

        private static void EnsureExitPortal(Scene scene, Transform root, Vector3 localPos)
        {
            if (HasNamedChild(root, "Exit_Door"))
            {
                return;
            }

            GameObject exit = new GameObject("Exit_Door");
            exit.transform.SetParent(root, false);
            exit.transform.localPosition = localPos;
            exit.transform.localScale = new Vector3(2.5f, 1.2f, 1f);
            SpriteRenderer sr = exit.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            sr.color = new Color(0.55f, 0.35f, 0.2f, 1f);
            sr.sortingOrder = 2;
            BoxCollider2D col = exit.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2f, 1f);
            exit.AddComponent<ShopInteriorExitPortal>();
        }

        private static bool HasNamedObjectInScene(Scene scene, string objectName)
        {
            if (!scene.IsValid())
            {
                return false;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (HasNamedChildRecursive(roots[r], objectName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNamedChildRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return false;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                return true;
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                if (HasNamedChildRecursive(t.GetChild(i).gameObject, objectName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNamedChild(Transform root, string name)
        {
            return FindChild(root, name) != null;
        }

        private static GameObject FindChild(Transform root, string name)
        {
            if (root == null)
            {
                return null;
            }

            for (int i = 0; i < root.childCount; i++)
            {
                Transform c = root.GetChild(i);
                if (string.Equals(c.name, name, System.StringComparison.Ordinal))
                {
                    return c.gameObject;
                }
            }

            return null;
        }
    }
}
