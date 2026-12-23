#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>What the sky and the dungeon floors show on screen.</summary>
    public sealed class WorldLookPlayModeTests
    {
        private Scene before;

        [UnityTest]
        public IEnumerator Weather_ShowsOutdoorsAndStopsAtTheDoor()
        {
            yield return Open("Main");
            var camera = new GameObject("LookCamera").AddComponent<Camera>();
            camera.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 8f;
            camera.transform.position = new Vector3(0f, 0f, -50f);
            SceneManager.MoveGameObjectToScene(camera.gameObject, SceneManager.GetActiveScene());
            var sky = Object.FindFirstObjectByType<WeatherSystem>();
            Assert.IsNotNull(sky);
            WeatherType old = sky.CurrentWeather;
            try
            {
                yield return new WaitForSecondsRealtime(1.1f);
                int Falling(string start) => Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Count(r => r.name == "Drop" && r.enabled && r.sprite && r.sprite.name.StartsWith(start));
                void See(WeatherType weather) { WeatherSystem.DebugForceWeatherGlobally(weather); WorldMood.FrameFor(camera); }

                See(WeatherType.HeavyRain);
                Assert.Greater(Falling("w_rain") + Falling("w_splash"), 100);
                Assert.Greater(Shader.GetGlobalFloat("_WorldWet"), .9f);
                See(WeatherType.Freezing);
                Assert.Greater(Falling("w_flake"), 80);
                Assert.Zero(Falling("w_rain"));
                Assert.Greater(Shader.GetGlobalFloat("_WorldSnow"), .9f);
                Assert.Zero(Shader.GetGlobalFloat("_WorldWet"));
                See(WeatherType.Scorching);
                Assert.Zero(Falling("w_"));
                Assert.Greater(Shader.GetGlobalFloat("_WorldHeat"), .9f);

                // The rooms of the house are built inside this same scene.
                See(WeatherType.HeavyRain);
                Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(new Vector3(0f, 4.4f, 0f)));
                yield return null;
                WorldMood.FrameFor(camera);
                Assert.Zero(Falling("w_"), "It rains in the bedroom");
                Assert.Zero(Shader.GetGlobalFloat("_WorldWet"));
            }
            finally { WeatherSystem.DebugForceWeatherGlobally(old); }
        }

        [UnityTest]
        public IEnumerator DungeonFloors_ChangeTheirLookAndNeverBlockAStep()
        {
            yield return Open("Dungeon");
            DungeonSystem dungeon = DungeonSystem.Instance;
            Assert.IsNotNull(dungeon);
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                dungeon.SetFloor(floor);
                DungeonArenaLayoutBootstrap.EnsureArenaLayout(floor);
                yield return null;
                yield return null;
                var ground = GameObject.Find(DungeonArenaLayoutRules.GroundObjectName).GetComponentInChildren<WorldArtSkin>();
                Assert.AreEqual("t_dungeon_" + floor, ground.Id);
                GameObject[] layers = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.name == "FloorScenery").Select(t => t.gameObject).ToArray();
                Assert.AreEqual(1, layers.Length, "Scenery of an earlier floor stayed behind");
                Assert.Zero(layers[0].GetComponentsInChildren<Collider2D>().Length);
                Assert.Greater(layers[0].GetComponentsInChildren<WorldArtLoop>().Length, 3, "Floor " + floor + " has no lights");
            }
        }

        [UnityTest]
        public IEnumerator Player_LooksLikeTheHeroWhoIsOut()
        {
            yield return Open("Main");
            var roster = HeroUnlockStateSystem.Instance;
            Assert.IsNotNull(roster);
            string old = roster.ActiveHeroId;
            string[] had = roster.CaptureUnlockedHeroIds();
            string[] all = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
            try
            {
                foreach (string hero in all)
                {
                    roster.ApplyUnlockedHeroIds(all, hero);
                    yield return new WaitForSecondsRealtime(.6f);
                    var skin = GameObject.Find("Player").transform.Find(WorldArt.ChildName).GetComponent<WorldArtSkin>();
                    Assert.AreEqual(WorldArtCatalog.Hero(hero), skin.Id);
                    if (hero != "HR000") StringAssert.DoesNotContain("MerchantOwnLook", skin.Picture.sprite.texture.name, hero + " wears the merchant's face");
                }
            }
            finally { roster.ApplyUnlockedHeroIds(had, old); }
        }

        [UnityTest]
        public IEnumerator Defeated_LieDownAndLeaveASoul()
        {
            // A monster: body and soul stay for three seconds, then fade away together.
            var mob = new GameObject("SoulTestMob", typeof(SpriteRenderer));
            WorldArtSkin skin = WorldArt.StandAt(mob, "mob_MS001", new Vector2(40f, 40f));
            Assert.IsNotNull(skin);
            WorldSoul remains = WorldSoul.Leave(mob);
            Object.Destroy(mob);
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual("mob_MS001_down", remains.Body.sprite.name);
            Assert.AreEqual(1f, remains.Body.color.a, .01f);
            Assert.Greater(remains.Soul.color.a, .8f);
            Assert.Greater(remains.Soul.transform.localPosition.y, 1f, "The soul does not rise");
            yield return new WaitForSeconds(WorldSoul.Linger - 1.2f + .5f);
            Assert.That(remains.Body.color.a, Is.InRange(.2f, .8f), "The body does not fade slowly");
            Assert.Less(remains.Soul.color.a, .8f);
            yield return new WaitForSeconds(WorldSoul.FadeSeconds);
            Assert.IsTrue(!remains, "The remains stay for ever");

            // A hero: the soul waits for as long as they lie there.
            var hero = new GameObject("SoulTestHero", typeof(SpriteRenderer));
            WorldArtSkin figure = WorldArt.StandAt(hero, "hero_HR001", new Vector2(44f, 40f));
            bool lying = true;
            WorldSoul soul = WorldSoul.Above(figure, () => lying);
            yield return new WaitForSeconds(WorldSoul.Linger + WorldSoul.FadeSeconds + .5f);
            Assert.IsTrue(soul && soul.Soul.color.a > .8f, "The hero's soul left before they went home");
            lying = false;
            yield return new WaitForSeconds(.5f);
            Assert.IsTrue(!soul, "The soul stays after the hero is home");
            Object.Destroy(hero);
        }

        [UnityTest]
        public IEnumerator NewGameScreen_DressesTheMerchantAndKeepsTheChoice()
        {
            yield return Open("Main");
            const System.Reflection.BindingFlags Hidden = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            System.Type type = typeof(OnboardingCharacterCreateModal);
            var kept = new GameSaveFile();
            var progress = new GameSaveFile();
            OnboardingCharacterCreateSaveBridge.PopulateCaptureFields(kept);
            OnboardingSaveBridge.PopulateCaptureFields(progress);
            type.GetMethod("EnsureInstance", Hidden).Invoke(null, null);
            var screen = Object.FindFirstObjectByType<OnboardingCharacterCreateModal>(FindObjectsInactive.Include);
            try
            {
                type.GetMethod("Present", Hidden).Invoke(screen, null);
                void Press(string button) => screen.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b => b.name == button).onClick.Invoke();
                Press("Body_1");
                Press("Skin_6");
                Press("Hair_Next");
                Press("HairColour_3");
                Press("Shirt_8");
                Press("Trousers_5");
                Press("Extra_Previous");
                screen.GetComponentsInChildren<UnityEngine.UI.InputField>(true)[0].text = "Rosa";
                yield return null;
                yield return null;
                var chosen = new MerchantChoice(6, (OnboardingCharacterCreateSaveBridge.HairIndex + 1) % 10, 3, 8, 5, (OnboardingCharacterCreateSaveBridge.AccessoryIndex + 9) % 10, true);
                Assert.IsTrue(chosen.Equals(MerchantLook.Current), "The figure does not wear what is picked");
                Press("Confirm");
                yield return null;
                yield return null;
                Assert.IsFalse(OnboardingCharacterCreateModal.IsVisible);
                Assert.IsNull(OnboardingCharacterCreateModal.Draft);
                Assert.IsTrue(chosen.Equals(OnboardingCharacterHairColorPlayerOverlayBridge.Saved), "The choice did not reach the save");
                Assert.IsTrue(chosen.Equals(MerchantLook.Current), "The hero in the world looks different");
                Assert.AreEqual("Rosa", OnboardingCharacterCreateSaveBridge.DisplayName);
            }
            finally
            {
                if (screen) Object.Destroy(screen.gameObject);
                OnboardingCharacterCreateSaveBridge.ApplyFromSaveFile(kept);
                OnboardingSaveBridge.ApplyFromSaveFile(progress);
            }
        }

        private IEnumerator Open(string id)
        {
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + id + ".unity", new LoadSceneParameters(LoadSceneMode.Additive));
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(id));
            for (int i = 0; i < 8; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.path.StartsWith("Assets/Scenes/")) yield return SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
#endif
