using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — open arena, corner warps, spread monster spawns.</summary>
    public static class DungeonArenaLayoutBootstrap
    {
        public const string InteriorWallsRootName = "DungeonPathInteriorWalls";
        public const string PathTilesRootName = "DungeonPathFloorTiles";

        public static void EnsureArenaLayout(int floor, bool relocatePlayerToEntrySpawn = false)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            EnsureGround();
            EnsureBoundaryWalls();
            ClearZigzagVisuals();
            DungeonFloorLayoutBootstrap.EnsureFloorLayout(f);
            EnsureSpawnGridOnSpawner(f);
            DungeonFloorWarpBootstrap.EnsureWarps(f);
            DungeonFloorLayoutWarpBridge.ApplyLayoutWarps(f);
            DungeonFloorEscapeExitInteractBootstrap.EnsureForFloor(f);
            DungeonFloorLayoutMovementClampBridge.EnsureOnPlayer();
            DungeonFloorHudOverlayBridge.Refresh(f);
            if (relocatePlayerToEntrySpawn)
            {
                TeleportPlayerToSpawn(f);
            }
        }

        private static void EnsureGround()
        {
            GameObject ground = GameObject.Find(DungeonArenaLayoutRules.GroundObjectName);
            if (ground == null)
            {
                return;
            }

            ground.transform.position = DungeonArenaLayoutRules.ArenaCenter;
            ground.transform.localScale = DungeonArenaLayoutRules.GroundScale;
            if (!ground.TryGetComponent(out SpriteRenderer sr))
            {
                sr = ground.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreateWhiteSprite();
            sr.color = DungeonArenaLayoutRules.GroundColor;
            sr.sortingOrder = 0;
        }

        private static void EnsureBoundaryWalls()
        {
            Transform root = GetOrCreateRoot(DungeonArenaLayoutRules.BoundsRootName);
            ClearChildren(root);

            IReadOnlyList<(Vector3 center, Vector2 size)> segments = DungeonArenaLayoutRules.GetBoundaryWallSegments();
            for (int i = 0; i < segments.Count; i++)
            {
                (Vector3 center, Vector2 size) seg = segments[i];
                GameObject wall = new GameObject($"BoundaryWall_{i}");
                wall.transform.SetParent(root, false);
                wall.transform.position = seg.center;
                ApplyTileVisual(wall, seg.size, DungeonArenaLayoutRules.BoundaryColor, 5);
                BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
                col.size = seg.size;
                col.isTrigger = false;
                DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
            }
        }

        private static void ClearZigzagVisuals()
        {
            Transform pathRoot = GameObject.Find(PathTilesRootName)?.transform;
            if (pathRoot != null)
            {
                ClearChildren(pathRoot);
            }

            Transform blockRoot = GameObject.Find(InteriorWallsRootName)?.transform;
            if (blockRoot != null)
            {
                ClearChildren(blockRoot);
            }
        }

        private static void EnsureSpawnGridOnSpawner(int floor)
        {
            MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                return;
            }

            Transform gridRoot = GetOrCreateRoot(DungeonArenaLayoutRules.SpawnGridRootName);
            ClearChildren(gridRoot);
            gridRoot.position = DungeonArenaLayoutRules.ArenaCenter;

            int maxSpawns = 20;
            int planned = spawner.GetDungeonPlannedSpawnCount();
            if (planned > 0)
            {
                maxSpawns = planned;
            }

            IReadOnlyList<Vector3> positions;
            if (!DungeonFloorLayoutBootstrap.TryGetSpawnZonePositions(floor, out positions) ||
                positions == null ||
                positions.Count == 0)
            {
                positions = DungeonArenaOpenLayoutRules.BuildSpreadMonsterSpawnPositions(floor, maxSpawns);
            }
            else
            {
                // maxSpawns was read from the CSV above and then thrown away on this path: the floor
                // got one monster per 'S' cell and MonsterSpawner clamped the rest away, so the level
                // art decided the count and monster_count did nothing. Top the authored cells up from
                // the floor's own walkable tiles instead (§P2).
                positions = DungeonSpawnPointTopUpRules.BuildSpawnPositions(
                    positions,
                    CollectFillCells(floor),
                    DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor),
                    DungeonSpawnPointTopUpRules.DefaultKeepClearRadius,
                    DungeonSpawnPointTopUpRules.DefaultDuplicateOffset,
                    maxSpawns);
            }
            var points = new Transform[positions.Count];
            for (int i = 0; i < positions.Count; i++)
            {
                GameObject node = new GameObject($"Spawn_{i:00}");
                node.transform.SetParent(gridRoot, false);
                node.transform.position = positions[i];
                points[i] = node.transform;
            }

            spawner.ApplyRuntimeSpawnGrid(points, 3f);
        }

        /// <summary>Plain walkable tiles a monster may stand on - no hazards, stairs, chests or exits, and none behind the boss door, which opens only when all of them are beaten.</summary>
        private static List<Vector3> CollectFillCells(int floor)
        {
            List<Vector3> cells = new List<Vector3>(64);
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.Floor, cells);
            if (DungeonBossDoorRules.TryGetGap(floor, out Rect door)) cells.RemoveAll(cell => DungeonBossDoorRules.IsBeyond(door, cell));
            return cells;
        }

        private static void TeleportPlayerToSpawn(int floor)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            Vector3 spawn = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor);
            spawn.z = player.transform.position.z;
            player.transform.position = spawn;
            if (player.TryGetComponent(out Rigidbody2D rb))
            {
                rb.position = spawn;
            }
        }

        private static Transform GetOrCreateRoot(string rootName)
        {
            GameObject existing = GameObject.Find(rootName);
            if (existing != null)
            {
                return existing.transform;
            }

            GameObject arena = GameObject.Find(DungeonArenaLayoutRules.ArenaRootName);
            GameObject root = new GameObject(rootName);
            if (arena != null)
            {
                root.transform.SetParent(arena.transform, false);
            }

            return root.transform;
        }

        private static void ClearChildren(Transform parent)
        {
            if (parent == null)
            {
                return;
            }

            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject child = parent.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Object.Destroy(child);
                }
                else
                {
                    Object.DestroyImmediate(child);
                }
            }
        }

        private static void ApplyTileVisual(GameObject go, Vector2 size, Color color, int sortOrder)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreateWhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortOrder;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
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
