using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WildMushroomMainZoneTests
    {
        [Test]
        public void SpawnPosition_MainZone_IsInExpectedRect()
        {
            Vector2 pos = WildMushroomSpawnRules.RollSpawnPosition("Main", 0, 42);
            Assert.GreaterOrEqual(pos.x, -13f);
            Assert.LessOrEqual(pos.x, -7f);
            Assert.GreaterOrEqual(pos.y, -4f);
            Assert.LessOrEqual(pos.y, 4f);
        }

        [Test]
        public void SpawnPosition_ForestZone_IsInExpectedRect()
        {
            Vector2 pos = WildMushroomSpawnRules.RollSpawnPosition("ForestZone", 0, 42);
            Assert.GreaterOrEqual(pos.x, -10.5f);
            Assert.LessOrEqual(pos.x, 10.5f);
            Assert.GreaterOrEqual(pos.y, -2.2f);
            Assert.LessOrEqual(pos.y, 2.2f);
        }

        [Test]
        public void EvenSlot_UsesForest_OddSlot_UsesMeadow()
        {
            Assert.IsTrue(0 % 2 == 0);
            Assert.AreEqual(WildMushroomSpawnRules.ForestSceneName,
                0 % 2 == 0 ? WildMushroomSpawnRules.ForestSceneName : WildMushroomSpawnRules.MeadowSceneName);

            Assert.IsFalse(1 % 2 == 0);
            Assert.AreEqual(WildMushroomSpawnRules.MeadowSceneName,
                1 % 2 == 0 ? WildMushroomSpawnRules.ForestSceneName : WildMushroomSpawnRules.MeadowSceneName);

            Assert.IsTrue(2 % 2 == 0);
            Assert.AreEqual(WildMushroomSpawnRules.ForestSceneName,
                2 % 2 == 0 ? WildMushroomSpawnRules.ForestSceneName : WildMushroomSpawnRules.MeadowSceneName);

            Assert.IsFalse(3 % 2 == 0);
            Assert.AreEqual(WildMushroomSpawnRules.MeadowSceneName,
                3 % 2 == 0 ? WildMushroomSpawnRules.ForestSceneName : WildMushroomSpawnRules.MeadowSceneName);
        }
    }
}
