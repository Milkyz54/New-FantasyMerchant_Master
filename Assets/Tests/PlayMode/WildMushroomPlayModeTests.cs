using System.Collections;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public class WildMushroomPlayModeTests
    {
        [UnityTest]
        public IEnumerator Checkpoint55_SpawnSchedule_Day1And4()
        {
            Assert.IsTrue(WildMushroomSpawnRules.ShouldSpawnToday(1));
            Assert.IsTrue(WildMushroomSpawnRules.ShouldSpawnToday(4));
            Assert.IsFalse(WildMushroomSpawnRules.ShouldSpawnToday(2));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint55_Poison_IsBlocked()
        {
            Assert.IsTrue(WildMushroomSpawnRules.IsPoisonous(WildMushroomSpawnRules.PoisonMushroomId));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint55_OnlyRainySeason()
        {
            Assert.IsTrue(WildMushroomSpawnRules.IsRainySeason(SeasonType.Rainy));
            Assert.IsFalse(WildMushroomSpawnRules.IsRainySeason(SeasonType.Winter));
            yield return null;
        }
    }
}
