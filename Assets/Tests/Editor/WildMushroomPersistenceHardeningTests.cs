using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WildMushroomPersistenceHardeningTests
    {
        [SetUp]
        public void SetUp()
        {
            WildMushroomWorldState.ClearAll();
            WildMushroomPersistenceBridge.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            WildMushroomWorldState.ClearAll();
            WildMushroomPersistenceBridge.ResetForTests();
        }

        [Test]
        public void AddBatch_SkipsDuplicateEntryIds()
        {
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "dup",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    spawnedOnDay = 41,
                    expiresOnDay = 44
                }
            });
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "dup",
                    itemId = WildMushroomSpawnRules.RedMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 9f,
                    worldY = 9f,
                    spawnedOnDay = 41,
                    expiresOnDay = 44
                }
            });

            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
            Assert.AreEqual(WildMushroomSpawnRules.BrownMushroomId, WildMushroomWorldState.ActiveEntries[0].itemId);
        }

        [Test]
        public void TryRemove_CollectedMushroom_NotCapturedOnSave()
        {
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "pick-me",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    spawnedOnDay = 41,
                    expiresOnDay = 50
                },
                new WildMushroomSpawnEntry
                {
                    entryId = "stay",
                    itemId = WildMushroomSpawnRules.RedMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 3f,
                    worldY = 4f,
                    spawnedOnDay = 41,
                    expiresOnDay = 50
                }
            });

            Assert.IsTrue(WildMushroomWorldState.TryRemove("pick-me"));
            WildMushroomSpawnSnapshot[] snapshots = WildMushroomWorldState.CaptureForSave();
            Assert.AreEqual(1, snapshots.Length);
            Assert.AreEqual("stay", snapshots[0].entryId);
        }

        [Test]
        public void SpawnBatchGuard_BlocksDuplicateSpawnSameDay()
        {
            Assert.IsTrue(WildMushroomPersistenceBridge.TryBeginSpawnBatch(41));
            WildMushroomPersistenceBridge.MarkSpawnBatchComplete(41);
            Assert.IsFalse(WildMushroomPersistenceBridge.TryBeginSpawnBatch(41));
            Assert.IsTrue(WildMushroomPersistenceBridge.WasSpawnCompletedForDay(41));
        }

        [Test]
        public void SaveRoundTrip_RestoresLastSpawnDay_PreventsCatchUpReroll()
        {
            WildMushroomPersistenceBridge.MarkSpawnBatchComplete(41);
            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();
            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(41, captured.wildMushroomLastSpawnDay);
            Assert.AreEqual(0, captured.wildMushroomSpawns.Length);

            WildMushroomWorldState.ClearAll();
            WildMushroomPersistenceBridge.ResetForTests();
            save.ApplySaveFile(captured);

            Assert.AreEqual(0, WildMushroomWorldState.ActiveEntries.Count);
            Assert.IsTrue(WildMushroomPersistenceBridge.WasSpawnCompletedForDay(41));

            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void AdvanceDay_OnRainySpawnDay_DoesNotDuplicateWhenBatchAlreadyMarked()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            EnsureCoordinator();
            WildMushroomPersistenceBridge.MarkSpawnBatchComplete(41);
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "existing",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 1f,
                    spawnedOnDay = 41,
                    expiresOnDay = 44
                }
            });

            cycle.ApplyLoadedTotalDaysElapsed(39);
            cycle.AdvanceDay();

            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
            Assert.AreEqual("existing", WildMushroomWorldState.ActiveEntries[0].entryId);

            Object.DestroyImmediate(cycle.gameObject);
        }

        [Test]
        public void RestoreFromSave_DedupesSnapshotEntryIds()
        {
            var snapshots = new[]
            {
                new WildMushroomSpawnSnapshot
                {
                    entryId = "same",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    expiresOnDay = 50
                },
                new WildMushroomSpawnSnapshot
                {
                    entryId = "same",
                    itemId = WildMushroomSpawnRules.RedMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 9f,
                    worldY = 9f,
                    expiresOnDay = 50
                }
            };

            WildMushroomWorldState.RestoreFromSave(snapshots, currentDay: 41);
            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);
        }

        private static DailyCycleSystem CreateDailyCycle()
        {
            var go = new GameObject("DailyCycle_MushroomPersist");
            var cycle = go.AddComponent<DailyCycleSystem>();
            cycle.Initialize();
            return cycle;
        }

        private static void EnsureCoordinator()
        {
            var wildGo = new GameObject(nameof(WildMushroomSpawnCoordinator));
            wildGo.AddComponent<WildMushroomSpawnCoordinator>().RefreshDailyCycleBinding();
        }
    }
}
