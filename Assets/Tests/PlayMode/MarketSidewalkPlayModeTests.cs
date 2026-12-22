#if UNITY_EDITOR
using System.Collections;
using FantasyMerchant.Ambient;
using NUnit.Framework;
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
