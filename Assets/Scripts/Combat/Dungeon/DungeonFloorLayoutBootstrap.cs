using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Builds per-floor layout from FloorData + DUNGEON_FloorLayouts.md ASCII grids.</summary>
    public static class DungeonFloorLayoutBootstrap
    {
        private static readonly List<Vector3> CellScratch = new List<Vector3>(64);
        private static Sprite whiteSprite;

        public static void EnsureFloorLayout(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            FloorData data = DungeonFloorDataCatalog.Load(f);
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(f, out string[] rows))
            {
                return;
            }

            Transform root = GetOrCreateLayoutRoot();
            ClearChildren(root);
            bool enabled = data == null || data.IsEnabledAtRuntime;
            root.gameObject.SetActive(enabled);
            DungeonFloorScenery.Dress(f, enabled ? rows : null);
            if (!enabled)
            {
                return;
            }

            BuildInteriorFromGrid(f, rows, root);
            BuildMarkers(f, rows, root);
        }

        public static Vector3 GetPlayerSpawnWorld(int floor)
        {
            Vector3 fallback = DungeonArenaOpenLayoutRules.GetPlayerSpawnWorld(floor);
            return DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                floor,
                DungeonFloorLayoutCell.PlayerStart,
                fallback);
        }

        public static bool TryGetSpawnZonePositions(int floor, out IReadOnlyList<Vector3> positions)
        {
            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.SpawnZone, CellScratch);
            if (CellScratch.Count == 0)
            {
                positions = null;
                return false;
            }

            positions = CellScratch.ToArray();
            return true;
        }

        private static void BuildInteriorFromGrid(int floor, string[] rows, Transform root)
        {
            Transform wallsRoot = GetOrCreateChild(root, DungeonArenaLayoutBootstrap.InteriorWallsRootName);
            Transform floorRoot = GetOrCreateChild(root, DungeonArenaLayoutBootstrap.PathTilesRootName);
            Transform hazardRoot = GetOrCreateChild(root, "DungeonHazardTiles");
            ClearChildren(wallsRoot);
            ClearChildren(floorRoot);
            ClearChildren(hazardRoot);

            float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
            Vector2 tileSize = new Vector2(cell * 0.96f, cell * 0.96f);
            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    DungeonFloorLayoutCell layoutCell = DungeonFloorAsciiLayoutRules.ParseCell(line[col]);
                    if (layoutCell == DungeonFloorLayoutCell.Empty)
                    {
                        continue;
                    }

                    Vector3 world = DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row);
                    if (DungeonFloorLayoutPassableFloorPaintRules.ShouldPaintFloorUnder(layoutCell))
                    {
                        CreateFloorTile(floorRoot, world, tileSize);
                    }

                    switch (layoutCell)
                    {
                        case DungeonFloorLayoutCell.Wall:
                            CreateWallTile(wallsRoot, world, tileSize);
                            break;
                        case DungeonFloorLayoutCell.Floor:
                            break;
                        case DungeonFloorLayoutCell.Hazard:
                            CreateHazardTile(hazardRoot, world, tileSize);
                            break;
                        case DungeonFloorLayoutCell.Tree:
                            CreateTreeObstacle(root, world, cell);
                            break;
                    }
                }
            }
        }

        private static void BuildMarkers(int floor, string[] rows, Transform root)
        {
            Transform markers = GetOrCreateChild(root, "DungeonLayoutMarkers");
            ClearChildren(markers);

            PlaceTaggedEmpty(markers, floor, DungeonFloorLayoutCell.SpawnZone, "SpawnZone");
            PlaceTaggedEmpty(markers, floor, DungeonFloorLayoutCell.PlayerStart, "PlayerStart");
            PlaceTaggedEmpty(markers, floor, DungeonFloorLayoutCell.BossSpawn, "BossSpawn");

            int chestIndex = 0;
            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.TreasureChest, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                CreateTreasureChest(markers, CellScratch[i], chestIndex++, floor);
            }

            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.BossDoor, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                CreateBossDoor(markers, CellScratch[i], i, floor);
            }

            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.Trap, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                CreateTrapSpike(markers, CellScratch[i], i, DungeonFloorDataCatalog.Load(floor).TrapDamage);
            }

            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.ExitPortal, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                CreateExitPortal(markers, CellScratch[i], i, floor);
            }

            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.StairDown, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                CreateStairMarker(markers, CellScratch[i], i);
            }
        }

        private static void PlaceTaggedEmpty(Transform parent, int floor, DungeonFloorLayoutCell type, string tag)
        {
            CellScratch.Clear();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, type, CellScratch);
            for (int i = 0; i < CellScratch.Count; i++)
            {
                GameObject go = new GameObject($"{tag}_{i:00}");
                go.transform.SetParent(parent, false);
                go.transform.position = CellScratch[i];
                DungeonFloorLayoutPhysics.TrySetTag(go, tag);
            }
        }

        private static void CreateWallTile(Transform parent, Vector3 world, Vector2 size)
        {
            GameObject go = new GameObject("Wall");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, DungeonFloorLayoutObstacleVisualRules.WallTileColor, DungeonFloorLayoutObstacleVisualRules.WallSortOrder, size);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
        }

        private static void CreateFloorTile(Transform parent, Vector3 world, Vector2 size)
        {
            GameObject go = new GameObject("FloorTile");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, DungeonFloorLayoutObstacleVisualRules.FloorTileColor, DungeonFloorLayoutObstacleVisualRules.FloorSortOrder, size);
        }

        private static void CreateHazardTile(Transform parent, Vector3 world, Vector2 size)
        {
            GameObject go = new GameObject("HazardTile");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, DungeonFloorLayoutObstacleVisualRules.HazardTileColor, DungeonFloorLayoutObstacleVisualRules.HazardSortOrder, size);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            col.isTrigger = true;
            go.AddComponent<DungeonFloorHazardTile>();
            DungeonFloorLayoutPhysics.TrySetTag(go, DungeonFloorLayoutPhysics.HazardTag);
        }

        /// <summary>One tree is one cell of the map; at a fixed 1.6 it filled three and walled the hero in on floor 8.</summary>
        private static void CreateTreeObstacle(Transform parent, Vector3 world, float cell)
        {
            GameObject go = new GameObject("TreeObstacle");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, DungeonFloorLayoutObstacleVisualRules.TreeTileColor, DungeonFloorLayoutObstacleVisualRules.TreeSortOrder, new Vector2(cell, cell));
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.48f;
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
        }

        private static void CreateTreasureChest(Transform parent, Vector3 world, int index, int floor)
        {
            GameObject go = new GameObject($"TreasureChest_{index:00}");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, new Color32(0xCC, 0x99, 0x33, 0xFF), 8, new Vector2(1.1f, 1.1f));
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = Vector2.one * 1.3f; // within reach from every side
            go.AddComponent<DungeonTreasureChest>().Place(floor, index);
        }

        private static void CreateBossDoor(Transform parent, Vector3 world, int index, int floor)
        {
            GameObject go = new GameObject($"BossDoor_{index:00}");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, new Color32(0x88, 0x22, 0x22, 0xFF), 9, new Vector2(2.2f, 0.65f));
            var gate = go.AddComponent<DungeonBossDoorGate>();
            if (DungeonBossDoorRules.TryGetGap(floor, out Rect gap)) gate.Fill(gap);
        }

        private static void CreateTrapSpike(Transform parent, Vector3 world, int index, int damage)
        {
            GameObject go = new GameObject($"TrapSpike_{index:00}");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, DungeonFloorLayoutObstacleVisualRules.TrapTileColor, DungeonFloorLayoutObstacleVisualRules.TrapSortOrder, new Vector2(0.9f, 0.9f));
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            go.AddComponent<DungeonTrapSpike>().SetDamage(damage);
        }

        private static void CreateExitPortal(Transform parent, Vector3 world, int index, int floor)
        {
            GameObject go = new GameObject($"ExitPortal_{index:00}");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            if (floor == 1)
            {
                ApplySprite(
                    go,
                    DungeonFloorGrayExitPortalVisualRules.LockedGrayColor,
                    DungeonFloorGrayExitPortalVisualRules.PortalSortOrder,
                    DungeonFloorGrayExitPortalVisualRules.PortalVisualSize);
                DungeonFloorExitPortalInteractBootstrap.EnsureOnPortal(go);
                return;
            }

            ApplySprite(go, new Color32(0x66, 0xAA, 0xFF, 0xFF), 10, new Vector2(1.2f, 1.2f));
            go.AddComponent<DungeonFloorLayoutPortalGate>();
        }

        private static void CreateStairMarker(Transform parent, Vector3 world, int index)
        {
            GameObject go = new GameObject($"StairDown_{index:00}");
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            ApplySprite(go, new Color32(0xDD, 0xAA, 0x44, 0xFF), 10, new Vector2(1f, 1f));
            go.AddComponent<DungeonFloorLayoutPortalGate>();
        }

        private static void ApplySprite(GameObject go, Color color, int sortOrder, Vector2 size)
        {
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetWhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortOrder;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
        }

        private static Sprite GetWhiteSprite()
        {
            if (whiteSprite != null)
            {
                return whiteSprite;
            }

            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            return whiteSprite;
        }

        private static Transform GetOrCreateLayoutRoot()
        {
            GameObject existing = GameObject.Find(DungeonFloorAsciiLayoutRules.LayoutRootName);
            if (existing != null)
            {
                return existing.transform;
            }

            GameObject root = new GameObject(DungeonFloorAsciiLayoutRules.LayoutRootName);
            GameObject arena = GameObject.Find(DungeonArenaLayoutRules.ArenaRootName);
            if (arena != null)
            {
                root.transform.SetParent(arena.transform, false);
            }

            return root.transform;
        }

        private static Transform GetOrCreateChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                return child;
            }

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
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
                    // Destroy waits for the end of the frame. Left in place, the old "walls" and "tiles"
                    // groups were found again by name, filled with the next floor, and taken down with it.
                    child.SetActive(false);
                    child.transform.SetParent(null, false);
                    Object.Destroy(child);
                }
                else
                {
                    Object.DestroyImmediate(child);
                }
            }
        }
    }
}
