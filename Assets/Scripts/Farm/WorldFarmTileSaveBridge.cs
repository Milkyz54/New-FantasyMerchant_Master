using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Farm
{
    /// <summary>§WorldFarmTile save — mirror free-form farm tiles on Main into <see cref="GameSaveFile"/>.</summary>
    public static class WorldFarmTileSaveBridge
    {
        private static WorldFarmTileSnapshot[] s_pendingRestore;

        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            WorldFarmTileSnapshot[] runtime = CaptureRuntimeSnapshots();
            if (runtime.Length > 0)
            {
                file.worldFarmTiles = runtime;
                return;
            }

            if (s_pendingRestore != null && s_pendingRestore.Length > 0)
            {
                file.worldFarmTiles = s_pendingRestore;
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || !MainFarmPlayAreaRules.IsMainFarmPlayArea(active.name))
            {
                if (file.worldFarmTiles == null)
                {
                    file.worldFarmTiles = Array.Empty<WorldFarmTileSnapshot>();
                }

                return;
            }

            file.worldFarmTiles = Array.Empty<WorldFarmTileSnapshot>();
        }

        /// <summary>Session stash before Main unloads (commerce hub / forest warp) — restored on return without full save.</summary>
        public static void StashRuntimeTilesForSceneReturn()
        {
            s_pendingRestore = CaptureRuntimeSnapshots();
        }

        private static WorldFarmTileSnapshot[] CaptureRuntimeSnapshots()
        {
            WorldFarmTile[] tiles = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            if (tiles == null || tiles.Length == 0)
            {
                return Array.Empty<WorldFarmTileSnapshot>();
            }

            var rows = new List<WorldFarmTileSnapshot>(tiles.Length);
            for (int i = 0; i < tiles.Length; i++)
            {
                WorldFarmTile tile = tiles[i];
                if (tile == null || tile.State == WorldFarmTileState.Untilled)
                {
                    continue;
                }

                rows.Add(tile.BuildSnapshot());
            }

            return rows.Count == 0
                ? Array.Empty<WorldFarmTileSnapshot>()
                : rows.ToArray();
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            s_pendingRestore = file?.worldFarmTiles ?? Array.Empty<WorldFarmTileSnapshot>();
            TryApplyPendingToMainScene();
        }

        internal static void TryApplyPendingToMainScene()
        {
            if (s_pendingRestore == null)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || !MainFarmPlayAreaRules.IsMainFarmPlayArea(active.name))
            {
                return;
            }

            WorldFarmTileSnapshot[] rows = s_pendingRestore;
            s_pendingRestore = null;
            ReplaceRuntimeTiles(active, rows);
            if (Application.isPlaying)
            {
                PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady();
            }
        }

        private static void ReplaceRuntimeTiles(Scene scene, WorldFarmTileSnapshot[] rows)
        {
            WorldFarmTillController controller = FindTillController(scene);
            ClearExistingRuntimeTiles(controller, scene);

            if (rows == null || rows.Length == 0)
            {
                return;
            }

            if (controller == null)
            {
                WorldFarmRuntimeBootstrap.TryApply(scene);
                controller = FindTillController(scene);
            }

            if (controller == null)
            {
                return;
            }

            Transform parent = controller.transform;
            for (int i = 0; i < rows.Length; i++)
            {
                WorldFarmTileSnapshot snap = rows[i];
                if (snap == null || !ShouldRestoreSnapshot(snap))
                {
                    continue;
                }

                GameObject go = new GameObject("WorldFarmTile");
                go.transform.SetParent(parent, false);
                WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
                tile.RestoreFromSnapshot(snap);
                controller.RegisterRestoredTilledCell(CellOf(snap.worldX, snap.worldY));
            }
        }

        private static bool ShouldRestoreSnapshot(WorldFarmTileSnapshot snap)
        {
            if (string.IsNullOrWhiteSpace(snap.state))
            {
                return true;
            }

            return !string.Equals(
                snap.state.Trim(),
                WorldFarmTileState.Untilled.ToString(),
                StringComparison.OrdinalIgnoreCase);
        }

        private static void ClearExistingRuntimeTiles(WorldFarmTillController controller, Scene scene)
        {
            if (controller != null)
            {
                Transform parent = controller.transform;
                for (int i = parent.childCount - 1; i >= 0; i--)
                {
                    Transform child = parent.GetChild(i);
                    if (child != null && child.GetComponent<WorldFarmTile>() != null)
                    {
                        DestroyTileObject(child.gameObject);
                    }
                }

                controller.ClearTilledCellsForRestore();
                return;
            }

            WorldFarmTile[] tiles = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < tiles.Length; i++)
            {
                WorldFarmTile tile = tiles[i];
                if (tile != null)
                {
                    DestroyTileObject(tile.gameObject);
                }
            }
        }

        private static void DestroyTileObject(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(go);
            }
            else
            {
                Object.DestroyImmediate(go);
            }
        }

        private static WorldFarmTillController FindTillController(Scene scene)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject root = roots[i];
                if (root == null)
                {
                    continue;
                }

                WorldFarmTillController direct = root.GetComponentInChildren<WorldFarmTillController>(true);
                if (direct != null)
                {
                    return direct;
                }
            }

            return Object.FindFirstObjectByType<WorldFarmTillController>(FindObjectsInactive.Include);
        }

        private static Vector2Int CellOf(float worldX, float worldY) =>
            new Vector2Int(Mathf.RoundToInt(worldX), Mathf.RoundToInt(worldY));
    }
}
