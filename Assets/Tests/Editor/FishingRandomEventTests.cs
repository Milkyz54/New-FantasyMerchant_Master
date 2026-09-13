using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingRandomEventTests
    {
        private const int Samples = 40000;

        [Test]
        public void RandomEvent_TotalSpecialRate_IsNearFifteenPercent()
        {
            UnityEngine.Random.InitState(606);
            int special = 0;
            for (int i = 0; i < Samples; i++)
            {
                if (FishingRandomEvent.TryRollSpecialMaterial(out _))
                {
                    special++;
                }
            }

            float ratio = special / (float)Samples;
            Assert.GreaterOrEqual(ratio, 0.13f, "special too low: " + ratio);
            Assert.LessOrEqual(ratio, 0.17f, "special too high: " + ratio);
        }

        [Test]
        public void RandomEvent_WhenSpecial_DropsShellOrStarfishInItemDb()
        {
            UnityEngine.Random.InitState(607);
            ItemDatabase.EnsureLoaded();
            for (int i = 0; i < 2000; i++)
            {
                if (!FishingRandomEvent.TryRollSpecialMaterial(out string id))
                {
                    continue;
                }

                Assert.IsTrue(id == FishingRandomEvent.ShellId || id == FishingRandomEvent.StarfishId, id);
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry entry), id);
                Assert.IsNotNull(entry);
            }
        }

        [Test]
        public void RandomEvent_WhenSpecial_ShellRoughlyTwoThirdsOfSpecials()
        {
            UnityEngine.Random.InitState(608);
            int shell = 0;
            int star = 0;
            int target = 12000;
            while (shell + star < target)
            {
                if (FishingRandomEvent.TryRollSpecialMaterial(out string id))
                {
                    if (id == FishingRandomEvent.ShellId)
                    {
                        shell++;
                    }
                    else if (id == FishingRandomEvent.StarfishId)
                    {
                        star++;
                    }
                }
            }

            int total = shell + star;
            float shellShare = shell / (float)total;
            Assert.GreaterOrEqual(shellShare, 0.62f, "shell share low: " + shellShare);
            Assert.LessOrEqual(shellShare, 0.72f, "shell share high: " + shellShare);
        }
    }
}
