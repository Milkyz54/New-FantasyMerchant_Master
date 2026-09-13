using FantasyMerchant.Environment;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class KappaSpawnForestResolveRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate = false;
        }

        [Test]
        public void MidnightSpawn_RequiresHeavyRain()
        {
            Assert.IsFalse(KappaSpawnForestResolveRules.CanAttemptMidnightSpawn(WeatherType.Sunny));
            Assert.IsFalse(KappaSpawnForestResolveRules.CanAttemptMidnightSpawn(WeatherType.Rainy));
            Assert.IsTrue(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.HeavyRain));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Sunny));
        }

        [Test]
        public void MidnightSpawn_WithoutForestScene_ReturnsFalse()
        {
            Scene active = SceneManager.GetActiveScene();
            Assume.That(
                !KappaSpawnSceneGate.IsForestScene(active),
                "Skip when EditMode active scene is ForestZone.");

            Assert.IsFalse(KappaSpawnForestResolveRules.CanAttemptMidnightSpawn(WeatherType.HeavyRain));
        }

        [Test]
        public void PickForestPlaceholder_IgnoresMainScenePlaceholder()
        {
            var mainGo = new GameObject(KappaSpawnForestResolveRules.DefaultPlaceholderName);
            var forestGo = new GameObject(KappaSpawnForestResolveRules.DefaultPlaceholderName);

            try
            {
                mainGo.AddComponent<KappaNpc>();
                forestGo.AddComponent<KappaNpc>();

                KappaNpc[] all = Object.FindObjectsByType<KappaNpc>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                bool picked = KappaSpawnForestResolveRules.TryPickForestPlaceholder(
                    all,
                    KappaSpawnForestResolveRules.DefaultPlaceholderName,
                    out KappaNpc result);

                if (KappaSpawnSceneGate.IsForestScene(SceneManager.GetActiveScene()))
                {
                    Assert.IsTrue(picked);
                    Assert.IsNotNull(result);
                }
                else
                {
                    Assert.IsFalse(picked);
                    Assert.IsNull(result);
                }
            }
            finally
            {
                Object.DestroyImmediate(mainGo);
                Object.DestroyImmediate(forestGo);
            }
        }
    }
}
