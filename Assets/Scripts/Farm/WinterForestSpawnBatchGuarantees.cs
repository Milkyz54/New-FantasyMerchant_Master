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
            // Prefer a common fish over a rare catch when the batch needs a deer.
            if (batch[slot]?.spawnKind == WinterForestSpawnKind.IceFish)
            {
                int common = batch.FindLastIndex(e => e != null && e.spawnKind == WinterForestSpawnKind.CommonFish);
                int other = batch.FindLastIndex(e => e != null && e.spawnKind != WinterForestSpawnKind.IceFish);
                if (other >= 0) slot = common >= 0 ? common : other;
            }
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
