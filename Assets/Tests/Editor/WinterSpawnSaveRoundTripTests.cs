using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WinterSpawnSaveRoundTripTests
    {
        [SetUp]
        public void SetUp()
        {
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            WildMushroomWorldState.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            WildMushroomWorldState.ClearAll();
        }

        [Test]
        public void CaptureForSave_WritesPositionSceneKindItemIdAndTtl()
        {
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "winter-1",
                    spawnKind = WinterForestSpawnKind.Deer,
                    itemId = string.Empty,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 6f,
                    worldY = -1f,
                    spawnedOnDay = 80,
                    expiresOnDay = 83
                }
            });

            WinterForestSpawnSnapshot[] snapshots = WinterForestWorldState.CaptureForSave();
            Assert.AreEqual(1, snapshots.Length);
            Assert.AreEqual("winter-1", snapshots[0].entryId);
            Assert.AreEqual((int)WinterForestSpawnKind.Deer, snapshots[0].spawnKind);
            Assert.AreEqual(WinterForestSpawnRules.ForestSceneName, snapshots[0].sceneName);
            Assert.AreEqual(6f, snapshots[0].worldX, 1e-4f);
            Assert.AreEqual(-1f, snapshots[0].worldY, 1e-4f);
            Assert.AreEqual(83, snapshots[0].expiresOnDay);
        }

        [Test]
        public void RestoreFromSave_PreservesActiveSpawnsAtSamePositions()
        {
            var snapshots = new[]
            {
                new WinterForestSpawnSnapshot
                {
                    entryId = "fish-1",
                    spawnKind = (int)WinterForestSpawnKind.IceFish,
                    itemId = WinterForestSpawnRules.IceFishId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 15f,
                    worldY = 4f,
                    expiresOnDay = 90
                }
            };

            WinterForestWorldState.RestoreFromSave(snapshots, currentDay: 85);

            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
            WinterForestSpawnEntry entry = WinterForestWorldState.ActiveEntries[0];
            Assert.AreEqual("fish-1", entry.entryId);
            Assert.AreEqual(WinterForestSpawnKind.IceFish, entry.spawnKind);
            Assert.AreEqual(WinterForestSpawnRules.IceFishId, entry.itemId);
            Assert.AreEqual(15f, entry.worldX, 1e-4f);
            Assert.AreEqual(4f, entry.worldY, 1e-4f);
            Assert.AreEqual(90, entry.expiresOnDay);
        }

        [Test]
        public void RestoreFromSave_SkipsExpiredEntries()
        {
            var snapshots = new[]
            {
                new WinterForestSpawnSnapshot
                {
                    entryId = "active",
                    spawnKind = (int)WinterForestSpawnKind.WinterMushroom,
                    itemId = WinterForestSpawnRules.WinterMushroomId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 2f,
                    worldY = 3f,
                    expiresOnDay = 100
                },
                new WinterForestSpawnSnapshot
                {
                    entryId = "expired",
                    spawnKind = (int)WinterForestSpawnKind.Deer,
                    itemId = string.Empty,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 8f,
                    worldY = 8f,
                    expiresOnDay = 50
                }
            };

            WinterForestWorldState.RestoreFromSave(snapshots, currentDay: 50);

            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
            Assert.AreEqual("active", WinterForestWorldState.ActiveEntries[0].entryId);
        }

        [Test]
        public void SaveSystem_CaptureAndApply_RoundTripsWinterSpawns()
        {
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "persist-winter",
                    spawnKind = WinterForestSpawnKind.CommonFish,
                    itemId = WinterForestSpawnRules.CommonFishId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 11f,
                    worldY = 12f,
                    spawnedOnDay = 81,
                    expiresOnDay = 95
                }
            });

            var saveGo = new GameObject("save");
            var save = saveGo.AddComponent<SaveSystem>();

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.IsNotNull(captured.winterSpawns);
            Assert.AreEqual(1, captured.winterSpawns.Length);
            Assert.AreEqual("persist-winter", captured.winterSpawns[0].entryId);
            Assert.AreEqual((int)WinterForestSpawnKind.CommonFish, captured.winterSpawns[0].spawnKind);

            WinterForestWorldState.ClearAll();
            Assert.AreEqual(0, WinterForestWorldState.ActiveEntries.Count);

            captured.currentDay = 82;
            save.ApplySaveFile(captured);

            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
            Assert.AreEqual(11f, WinterForestWorldState.ActiveEntries[0].worldX, 1e-4f);
            Assert.AreEqual(WinterForestSpawnKind.CommonFish, WinterForestWorldState.ActiveEntries[0].spawnKind);

            Object.DestroyImmediate(saveGo);
        }
    }
}
