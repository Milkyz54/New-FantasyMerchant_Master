using System;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    [Serializable]
    public sealed class WinterForestSpawnEntry
    {
        public string entryId;
        public WinterForestSpawnKind spawnKind;
        public string itemId;
        public string sceneName;
        public float worldX;
        public float worldY;
        public int spawnedOnDay;
        public int expiresOnDay;

        public bool IsExpired(int currentDay) => currentDay >= expiresOnDay;

        public Vector2 Position => new Vector2(worldX, worldY);
    }
}
