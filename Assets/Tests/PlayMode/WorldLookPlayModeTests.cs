#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Map;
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
        public IEnumerator Weather_LeavingAResumedHouseStaysOutdoorsAfterLateRestore()
        {
            yield return Open("Main");
            var house = HouseInteriorManager.Instance;
            Assert.IsNotNull(house);
            if (house.IsInsideHouse) house.ExitHouse();
            Vector3 door = HomeYardLayoutRules.Spots["House"].Use;
            Assert.IsTrue(house.TryEnterHouseFromDoor(door));
            Assert.IsTrue(house.TryGetInteriorSpawnWorldPosition(out var room));
            house.ExitHouse();
            yield return null;
            PlayerPositionGameSaveWireBridge.ApplyFromSaveFile(new GameSaveFile
            {
                playerSceneName = "Main", playerInsideProceduralHouse = true,
                playerWorldX = room.x, playerWorldY = room.y,
                playerMainReturnX = door.x, playerMainReturnY = door.y
            });
            Assert.IsTrue(house.IsInsideHouse, "The indoor save was not restored.");
            house.ExitHouse();
            Assert.IsFalse(house.IsInsideHouse);
            // The deferred position restore runs 45 frames after loading.
            for (int i = 0; i < 60; i++) yield return null;
            Assert.IsFalse(house.IsInsideHouse, "Leaving before the deferred restore sent the player back inside.");
            Assert.IsTrue(HouseInteriorStaleStateRules.IsOnMainWorldPlane(HouseInteriorActivePlayerResolver.Resolve().transform.position));
        }

        [UnityTest]
        public IEnumerator Weather_ArtFollowsTheCalendarWhenTwoWeatherSourcesRemainAlive()
        {
            yield return Open("Main");
            var cycle = DailyCycleSystem.Instance;
            var house = HouseInteriorManager.Instance;
            if (house.IsInsideHouse) house.ExitHouse();
            var source = typeof(DailyCycleSystem).GetField("weatherSystem",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.IsNotNull(source);
            var original = (WeatherSystem)source.GetValue(cycle);
            Assert.IsNotNull(original);
            var old = original.CurrentWeather;
            int oldDay = cycle.TotalDaysElapsed;
            float oldScale = Time.timeScale;
            var test = new GameObject("WeatherSourceTest");
            var view = new Rect(-4f, -3f, 8f, 6f);
            var art = test.AddComponent<WorldWeather>();
            try
            {
                Time.timeScale = 1f;
                cycle.ApplyLoadedTotalDaysElapsed(HeroSpeechBubbleHeavyRainBridge.LastSpokenDayIndex == 40 ? 41 : 40);
                original.RestoreSavedWeather(WeatherType.Sunny);
                if (!Object.FindFirstObjectByType<HeroSpeechBubbleHeavyRainBridge>())
                    test.AddComponent<HeroSpeechBubbleHeavyRainBridge>();
                art.Step(view, true, 1f, true);
                yield return new WaitForSeconds(.6f);
                Assert.Zero(art.Now.rain);
                Assert.AreEqual(1f, WeatherOutdoorEffectBridge.GetSpeedMultiplier());
                // Switch only the calendar. The previous scene's sunny source is still alive.
                var active = test.AddComponent<WeatherSystem>();
                active.RestoreSavedWeather(WeatherType.SteadyRain);
                source.SetValue(cycle, active);
                Assert.AreSame(active, DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle));
                yield return new WaitForSecondsRealtime(1.1f);
                art.Step(view, true, 1f, true);
                Assert.AreEqual(WorldWeather.Of(SkyKind.Rain).rain, art.Now.rain, .001f);
                var veil = test.transform.Find("WeatherVisibility").GetComponent<SpriteRenderer>();
                Assert.IsTrue(veil.enabled);
                float rainOpacity = veil.color.a;
                Assert.Greater(rainOpacity, 0f);
                active.RestoreSavedWeather(WeatherType.Foggy);
                art.Step(view, true, 1f, true);
                Assert.Greater(veil.color.a, 0f);
                art.Step(view, false, 1f, true);
                Assert.IsFalse(veil.enabled);
                active.RestoreSavedWeather(WeatherType.SteadyRain);
                float rainSpeed = WeatherOutdoorEffectBridge.GetSpeedMultiplier();
                active.RestoreSavedWeather(WeatherType.HeavyRain);
                yield return new WaitForSeconds(HeroSpeechHeavyRainRules.SettleSeconds + 1f);
                Assert.AreEqual(cycle.TotalDaysElapsed, HeroSpeechBubbleHeavyRainBridge.LastSpokenDayIndex,
                    $"Heavy rain went unnoticed. Before it, steady rain gave speed {rainSpeed}.");
                Assert.AreEqual(.97f, rainSpeed, .001f);
                Assert.AreEqual(.92f, WeatherOutdoorEffectBridge.GetSpeedMultiplier(), .001f);
                Assert.AreEqual(1.10f, WeatherOutdoorEffectBridge.GetStaminaMultiplier(), .001f);
            }
            finally
            {
                Time.timeScale = oldScale;
                source.SetValue(cycle, original);
                cycle.ApplyLoadedTotalDaysElapsed(oldDay);
                original.RestoreSavedWeather(old);
                art.Step(view, false, 1f, true);
                Object.Destroy(test);
            }
        }

        [UnityTest]
        public IEnumerator Weather_ShowsOutdoorsAndStopsAtTheDoor()
        {
            yield return Open("Main");
            var house = HouseInteriorManager.Instance;
            Assert.IsNotNull(house);
            // Allow the deferred save restore to finish before choosing the outdoor test location.
            for (int i = 0; i < 50; i++) yield return null;
            if (house.IsInsideHouse) house.ExitHouse();
            Assert.IsFalse(house.IsInsideHouse);
            var camera = new GameObject("LookCamera").AddComponent<Camera>();
            camera.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 8f;
            camera.transform.position = new Vector3(0f, 0f, -50f);
            SceneManager.MoveGameObjectToScene(camera.gameObject, SceneManager.GetActiveScene());
            var cycle = DailyCycleSystem.Instance;
            Assert.IsNotNull(cycle);
            int oldDay = cycle.TotalDaysElapsed;
            var sky = DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle);
            Assert.IsNotNull(sky);
            WeatherType old = sky.CurrentWeather;
            try
            {
                yield return new WaitForSecondsRealtime(1.1f);
                Assert.IsFalse(house.IsInsideHouse);
                int Falling(string start) => Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Count(r => r.name == "Drop" && r.enabled && r.sprite && r.sprite.name.StartsWith(start));
                // Drive only the same weather the HUD and TV read. A second WeatherSystem may exist.
                void See(int elapsed, WeatherType weather, SkyKind expected)
                {
                    cycle.ApplyLoadedTotalDaysElapsed(elapsed);
                    sky.RestoreSavedWeather(weather);
                    Assert.AreEqual(expected, WeatherSkyRules.Today(sky));
                    WorldMood.FrameFor(camera);
                }

                See(40, WeatherType.HeavyRain, SkyKind.HeavyRain);
                Assert.Greater(Falling("w_rain") + Falling("w_splash"), 100);
                Assert.Greater(Shader.GetGlobalFloat("_WorldWet"), .9f);
                See(43, WeatherType.HeavyRain, SkyKind.Storm);
                Assert.AreEqual(210, Falling("w_rain") + Falling("w_splash"));
                Assert.Greater(Shader.GetGlobalFloat("_WorldWind"), .6f);
                // Cold, light snow and heavy snow are different days of the same weather family.
                See(80, WeatherType.Freezing, SkyKind.Cold);
                Assert.AreEqual(25, Falling("w_flake"));
                Assert.AreEqual(.88f, Shader.GetGlobalFloat("_WorldSnow"), .001f);
                See(83, WeatherType.Freezing, SkyKind.LightSnow);
                Assert.AreEqual(115, Falling("w_flake"));
                Assert.AreEqual(.94f, Shader.GetGlobalFloat("_WorldSnow"), .001f);
                See(82, WeatherType.Freezing, SkyKind.HeavySnow);
                Assert.AreEqual(360, Falling("w_flake"));
                Assert.Greater(Falling("w_flake"), 80);
                Assert.Zero(Falling("w_rain"));
                Assert.Greater(Shader.GetGlobalFloat("_WorldSnow"), .9f);
                Assert.Zero(Shader.GetGlobalFloat("_WorldWet"));
                See(0, WeatherType.Scorching, SkyKind.Hot);
                Assert.Zero(Falling("w_"));
                Assert.Greater(Shader.GetGlobalFloat("_WorldHeat"), .9f);

                // The rooms of the house are built inside this same scene.
                See(40, WeatherType.HeavyRain, SkyKind.HeavyRain);
                Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(new Vector3(0f, 4.4f, 0f)));
                yield return null;
                WorldMood.FrameFor(camera);
                Assert.Zero(Falling("w_"), "It rains in the bedroom");
                Assert.Zero(Shader.GetGlobalFloat("_WorldWet"));
            }
            finally
            {
                if (house && house.IsInsideHouse) house.ExitHouse();
                cycle.ApplyLoadedTotalDaysElapsed(oldDay);
                sky.RestoreSavedWeather(old);
            }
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
                foreach (string gender in new[] { "Body_1", "Body_0", "Body_1" }) Press(gender);
                Assert.IsTrue(MerchantLook.Current.Lady);
                if (OnboardingCharacterCreateSaveBridge.HairIndex == 0) Assert.AreEqual(6, MerchantLook.Current.Hair, "She starts with long hair");
                int cut = MerchantLook.Current.Hair;
                Press("Skin_6");
                Press("Hair_Next");
                Press("Body_0");
                Assert.AreEqual((cut + 1) % 10, MerchantLook.Current.Hair, "The hair picked by hand was taken away");
                Press("Body_1");
                Press("HairColour_3");
                Press("Shirt_8");
                Press("Trousers_5");
                Press("Extra_Previous");
                screen.GetComponentsInChildren<UnityEngine.UI.InputField>(true)[0].text = "Rosa";
                yield return null;
                yield return null;
                var chosen = new MerchantChoice(6, (cut + 1) % 10, 3, 8, 5, (OnboardingCharacterCreateSaveBridge.AccessoryIndex + 9) % 10, true);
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

        private static string[] LitScenes => UnityEditor.EditorBuildSettings.scenes
            .Where(s => s.enabled && s.path.StartsWith("Assets/Scenes/"))
            .Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToArray();

        // Exercise a last-moment pan and zoom after the scene controllers, before WorldMood.
        [DefaultExecutionOrder(515)]
        private sealed class Reframe : MonoBehaviour
        {
            public float Aspect;
            public void LateUpdate()
            {
                var camera = GetComponent<Camera>();
                camera.aspect = Aspect;
                camera.orthographicSize *= 1.08f;
                transform.position += new Vector3(.75f, -.5f);
                enabled = false;
            }
        }

        [DefaultExecutionOrder(30000)]
        private sealed class Coverage : MonoBehaviour
        {
            public System.Exception Failure;
            private void LateUpdate()
            {
                try { DebtJourneyTests.AssertTintCoverage(GetComponent<Camera>()); }
                catch (System.Exception error) { Failure = error; }
                enabled = false;
            }
        }

        [UnityTest]
        public IEnumerator TintFollowsCameraInScene([ValueSource(nameof(LitScenes))] string scene)
        {
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            try
            {
                if (scene == "Barn")
                {
                    yield return LoadForTint("Main");
                    Assert.IsTrue(AnimalFarmSystem.Instance.TryRegisterPen("light-test", AnimalFarmSystem.LivestockPenBuildingId));
                    BarnNavContext.SetEntering("light-test", Vector3.zero);
                }
                yield return LoadForTint(scene);
                yield return CheckTint(scene);
                if (scene == "Main")
                {
                    var house = HouseInteriorManager.Instance;
                    if (!house.IsInsideHouse)
                        Assert.IsTrue(house.TryEnterHouseFromDoor(HomeYardLayoutRules.Spots["House"].Use));
                    yield return null;
                    Assert.IsTrue(house.IsInsideHouse);
                    yield return CheckTint(scene);
                    house.ExitHouse();
                    yield return null;
                    yield return CheckTint(scene);
                }
            }
            finally
            {
                if (scene == "Barn") BarnNavContext.Clear();
                OnboardingSaveBridge.ResetForTests();
                if (SceneManager.GetActiveScene().path.StartsWith("Assets/Scenes/"))
                    before = SceneManager.CreateScene("AfterTint");
            }
        }

        private static IEnumerator LoadForTint(string scene)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int frame = 0; frame < 12; frame++) yield return null;
        }

        private static IEnumerator CheckTint(string scene)
        {
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
            Assert.AreNotEqual(WorldMood.Place.None, WorldMood.Of(scene));
            var camera = Camera.main;
            Assert.IsNotNull(camera, scene);
            var position = camera.transform.position;
            float size = camera.orthographicSize;
            var move = camera.gameObject.AddComponent<Reframe>();
            var sample = camera.gameObject.AddComponent<Coverage>();
            try
            {
                foreach (float aspect in new[] { 4f / 3, 16f / 9, 21f / 9 })
                {
                    move.Aspect = aspect;
                    move.enabled = sample.enabled = true;
                    yield return null;
                    Assert.IsFalse(move.enabled || sample.enabled, scene);
                    if (sample.Failure != null) throw sample.Failure;
                }
            }
            finally
            {
                Object.Destroy(move);
                Object.Destroy(sample);
                if (camera)
                {
                    camera.ResetAspect();
                    camera.orthographicSize = size;
                    camera.transform.position = position;
                }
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
