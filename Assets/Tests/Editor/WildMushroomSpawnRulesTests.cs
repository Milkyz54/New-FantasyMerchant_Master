using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class WildMushroomSpawnRulesTests
    {
        [Test]
        public void ShouldSpawnToday_RainyDays_1_4_7()
        {
            Assert.IsTrue(WildMushroomSpawnRules.ShouldSpawnToday(1));
            Assert.IsFalse(WildMushroomSpawnRules.ShouldSpawnToday(2));
            Assert.IsFalse(WildMushroomSpawnRules.ShouldSpawnToday(3));
            Assert.IsTrue(WildMushroomSpawnRules.ShouldSpawnToday(4));
            Assert.IsTrue(WildMushroomSpawnRules.ShouldSpawnToday(7));
        }

        [Test]
        public void RollSpawnCount_IsBetween3And6()
        {
            for (int i = 0; i < 100; i++)
            {
                int count = WildMushroomSpawnRules.RollSpawnCount(i);
                Assert.GreaterOrEqual(count, 3);
                Assert.LessOrEqual(count, 6);
            }
        }

        [Test]
        public void RollMushroomItemId_ReturnsKnownIds()
        {
            Assert.AreEqual(WildMushroomSpawnRules.BrownMushroomId, WildMushroomSpawnRules.RollMushroomItemId(0));
            Assert.AreEqual(WildMushroomSpawnRules.RedMushroomId, WildMushroomSpawnRules.RollMushroomItemId(60));
            Assert.AreEqual(WildMushroomSpawnRules.PoisonMushroomId, WildMushroomSpawnRules.RollMushroomItemId(90));
            Assert.AreEqual(WildMushroomSpawnRules.GoldenMushroomId, WildMushroomSpawnRules.RollMushroomItemId(99));
        }

        [Test]
        public void PoisonousMushroom_CannotPickup()
        {
            Assert.IsTrue(WildMushroomSpawnRules.IsPoisonous(WildMushroomSpawnRules.PoisonMushroomId));
            Assert.IsFalse(WildMushroomSpawnRules.IsValidPickup(WildMushroomSpawnRules.PoisonMushroomId));
            Assert.IsTrue(WildMushroomSpawnRules.IsValidPickup(WildMushroomSpawnRules.BrownMushroomId));
        }

        [Test]
        public void Entry_ExpiresAfterTtl()
        {
            var entry = new WildMushroomSpawnEntry
            {
                spawnedOnDay = 10,
                expiresOnDay = 13
            };
            Assert.IsFalse(entry.IsExpired(12));
            Assert.IsTrue(entry.IsExpired(13));
        }
    }
}
