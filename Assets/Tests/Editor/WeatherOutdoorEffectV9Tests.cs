using System;
using FantasyMerchant.Environment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 C07 / §20.6 — weather reaches walking speed and outdoor stamina, nothing else.</summary>
    public class WeatherOutdoorEffectV9Tests
    {
        private static readonly (WeatherType weather, float speed, float stamina)[] PlanTable =
        {
            (WeatherType.Sunny, 1.00f, 1.00f),
            (WeatherType.Cloudy, 1.00f, 1.00f),
            (WeatherType.Brisk, 1.00f, 1.00f),
            (WeatherType.Foggy, 1.00f, 1.00f),
            (WeatherType.Drizzle, 0.97f, 1.00f),
            (WeatherType.Rainy, 0.97f, 1.00f),
            (WeatherType.SteadyRain, 0.97f, 1.00f),
            (WeatherType.Scorching, 0.95f, 1.20f),
            (WeatherType.HeavyRain, 0.92f, 1.10f),
            (WeatherType.Freezing, 0.90f, 1.15f),
            (WeatherType.Storm, 0.85f, 1.20f),
        };

        [Test]
        public void SpeedAndStamina_MatchPlan206_Outdoors()
        {
            foreach ((WeatherType weather, float speed, float stamina) row in PlanTable)
            {
                Assert.AreEqual(row.speed, WeatherMovementSpeedRules.ResolveSpeedMultiplier(row.weather, true), 0.0001f,
                    $"speed for {row.weather}");
                Assert.AreEqual(row.stamina, WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(row.weather, true), 0.0001f,
                    $"stamina for {row.weather}");
            }
        }

        [Test]
        public void PlanTable_CoversEveryWeatherType()
        {
            // A new WeatherType must be given a row on purpose, not fall through to the neutral default.
            Assert.AreEqual(Enum.GetValues(typeof(WeatherType)).Length, PlanTable.Length);
        }

        [Test]
        public void Sheltered_IsAlwaysNeutral()
        {
            foreach (WeatherType weather in Enum.GetValues(typeof(WeatherType)))
            {
                Assert.AreEqual(1f, WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather, false), 0.0001f);
                Assert.AreEqual(1f, WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(weather, false), 0.0001f);
            }
        }

        [Test]
        public void Weather_NeverSpeedsUpAndNeverMakesWorkCheaper()
        {
            foreach (WeatherType weather in Enum.GetValues(typeof(WeatherType)))
            {
                Assert.LessOrEqual(WeatherMovementSpeedRules.ResolveSpeedMultiplier(weather, true), 1f);
                Assert.GreaterOrEqual(WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(weather, true), 1f);
            }
        }

        [Test]
        public void OpenSkyScenes_AreOutdoor()
        {
            Assert.IsTrue(WeatherOutdoorScopeRules.IsOutdoor("Main", false));
            Assert.IsTrue(WeatherOutdoorScopeRules.IsOutdoor("ForestZone", false));
            Assert.IsTrue(WeatherOutdoorScopeRules.IsOutdoor("LakeZone", false));
            Assert.IsTrue(WeatherOutdoorScopeRules.IsOutdoor("main", false), "scene names compare case-insensitively");
        }

        [Test]
        public void ShelteredScenes_AreNotOutdoor()
        {
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("CityIndoor", false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("Barn", false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("Dungeon", false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("ShopInterior_Seed", false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("ShopInterior_ApeLoan", false));
        }

        [Test]
        public void InsideTheHouse_IsNotOutdoor_EvenThoughTheSceneIsStillMain()
        {
            // Entering the house builds HouseInterior_Runtime without changing the active scene, so a
            // scene-name check on its own would rain on the hero indoors.
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("Main", true));
            Assert.IsTrue(WeatherOutdoorScopeRules.IsOutdoor("Main", false));
        }

        [Test]
        public void UnknownOrEmptyScene_IsNotOutdoor()
        {
            // Synthetic PlayMode scenes have no name worth matching; they must stay at x1.
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor(null, false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor(string.Empty, false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("   ", false));
            Assert.IsFalse(WeatherOutdoorScopeRules.IsOutdoor("SomeFutureScene", false));
        }

        [Test]
        public void NoWeatherSystemInScene_LeavesSpeedAndStaminaUntouched()
        {
            // EditMode has no WeatherSystem, which is exactly the state every farm and movement test
            // runs in: the bridge must hand back 1.0 rather than guessing a weather.
            Assert.AreEqual(1f, WeatherOutdoorEffectBridge.GetSpeedMultiplier(), 0.0001f);
            Assert.AreEqual(1f, WeatherOutdoorEffectBridge.GetStaminaMultiplier(), 0.0001f);
        }
    }
}
