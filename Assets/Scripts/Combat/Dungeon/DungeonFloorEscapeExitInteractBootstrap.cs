using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Floor 1 ^ tile — E exits dungeon (entrance escape marker).</summary>
    public static class DungeonFloorEscapeExitInteractBootstrap
    {
        private const string RootName = "DungeonFloorEscapeExitInteract";

        public static void EnsureForFloor(int floor)
        {
            if (floor != 1)
            {
                return;
            }

            Vector3 world = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                floor,
                DungeonFloorLayoutCell.EscapeExit,
                DungeonFloorWarpPlacementRules.GetDescendWorldPosition(floor));

            Transform root = GetOrCreateRoot();
            GameObject marker = GameObject.Find($"{RootName}_F{floor}");
            if (marker == null)
            {
                marker = new GameObject($"{RootName}_F{floor}");
                marker.transform.SetParent(root, false);
            }

            marker.transform.position = world;
            ApplyGrayExitVisual(marker);
            if (!marker.TryGetComponent(out CircleCollider2D col))
            {
                col = marker.AddComponent<CircleCollider2D>();
            }

            col.isTrigger = true;
            col.radius = 1.15f;
            col.enabled = true;

            if (marker.TryGetComponent(out DungeonFloorExitPortalInteractable legacyExit))
            {
                Object.Destroy(legacyExit);
            }

            if (!marker.TryGetComponent(out DungeonFloorEscapeExitInteractable interact))
            {
                marker.AddComponent<DungeonFloorEscapeExitInteractable>();
            }
        }

        private static Transform GetOrCreateRoot()
        {
            GameObject existing = GameObject.Find(RootName);
            if (existing != null)
            {
                return existing.transform;
            }

            GameObject root = new GameObject(RootName);
            GameObject arena = GameObject.Find(DungeonArenaLayoutRules.ArenaRootName);
            if (arena != null)
            {
                root.transform.SetParent(arena.transform, false);
            }

            return root.transform;
        }

        private static void ApplyGrayExitVisual(GameObject go)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            Texture2D tex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            sr.color = DungeonFloorGrayExitPortalVisualRules.LockedGrayColor;
            sr.sortingOrder = DungeonFloorGrayExitPortalVisualRules.PortalSortOrder;
            go.transform.localScale = DungeonFloorGrayExitPortalVisualRules.PortalVisualSize;
        }
    }
}
