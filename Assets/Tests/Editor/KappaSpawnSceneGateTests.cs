using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>EditMode coverage for <see cref="KappaSpawnSceneGate"/> (Forest + HeavyRain + water lookup).</summary>
    public sealed class KappaSpawnSceneGateTests
    {
        [Test]
        public void IsHeavyRainForKappaSpawn_OnlyHeavyRain_ReturnsTrue()
        {
            Assert.IsTrue(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.HeavyRain));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Sunny));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Rainy));
        }

        [Test]
        public void IsForestScene_InvalidScene_ReturnsFalse()
        {
            Scene invalid = default;
            Assert.IsFalse(KappaSpawnSceneGate.IsForestScene(invalid));
        }

        [Test]
        public void IsForestScene_ActiveScene_MatchesForestNavContextNameOnlyWhenLoadedAsForestZone()
        {
            Scene active = SceneManager.GetActiveScene();
            Assert.IsTrue(active.IsValid(), "Expected a valid active scene in EditMode.");

            bool nameMatchesForest = string.Equals(
                active.name,
                ForestNavContext.ForestSceneName,
                System.StringComparison.OrdinalIgnoreCase);

            if (nameMatchesForest)
            {
                Assert.IsTrue(KappaSpawnSceneGate.IsForestScene(active));
            }
            else
            {
                Assert.IsFalse(
                    KappaSpawnSceneGate.IsForestScene(active),
                    "Active EditMode scene is not ForestZone — gate should be false.");
            }
        }

        [Test]
        public void TryFindWaterInScene_FindsExactWaterObjectName()
        {
            GameObject root = new GameObject("KappaGateTest_Root");
            GameObject water = new GameObject("WaterZone");
            water.transform.SetParent(root.transform);
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);

            Scene active = SceneManager.GetActiveScene();
            Assert.IsTrue(
                KappaSpawnSceneGate.TryFindWaterInScene(active, "WaterZone", "Water", out Transform found),
                "Expected WaterZone under test root.");
            Assert.IsNotNull(found);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void TryFindWaterInScene_FindsNameContainsSubstring()
        {
            GameObject root = new GameObject("KappaGateTest_Root2");
            GameObject pond = new GameObject("ForestPondWater");
            pond.transform.SetParent(root.transform);
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(root);

            Scene active = SceneManager.GetActiveScene();
            Assert.IsTrue(
                KappaSpawnSceneGate.TryFindWaterInScene(active, "MissingExactName", "Water", out Transform found),
                "Expected name-contains match on ForestPondWater.");
            Assert.IsNotNull(found);
            Object.DestroyImmediate(root);
        }
    }
}
