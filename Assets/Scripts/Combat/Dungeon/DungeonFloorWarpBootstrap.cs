using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — ascend warp at path end, descend warp at path start (floor &gt; 1).</summary>
    public static class DungeonFloorWarpBootstrap
    {
        public static void EnsureWarps(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            Transform root = GetOrCreateRoot();
            EnsureAscendWarp(root, f);
            EnsureDescendWarp(root, f);
        }

        private static Transform GetOrCreateRoot()
        {
            GameObject existing = GameObject.Find(DungeonFloorWarpLayoutRules.WarpRootName);
            if (existing != null)
            {
                return existing.transform;
            }

            GameObject root = new GameObject(DungeonFloorWarpLayoutRules.WarpRootName);
            GameObject arena = GameObject.Find(DungeonArenaLayoutRules.ArenaRootName);
            if (arena != null)
            {
                root.transform.SetParent(arena.transform, false);
            }

            return root.transform;
        }

        private static void EnsureAscendWarp(Transform root, int floor)
        {
            GameObject warp = FindOrCreate(root, DungeonFloorWarpLayoutRules.AscendWarpObjectName);
            warp.transform.position = DungeonFloorWarpLayoutRules.GetAscendWorldPosition(floor);
            ApplyVisual(warp, DungeonFloorWarpLayoutRules.AscendWarpColor);
            EnsureAscendInteract(warp);
            warp.SetActive(true);
        }

        private static void EnsureDescendWarp(Transform root, int floor)
        {
            GameObject warp = FindOrCreate(root, DungeonFloorWarpLayoutRules.DescendWarpObjectName);
            bool show = DungeonFloorAscendRules.CanDescendViaStairs(floor);
            warp.SetActive(show);
            if (!show)
            {
                return;
            }

            warp.transform.position = DungeonFloorWarpLayoutRules.GetDescendWorldPosition(floor);
            ApplyVisual(warp, DungeonFloorWarpLayoutRules.DescendWarpColor);
            EnsureDescendInteract(warp);
        }

        private static GameObject FindOrCreate(Transform root, string objectName)
        {
            Transform child = root.Find(objectName);
            if (child != null)
            {
                return child.gameObject;
            }

            GameObject go = new GameObject(objectName);
            go.transform.SetParent(root, false);
            return go;
        }

        private static void ApplyVisual(GameObject go, Color color)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreateWhiteSprite();
            sr.color = color;
            go.transform.localScale = DungeonFloorWarpLayoutRules.WarpVisualScale;
            sr.sortingOrder = 4;
        }

        private static void EnsureAscendInteract(GameObject go)
        {
            if (!go.TryGetComponent(out BoxCollider2D col))
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = DungeonFloorWarpLayoutRules.WarpTriggerSize;

            if (!go.TryGetComponent(out DungeonFloorStairsInteractable interact))
            {
                go.AddComponent<DungeonFloorStairsInteractable>();
            }
        }

        private static void EnsureDescendInteract(GameObject go)
        {
            if (!go.TryGetComponent(out BoxCollider2D col))
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = DungeonFloorWarpLayoutRules.WarpTriggerSize;

            if (!go.TryGetComponent(out DungeonFloorDescendWarpInteractable interact))
            {
                go.AddComponent<DungeonFloorDescendWarpInteractable>();
            }
        }

        private static Sprite CreateWhiteSprite()
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
