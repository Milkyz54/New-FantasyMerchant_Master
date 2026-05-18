using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WildMushroomSaveRoundTripTests
    {
        [SetUp]
        public void SetUp()
        {
            WildMushroomWorldState.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            WildMushroomWorldState.ClearAll();
        }

        [Test]
        public void CaptureForSave_WritesPositionSceneItemIdAndTtl()
        {
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "abc123",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 4.5f,
                    worldY = -2.25f,
                    spawnedOnDay = 10,
                    expiresOnDay = 13
                }
            });

            WildMushroomSpawnSnapshot[] snapshots = WildMushroomWorldState.CaptureForSave();
            Assert.AreEqual(1, snapshots.Length);
            Assert.AreEqual("abc123", snapshots[0].entryId);
            Assert.AreEqual(WildMushroomSpawnRules.BrownMushroomId, snapshots[0].itemId);
            Assert.AreEqual(WildMushroomSpawnRules.ForestSceneName, snapshots[0].sceneName);
            Assert.AreEqual(4.5f, snapshots[0].worldX, 1e-4f);
            Assert.AreEqual(-2.25f, snapshots[0].worldY, 1e-4f);
            Assert.AreEqual(13, snapshots[0].expiresOnDay);
        }

        [Test]
        public void RestoreFromSave_PreservesActiveSpawnsAtSamePositions()
        {
            var snapshots = new[]
            {
                new WildMushroomSpawnSnapshot
                {
                    entryId = "entry-a",
                    itemId = WildMushroomSpawnRules.RedMushroomId,
                    sceneName = WildMushroomSpawnRules.MeadowSceneName,
                    worldX = 12f,
                    worldY = 3f,
                    expiresOnDay = 20
                }
            };

            WildMushroomWorldState.RestoreFromSave(snapshots, currentDay: 18);

            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
            WildMushroomSpawnEntry entry = WildMushroomWorldState.ActiveEntries[0];
            Assert.AreEqual("entry-a", entry.entryId);
            Assert.AreEqual(WildMushroomSpawnRules.RedMushroomId, entry.itemId);
            Assert.AreEqual(WildMushroomSpawnRules.MeadowSceneName, entry.sceneName);
            Assert.AreEqual(12f, entry.worldX, 1e-4f);
            Assert.AreEqual(3f, entry.worldY, 1e-4f);
            Assert.AreEqual(20, entry.expiresOnDay);
        }

        [Test]
        public void RestoreFromSave_SkipsExpiredEntries()
        {
            var snapshots = new[]
            {
                new WildMushroomSpawnSnapshot
                {
                    entryId = "fresh",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    expiresOnDay = 15
                },
                new WildMushroomSpawnSnapshot
                {
                    entryId = "stale",
                    itemId = WildMushroomSpawnRules.GoldenMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 9f,
                    worldY = 9f,
                    expiresOnDay = 10
                }
            };

            WildMushroomWorldState.RestoreFromSave(snapshots, currentDay: 10);

            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
            Assert.AreEqual("fresh", WildMushroomWorldState.ActiveEntries[0].entryId);
        }

        [Test]
        public void SaveSystem_CaptureAndApply_RoundTripsWildMushroomSpawns()
        {
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "persist-1",
                    itemId = WildMushroomSpawnRules.GoldenMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 7f,
                    worldY = 8f,
                    spawnedOnDay = 5,
                    expiresOnDay = 30
                }
            });

            var saveGo = new GameObject("save");
            var save = saveGo.AddComponent<SaveSystem>();

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.IsNotNull(captured.wildMushroomSpawns);
            Assert.AreEqual(1, captured.wildMushroomSpawns.Length);
            Assert.AreEqual("persist-1", captured.wildMushroomSpawns[0].entryId);
            Assert.AreEqual(30, captured.wildMushroomSpawns[0].expiresOnDay);

            WildMushroomWorldState.ClearAll();
            Assert.AreEqual(0, WildMushroomWorldState.ActiveEntries.Count);

            captured.currentDay = 12;
            save.ApplySaveFile(captured);

            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
            Assert.AreEqual(7f, WildMushroomWorldState.ActiveEntries[0].worldX, 1e-4f);
            Assert.AreEqual(8f, WildMushroomWorldState.ActiveEntries[0].worldY, 1e-4f);

            Object.DestroyImmediate(saveGo);
        }
    }
}
