using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§6.4 batch guarantees — at least one deer per winter spawn round.</summary>
    public static class WinterForestSpawnBatchGuarantees
    {
        public static void EnsureAtLeastOneDeer(List<WinterForestSpawnEntry> batch, int dayIndex, int currentDay)
        {
            if (batch == null || batch.Count == 0)
            {
                return;
            }

            for (int i = 0; i < batch.Count; i++)
            {
                if (batch[i] != null && batch[i].spawnKind == WinterForestSpawnKind.Deer)
                {
                    return;
                }
            }

            int slot = batch.Count - 1;
            Vector2 pos = WinterForestSpawnRules.RollSpawnPosition(WinterForestSpawnKind.Deer, slot + 97, dayIndex);
            batch[slot] = new WinterForestSpawnEntry
            {
                entryId = Guid.NewGuid().ToString("N"),
                spawnKind = WinterForestSpawnKind.Deer,
                itemId = string.Empty,
                sceneName = WinterForestSpawnRules.ForestSceneName,
                worldX = pos.x,
                worldY = pos.y,
                spawnedOnDay = currentDay,
                expiresOnDay = currentDay + WinterForestSpawnRules.TtlDays
            };
        }
    }
}
