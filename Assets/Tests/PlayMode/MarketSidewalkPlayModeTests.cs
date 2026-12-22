#if UNITY_EDITOR
using FantasyMerchant.UI;
using System.Collections;
using FantasyMerchant.Ambient;
using NUnit.Framework;
using FantasyMerchant.Environment;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class MarketSidewalkPlayModeTests
    {
        [UnityTest]
        public IEnumerator CityIndoor_ResidentsWalkOnVisiblePavement()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            Transform crowd = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            Assert.Greater(crowd.childCount, 0);
            var starts = new Vector3[crowd.childCount];
            for (int i = 0; i < starts.Length; i++)
                starts[i] = crowd.GetChild(i).position;

            bool moved = false;
            for (int frame = 0; frame < 60; frame++)
            {
                yield return null;
                for (int i = 0; i < starts.Length; i++)
                {
                    Vector3 point = crowd.GetChild(i).position;
                    Bounds road = GameObject.Find($"MarketSidewalk_{i % 3}").GetComponent<SpriteRenderer>().bounds;
                    Assert.IsTrue(road.Contains(point), $"Pedestrian {i} at {point} outside {road}");
                    moved |= (starts[i] - point).sqrMagnitude > 0.000001f;
                }
            }
            Assert.IsTrue(moved);
        }

        [UnityTest]
        public IEnumerator VisibleResident_SpeaksThaiAndStopsWhenWeatherChanges()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            var crowd = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            var host = new GameObject("MarketTest");
            SceneManager.MoveGameObjectToScene(host, crowd.gameObject.scene);
            var weather = FantasyMerchant.Farm.DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance)
                ?? host.AddComponent<WeatherSystem>();
            var oldSky = weather.CurrentWeather;
            weather.RestoreSavedWeather(WeatherType.Freezing);
            host.AddComponent<SeasonSystem>().Initialize(81);
            var backdrop = Object.FindFirstObjectByType<OnboardingEntryWorldBackdropBridge>();
            bool restoreBackdrop = backdrop && backdrop.enabled;
            Camera cam = host.AddComponent<Camera>();
            host.tag = "MainCamera";
            var original = Camera.main;
            bool restoreCamera = original && original != cam;
            try
            {
                if (restoreBackdrop) backdrop.enabled = false;
                if (restoreCamera) original.enabled = false;
                cam.orthographic = true;
                cam.orthographicSize = 8;
                cam.transform.position = crowd.GetChild(0).position + Vector3.back * 10;
                if (WelcomeModal.IsVisible) WelcomeModal.Hide();
                if (OnboardingTitleScreenModal.IsVisible) OnboardingTitleScreenModal.Hide();
                yield return new WaitForSeconds(4.5f);
                var line = GameObject.Find("ResidentLine");
                Assert.IsNotNull(line, $"camera={cam.transform.position}, first={crowd.GetChild(0).position}, blocked={FantasyMerchant.UI.InteractionHintSuppressRules.ShouldSuppressHintsRuntime()}, hero={FantasyMerchant.UI.HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble}, sky={weather.CurrentWeather}");
                Text label = line.GetComponent<Text>();
                Assert.IsTrue(label.font.HasCharacter('ก'), label.font.name);
                Assert.IsFalse(label.raycastTarget);
                Assert.IsTrue(label.cachedTextGenerator.vertexCount > 4);
                StringAssert.IsMatch("หนาว|กองไฟ|เตาผิง|ซุป", label.text);
                weather.RestoreSavedWeather(WeatherType.Scorching);
                yield return null;
                yield return null;
                Assert.IsFalse(line.activeSelf);
            }
            finally
            {
                if (weather) weather.RestoreSavedWeather(oldSky);
                if (restoreCamera && original) original.enabled = true;
                if (restoreBackdrop && backdrop) backdrop.enabled = true;
            }
        }

        [UnityTearDown]
        public IEnumerator UnloadMarket()
        {
            Scene scene = SceneManager.GetSceneByName("CityIndoor");
            if (scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
