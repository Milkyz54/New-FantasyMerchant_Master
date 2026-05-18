using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WinterForestSpawnRulesTests
    {
        [Test]
        public void ShouldSpawnToday_WinterDays_1_4_7()
        {
            Assert.IsTrue(WinterForestSpawnRules.ShouldSpawnToday(1));
            Assert.IsFalse(WinterForestSpawnRules.ShouldSpawnToday(2));
            Assert.IsTrue(WinterForestSpawnRules.ShouldSpawnToday(4));
        }

        [Test]
        public void RollSpawnCount_IsBetween3And6()
        {
            for (int i = 0; i < 50; i++)
            {
                int count = WinterForestSpawnRules.RollSpawnCount(i);
                Assert.GreaterOrEqual(count, 3);
                Assert.LessOrEqual(count, 6);
            }
        }

        [Test]
        public void RollSpawnKind_ReturnsExpectedKinds()
        {
            Assert.AreEqual(WinterForestSpawnKind.WinterMushroom, WinterForestSpawnRules.RollSpawnKind(0));
            Assert.AreEqual(WinterForestSpawnKind.Deer, WinterForestSpawnRules.RollSpawnKind(35));
            Assert.AreEqual(WinterForestSpawnKind.CommonFish, WinterForestSpawnRules.RollSpawnKind(50));
            Assert.AreEqual(WinterForestSpawnKind.IceFish, WinterForestSpawnRules.RollSpawnKind(95));
        }

        [Test]
        public void ResolveItemId_MapsKinds()
        {
            Assert.AreEqual(WinterForestSpawnRules.WinterMushroomId,
                WinterForestSpawnRules.ResolveItemId(WinterForestSpawnKind.WinterMushroom));
            Assert.AreEqual(string.Empty, WinterForestSpawnRules.ResolveItemId(WinterForestSpawnKind.Deer));
            Assert.AreEqual(WinterForestSpawnRules.CommonFishId,
                WinterForestSpawnRules.ResolveItemId(WinterForestSpawnKind.CommonFish));
            Assert.AreEqual(WinterForestSpawnRules.IceFishId,
                WinterForestSpawnRules.ResolveItemId(WinterForestSpawnKind.IceFish));
        }

        [Test]
        public void FishSpawnRateMultipliers_MatchDoc()
        {
            Assert.AreEqual(1.5f, WinterForestSpawnRules.CommonFishSpawnRateMultiplier);
            Assert.AreEqual(2f, WinterForestSpawnRules.IceFishSpawnRateMultiplier);
        }

        [Test]
        public void EnsureAtLeastOneDeer_AddsDeerWhenBatchHadNone()
        {
            var batch = new List<WinterForestSpawnEntry>
            {
                new WinterForestSpawnEntry { spawnKind = WinterForestSpawnKind.WinterMushroom },
                new WinterForestSpawnEntry { spawnKind = WinterForestSpawnKind.CommonFish },
                new WinterForestSpawnEntry { spawnKind = WinterForestSpawnKind.IceFish }
            };
            WinterForestSpawnBatchGuarantees.EnsureAtLeastOneDeer(batch, 80, 81);
            bool hasDeer = false;
            for (int i = 0; i < batch.Count; i++)
            {
                if (batch[i].spawnKind == WinterForestSpawnKind.Deer)
                {
                    hasDeer = true;
                }
            }

            Assert.IsTrue(hasDeer);
        }
    }
}
