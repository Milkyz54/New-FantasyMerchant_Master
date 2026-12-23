using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementWorldFarmTileSaveRulesTests
    {
        private GameObject tillRoot;
        private WorldFarmTillController tillController;
        private bool createdTillRootForTest;

        [SetUp]
        public void SetUp()
        {
#if UNITY_EDITOR
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
#endif

            tillController = Object.FindFirstObjectByType<WorldFarmTillController>(FindObjectsInactive.Include);
            if (tillController != null)
            {
                tillRoot = tillController.gameObject;
                createdTillRootForTest = false;
                return;
            }

            tillRoot = new GameObject("WorldFarmRuntimeRoot_Test");
            tillController = tillRoot.AddComponent<WorldFarmTillController>();
            createdTillRootForTest = true;
        }

        [TearDown]
        public void TearDown()
        {
            if (tillRoot != null)
            {
                for (int i = tillRoot.transform.childCount - 1; i >= 0; i--)
                {
                    Transform child = tillRoot.transform.GetChild(i);
                    if (child != null && child.GetComponent<WorldFarmTile>() != null)
                    {
                        Object.DestroyImmediate(child.gameObject);
                    }
                }
            }

            if (createdTillRootForTest && tillRoot != null)
            {
                Object.DestroyImmediate(tillRoot);
            }

            tillRoot = null;
            tillController = null;
            createdTillRootForTest = false;
        }

        [Test]
        public void BuildSnapshot_RestoreFromSnapshot_PreservesTilledState()
        {
            GameObject go = new GameObject("WorldFarmTile");
            go.transform.SetParent(tillRoot.transform, false);
            go.transform.position = new Vector3(4f, -2f, 0f);
            WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
            tile.Configure(Vector3.one, WorldFarmTileState.Tilled);

            WorldFarmTileSnapshot snap = tile.BuildSnapshot();
            Assert.AreEqual("Tilled", snap.state);
            Assert.AreEqual(4f, snap.worldX, 0.001f);
            Assert.AreEqual(-2f, snap.worldY, 0.001f);

            GameObject restoredGo = new GameObject("WorldFarmTileRestored");
            WorldFarmTile restored = restoredGo.AddComponent<WorldFarmTile>();
            restored.RestoreFromSnapshot(snap);

            Assert.AreEqual(WorldFarmTileState.Tilled, restored.State);
            Assert.AreEqual(4f, restored.transform.position.x, 0.001f);
            Assert.AreEqual(-2f, restored.transform.position.y, 0.001f);

            Object.DestroyImmediate(restoredGo);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SaveBridge_RoundTripsTilledTilesOnMain()
        {
            GameObject go = new GameObject("WorldFarmTile");
            go.transform.SetParent(tillRoot.transform, false);
            go.transform.position = new Vector3(1f, 2f, 0f);
            WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
            tile.Configure(Vector3.one, WorldFarmTileState.Tilled);

            var file = new GameSaveFile();
            WorldFarmTileSaveBridge.PopulateCaptureFields(file);
            Assert.NotNull(file.worldFarmTiles);
            Assert.AreEqual(1, file.worldFarmTiles.Length);

            Object.DestroyImmediate(go);

            WorldFarmTileSaveBridge.ApplyFromSaveFile(file);

            WorldFarmTile[] restored = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            Assert.AreEqual(1, restored.Length);
            Assert.AreEqual(WorldFarmTileState.Tilled, restored[0].State);
            Assert.AreEqual(1, restored[0].transform.position.x, WorldFarmTileRules.CellSize * .51f);
            Assert.AreEqual(2, restored[0].transform.position.y, 0.001f);
        }

        [Test]
        public void StashRuntimeTiles_RestoresAfterSimulatedSceneReturn()
        {
            GameObject go = new GameObject("WorldFarmTile");
            go.transform.SetParent(tillRoot.transform, false);
            go.transform.position = new Vector3(3f, -1f, 0f);
            WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
            tile.Configure(Vector3.one, WorldFarmTileState.Tilled);

            WorldFarmTileSaveBridge.StashRuntimeTilesForSceneReturn();
            Object.DestroyImmediate(go);

            var roundTrip = new GameSaveFile();
            WorldFarmTileSaveBridge.PopulateCaptureFields(roundTrip);
            WorldFarmTileSaveBridge.ApplyFromSaveFile(roundTrip);

            WorldFarmTile[] restored = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            Assert.AreEqual(1, restored.Length);
            Assert.AreEqual(WorldFarmTileState.Tilled, restored[0].State);
            Assert.AreEqual(3f, restored[0].transform.position.x, WorldFarmTileRules.CellSize * .51f);
        }

        [Test]
        public void SaveBridge_EmptySaveClearsRuntimeTiles()
        {
            GameObject go = new GameObject("WorldFarmTile");
            go.transform.SetParent(tillRoot.transform, false);
            WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
            tile.Configure(Vector3.one, WorldFarmTileState.Tilled);

            WorldFarmTileSaveBridge.ApplyFromSaveFile(new GameSaveFile());

            WorldFarmTile[] restored = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            Assert.AreEqual(0, restored.Length);
        }
    }
}
