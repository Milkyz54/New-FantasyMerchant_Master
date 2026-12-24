#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The small map is there in every zone but not in rooms, and what it shows is where the hero is.</summary>
    public sealed class MiniMapPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Leave()
        {
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheMap"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator Map_FollowsTheHeroThroughEveryZone_AndStaysAwayInRooms()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (var (scene, marks) in new[]
            {
                ("Main", new[] { "map_hero", "map_home", "map_forest", "map_market" }), ("CityIndoor", new[] { "map_hero", "map_home" }), ("ForestZone", new[] { "map_hero", "map_home", "map_dungeon", "map_lake" }),
                ("LakeZone", new[] { "map_hero", "map_forest" }), ("Dungeon", new[] { "map_hero", "map_boss", "map_foe" }), ("ShopInterior_Seed", new string[0]),
            })
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return new WaitForSecondsRealtime(2.5f);
                var map = Object.FindFirstObjectByType<MiniMap>(FindObjectsInactive.Include);
                Assert.IsNotNull(map, scene);
                Assert.AreEqual(marks.Length > 0, map.Shown, scene);
                foreach (string mark in marks) Assert.IsTrue(map.Marks.Contains(mark), $"{scene}: no {mark} among {string.Join(", ", map.Marks.Distinct())}");
                if (scene == "Dungeon")
                {
                    Canvas.ForceUpdateCanvases();
                    Rect board = OnScreen(GameObject.Find("MapBoard")), exit = OnScreen(GameObject.Find("ExitDungeonButton"));
                    Assert.IsFalse(board.Overlaps(exit), $"The exit button {exit} lies on the map {board}");
                }

                if (scene != "ForestZone") continue;

                Rigidbody2D hero = GameObject.FindGameObjectsWithTag("Player").Select(o => o.GetComponent<Rigidbody2D>()).First(b => b);
                Vector2 before = map.HeroOnMap;
                hero.position += Vector2.right * 27f;
                hero.transform.position = hero.position;
                yield return null;
                yield return null;
                Assert.AreEqual(before.x + .25f, map.HeroOnMap.x, .02f, "a quarter of the land is a quarter of the map");
                Assert.AreEqual(before.y, map.HeroOnMap.y, .02f);
            }
        }

        private static Rect OnScreen(GameObject thing)
        {
            var corners = new Vector3[4];
            ((RectTransform)thing.transform).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }
    }
}
#endif
