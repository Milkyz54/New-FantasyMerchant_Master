using System.Reflection;
using FantasyMerchant.Environment;
using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingDayNightTests
    {
        private const int Samples = 30000;

        private static bool IsDragon(string id)
        {
            return id == "fish_dragon";
        }

        private static void SetFishingDayNight(FishingSystem fishing, DayNightSystem dns)
        {
            FieldInfo field = typeof(FishingSystem).GetField(
                "dayNight",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "dayNight field");
            field.SetValue(fishing, dns);
        }

        [Test]
        public void LegendaryRate_Day_DragonNearOnePointFivePercent()
        {
            UnityEngine.Random.InitState(505);
            var host = new GameObject("clock_day");
            var fishGo = new GameObject("fishing_day");
            try
            {
                GameClock clock = host.AddComponent<GameClock>();
                host.AddComponent<DayNightSystem>();
                clock.SetTime(12, 0);
                FishingSystem fishing = fishGo.AddComponent<FishingSystem>();
                SetFishingDayNight(fishing, host.GetComponent<DayNightSystem>());

                int dragon = 0;
                for (int i = 0; i < Samples; i++)
                {
                    if (IsDragon(fishing.RollFishItemId()))
                    {
                        dragon++;
                    }
                }

                float ratio = dragon / (float)Samples;
                Assert.GreaterOrEqual(ratio, 0.012f, "dragon day too low: " + ratio);
                Assert.LessOrEqual(ratio, 0.019f, "dragon day too high: " + ratio);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fishGo);
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void LegendaryRate_Night_DragonNearSixPointFivePercent()
        {
            UnityEngine.Random.InitState(506);
            var host = new GameObject("clock_night");
            var fishGo = new GameObject("fishing_night");
            try
            {
                GameClock clock = host.AddComponent<GameClock>();
                host.AddComponent<DayNightSystem>();
                clock.SetTime(22, 0);
                FishingSystem fishing = fishGo.AddComponent<FishingSystem>();
                SetFishingDayNight(fishing, host.GetComponent<DayNightSystem>());

                int dragon = 0;
                for (int i = 0; i < Samples; i++)
                {
                    if (IsDragon(fishing.RollFishItemId()))
                    {
                        dragon++;
                    }
                }

                float ratio = dragon / (float)Samples;
                Assert.GreaterOrEqual(ratio, 0.058f, "dragon night too low: " + ratio);
                Assert.LessOrEqual(ratio, 0.073f, "dragon night too high: " + ratio);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fishGo);
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void DayNightSystem_Null_DoesNotThrowAndRolls()
        {
            UnityEngine.Random.InitState(507);
            var fishGo = new GameObject("fishing_no_dns");
            try
            {
                FishingSystem fishing = fishGo.AddComponent<FishingSystem>();
                for (int i = 0; i < 200; i++)
                {
                    string id = fishing.RollFishItemId();
                    Assert.IsFalse(string.IsNullOrEmpty(id));
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fishGo);
            }
        }
    }
}
