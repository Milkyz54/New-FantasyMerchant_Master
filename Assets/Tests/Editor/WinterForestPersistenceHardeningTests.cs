using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WinterForestPersistenceHardeningTests
    {
        [SetUp]
        public void SetUp()
        {
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            PurgeSceneObjects<WinterForestSpawnCoordinator>();
            PurgeSceneObjects<DailyCycleSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            PurgeSceneObjects<WinterForestSpawnCoordinator>();
            PurgeSceneObjects<DailyCycleSystem>();
        }

        [Test]
        public void AddBatch_SkipsDuplicateEntryIds()
        {
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "dup",
                    spawnKind = WinterForestSpawnKind.WinterMushroom,
                    itemId = WinterForestSpawnRules.WinterMushroomId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    spawnedOnDay = 81,
                    expiresOnDay = 84
                }
            });
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "dup",
                    spawnKind = WinterForestSpawnKind.Deer,
                    itemId = string.Empty,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 9f,
                    worldY = 9f,
                    spawnedOnDay = 81,
                    expiresOnDay = 84
                }
            });

            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
            Assert.AreEqual(WinterForestSpawnKind.WinterMushroom, WinterForestWorldState.ActiveEntries[0].spawnKind);
        }

        [Test]
        public void TryRemove_CollectedWinterObject_NotCapturedOnSave()
        {
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "pick-me",
                    spawnKind = WinterForestSpawnKind.IceFish,
                    itemId = WinterForestSpawnRules.IceFishId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    spawnedOnDay = 81,
                    expiresOnDay = 90
                },
                new WinterForestSpawnEntry
                {
                    entryId = "stay",
                    spawnKind = WinterForestSpawnKind.Deer,
                    itemId = string.Empty,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 3f,
                    worldY = 4f,
                    spawnedOnDay = 81,
                    expiresOnDay = 90
                }
            });

            Assert.IsTrue(WinterForestWorldState.TryRemove("pick-me"));
            WinterForestSpawnSnapshot[] snapshots = WinterForestWorldState.CaptureForSave();
            Assert.AreEqual(1, snapshots.Length);
            Assert.AreEqual("stay", snapshots[0].entryId);
        }

        [Test]
        public void SpawnBatchGuard_BlocksDuplicateSpawnSameDay()
        {
            Assert.IsTrue(WinterForestPersistenceBridge.TryBeginSpawnBatch(81));
            WinterForestPersistenceBridge.MarkSpawnBatchComplete(81);
            Assert.IsFalse(WinterForestPersistenceBridge.TryBeginSpawnBatch(81));
            Assert.IsTrue(WinterForestPersistenceBridge.WasSpawnCompletedForDay(81));
        }

        [Test]
        public void SaveRoundTrip_RestoresLastSpawnDay_PreventsCatchUpReroll()
        {
            WinterForestPersistenceBridge.MarkSpawnBatchComplete(81);
            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();
            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(81, captured.winterForestLastSpawnDay);
            Assert.AreEqual(0, captured.winterSpawns.Length);

            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            save.ApplySaveFile(captured);

            Assert.AreEqual(0, WinterForestWorldState.ActiveEntries.Count);
            Assert.IsTrue(WinterForestPersistenceBridge.WasSpawnCompletedForDay(81));

            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void AdvanceDay_OnWinterSpawnDay_DoesNotDuplicateWhenBatchAlreadyMarked()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            EnsureCoordinator();
            WinterForestPersistenceBridge.MarkSpawnBatchComplete(81);
            WinterForestWorldState.AddBatch(new[]
            {
                new WinterForestSpawnEntry
                {
                    entryId = "existing",
                    spawnKind = WinterForestSpawnKind.CommonFish,
                    itemId = WinterForestSpawnRules.CommonFishId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 1f,
                    spawnedOnDay = 81,
                    expiresOnDay = 84
                }
            });

            cycle.ApplyLoadedTotalDaysElapsed(79);
            cycle.AdvanceDay();

            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
            Assert.AreEqual("existing", WinterForestWorldState.ActiveEntries[0].entryId);

            Object.DestroyImmediate(cycle.gameObject);
        }

        [Test]
        public void RestoreFromSave_DedupesSnapshotEntryIds()
        {
            var snapshots = new[]
            {
                new WinterForestSpawnSnapshot
                {
                    entryId = "same",
                    spawnKind = (int)WinterForestSpawnKind.WinterMushroom,
                    itemId = WinterForestSpawnRules.WinterMushroomId,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    expiresOnDay = 90
                },
                new WinterForestSpawnSnapshot
                {
                    entryId = "same",
                    spawnKind = (int)WinterForestSpawnKind.Deer,
                    itemId = string.Empty,
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = 9f,
                    worldY = 9f,
                    expiresOnDay = 90
                }
            };

            WinterForestWorldState.RestoreFromSave(snapshots, currentDay: 81);
            Assert.AreEqual(1, WinterForestWorldState.ActiveEntries.Count);
        }

        private static DailyCycleSystem CreateDailyCycle()
        {
            var go = new GameObject("DailyCycle_WinterPersist");
            var cycle = go.AddComponent<DailyCycleSystem>();
            cycle.Initialize();
            return cycle;
        }

        private static void EnsureCoordinator()
        {
            var winterGo = new GameObject(nameof(WinterForestSpawnCoordinator));
            winterGo.AddComponent<WinterForestSpawnCoordinator>().RefreshDailyCycleBinding();
        }

        private static void PurgeSceneObjects<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }
    }
}
