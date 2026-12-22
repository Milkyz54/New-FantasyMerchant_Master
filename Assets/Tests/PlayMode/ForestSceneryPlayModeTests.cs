#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public class ForestSceneryPlayModeTests
    {
        [UnityTest]
        public IEnumerator ForestZone_VisitorsMoveAndSceneryLeavesGatesClear()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/ForestZone.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            var root = GameObject.Find("ForestRoot").transform;
            var layer = root.Find("ForestScenery");
            Assert.IsNotNull(layer);
            Assert.IsNotNull(layer.Find("Falls"));
            Assert.IsNotNull(layer.Find("Brook"));
            Assert.IsNotNull(layer.Find("MossRock"));
            Assert.AreEqual(0, layer.GetComponentsInChildren<Collider2D>().Length);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestExitLocalPosition, root.Find("ForestExitPortal").localPosition);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, root.Find("DungeonGate").localPosition);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.WaterZoneLocalPosition, root.Find("WaterZone").localPosition);
            var starts = new Dictionary<Transform, Vector3>();
            foreach (Transform child in layer)
            {
                if (child.name == "WildRabbit" || child.name == "Songbird" || child.name == "RedSquirrel")
                    starts.Add(child, child.localPosition);
            }
            Assert.That(starts.Count, Is.InRange(3, 6));
            Assert.IsNotNull(layer.Find("WildRabbit"));
            Assert.IsNotNull(layer.Find("Songbird"));
            Assert.IsNotNull(layer.Find("RedSquirrel"));
            var moved = new HashSet<Transform>();
            float old = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = .1f;
                for (int frame = 0; frame < 100; frame++)
                {
                    yield return null;
                    foreach (var pair in starts)
                    {
                        Vector3 p = pair.Key.localPosition;
                        Assert.Less(Mathf.Abs(p.x), 36);
                        Assert.Less(Mathf.Abs(p.y), 11);
                        if ((p - pair.Value).sqrMagnitude > .0001f) moved.Add(pair.Key);
                    }
                }
                Assert.AreEqual(starts.Count, moved.Count);
            }
            finally { Time.captureDeltaTime = old; }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var scene = SceneManager.GetSceneByName("ForestZone");
            if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
