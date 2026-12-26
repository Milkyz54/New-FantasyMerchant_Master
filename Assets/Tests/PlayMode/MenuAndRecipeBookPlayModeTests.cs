#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The Esc menu with its settings, and the recipe book: they open, stop the game, close in turn, and keep out of the way.</summary>
    public sealed class MenuAndRecipeBookPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            KeysWindow.Close();
            RecipeBook.Close();
            SettingsWindow.Close();
            if (PauseMenuSetup.IsOpen) Escape();
            PlayerPrefs.DeleteKey(GameSettings.SoundKey);
            PlayerPrefs.DeleteKey(GameSettings.MiniMapKey);
            GameSettings.ApplySound();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheMenu"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static IEnumerator Load(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsFalse(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "a screen of the start of the game is still up");
        }

        private static PauseMenuSetup Menu => Object.FindFirstObjectByType<PauseMenuSetup>();

        // What the key does: everybody may hear it, then the menu.
        private static void Note()
        {
            object watch = typeof(PauseMenuSetup).GetField("watch", Any).GetValue(Menu);
            watch.GetType().GetMethod("Note", Any).Invoke(watch, null);
        }

        private static void Escape() => typeof(PauseMenuSetup).GetMethod("Escape", Any).Invoke(Menu, null);
        private static IEnumerator PressEscape()
        {
            Note();
            Escape();
            yield return null;
            yield return null;
        }

        private static Button Named(string canvas, string name) => GameObject.Find(canvas).GetComponentsInChildren<Button>().Single(b => b.name == name);

        [UnityTest]
        public IEnumerator Escape_OpensTheMenu_AndClosesItsPagesOneByOne()
        {
            yield return Load("Main");
            yield return PressEscape();
            Assert.IsTrue(PauseMenuSetup.IsOpen, "Esc did not open the menu");
            Assert.AreEqual(0f, Time.timeScale);
            foreach (string page in new[] { "ResumeButton", "RecipeBookButton", "KeysButton", "SettingsButton", "SaveQuitButton" }) Assert.IsNotNull(Named(nameof(PauseMenuSetup), page));

            Named(nameof(PauseMenuSetup), "SettingsButton").onClick.Invoke();
            Assert.IsTrue(SettingsWindow.IsOpen);
            yield return PressEscape();
            Assert.IsFalse(SettingsWindow.IsOpen);
            Assert.IsTrue(PauseMenuSetup.IsOpen, "one press puts away one page");

            Named(nameof(PauseMenuSetup), "RecipeBookButton").onClick.Invoke();
            Assert.IsTrue(RecipeBook.IsOpen);
            yield return PressEscape();
            Assert.IsFalse(RecipeBook.IsOpen);
            Assert.AreEqual(0f, Time.timeScale);

            yield return PressEscape();
            Assert.IsFalse(PauseMenuSetup.IsOpen);
            Assert.AreEqual(1f, Time.timeScale, "the game did not go on");
        }

        [UnityTest]
        public IEnumerator TheHours_StandStillBehindAMenu_AndGoOnAfterwards()
        {
            yield return Load("Main");
            var game = Object.FindFirstObjectByType<GameBootstrapper>();
            var hours = Object.FindFirstObjectByType<TimeSystem>();
            var rest = new GameObject("__MenuTest_Rest").AddComponent<FatigueSystem>();
            rest.Initialize();
            FieldInfo pace = typeof(GameBootstrapper).GetField("secondsPerHour", Any), timer = typeof(GameBootstrapper).GetField("hourTickTimer", Any);
            object usual = pace.GetValue(game), passed = timer.GetValue(game);
            int hourBefore = hours.CurrentHour;
            try
            {
                // The seconds already gone by would otherwise count as many short hours at once, over midnight and into bed.
                timer.SetValue(game, 0f);
                pace.SetValue(game, .4f);
                hours.SetHourSilently(12);                                       // after the raid of ten o'clock, long before midnight
                Assert.IsTrue(rest.TrySpendStamina(50f), "too tired to begin with");

                // Every page that stops the game stops the hours, however many lie open.
                yield return PressEscape();
                Named(nameof(PauseMenuSetup), "SettingsButton").onClick.Invoke();
                Assert.IsTrue(MenuPause.Held);
                int at = hours.CurrentHour;
                float tired = rest.CurrentStamina;
                object begun = timer.GetValue(game);
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.AreEqual(at, hours.CurrentHour, "an hour went by behind the menu");
                Assert.AreEqual(begun, timer.GetValue(game), "the hour went on behind the menu");
                Assert.AreEqual(tired, rest.CurrentStamina, "the hero got their strength back behind the menu");
                yield return PressEscape();
                yield return new WaitForSecondsRealtime(.6f);
                Assert.AreEqual(at, hours.CurrentHour, "the menu is still open below the settings");

                yield return PressEscape();
                Assert.IsFalse(MenuPause.Held);
                yield return new WaitForSecondsRealtime(1f);
                Assert.Greater(hours.CurrentHour, at, "the hours never went on");
                Assert.Less(hours.CurrentHour, at + 6, "the time behind the menu was made up for");
                Assert.Greater(rest.CurrentStamina, tired);
            }
            finally
            {
                pace.SetValue(game, usual);
                timer.SetValue(game, passed);
                hours.SetHourSilently(hourBefore);
                Object.Destroy(rest.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator TheHours_StandStillWhileAScenePlays_AndGoOnAfterwards([Values("the draw", "a boss", "the wedding")] string which)
        {
            yield return Load("Main");
            var game = Object.FindFirstObjectByType<GameBootstrapper>();
            var hours = Object.FindFirstObjectByType<TimeSystem>();
            FieldInfo pace = typeof(GameBootstrapper).GetField("secondsPerHour", Any), timer = typeof(GameBootstrapper).GetField("hourTickTimer", Any);
            object usual = pace.GetValue(game), passed = timer.GetValue(game);
            int hourBefore = hours.CurrentHour;
            MonoBehaviour scene = null;
            try
            {
                timer.SetValue(game, 0f);
                pace.SetValue(game, .4f);
                hours.SetHourSilently(12);
                Assert.IsTrue(which switch { "the draw" => SummonScene.ShowUnlock("HR005", 2), "a boss" => BossIntroScene.Show("BS001", "Goblin King"), _ => WeddingScene.Show("puri") }, "it does not play");
                scene = which switch { "the draw" => Object.FindFirstObjectByType<SummonScene>(), "a boss" => Object.FindFirstObjectByType<BossIntroScene>(), _ => Object.FindFirstObjectByType<WeddingScene>() };
                int at = hours.CurrentHour;
                object begun = timer.GetValue(game);
                yield return new WaitForSecondsRealtime(1.2f);
                Assert.IsTrue(scene, "it is over already");
                Assert.IsFalse(MenuPause.Held, "no page is open");
                Assert.AreEqual(at, hours.CurrentHour, "an hour went by during the scene");
                Assert.AreEqual(begun, timer.GetValue(game), "the hour went on during the scene");

                Object.Destroy(scene.gameObject);
                yield return new WaitForSecondsRealtime(1f);
                Assert.AreEqual(1f, Time.timeScale);
                Assert.Greater(hours.CurrentHour, at, "the hours never went on");
                Assert.Less(hours.CurrentHour, at + 6, "the time of the scene was made up for");
            }
            finally
            {
                if (scene) Object.Destroy(scene.gameObject);
                pace.SetValue(game, usual);
                timer.SetValue(game, passed);
                hours.SetHourSilently(hourBefore);
            }
        }

        [UnityTest]
        public IEnumerator Escape_ThatClosedAShop_DoesNotOpenTheMenu()
        {
            yield return Load("CityIndoor");
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
            var shop = Object.FindFirstObjectByType<NpcShopPanel>(FindObjectsInactive.Include);
            for (Transform t = shop.transform; t; t = t.parent) t.gameObject.SetActive(true);
            yield return null;
            shop.Open(NpcMerchantShopKind.SeedShop);
            for (int i = 0; i < 10; i++) yield return null;
            Note();
            shop.gameObject.SetActive(false);
            yield return null;
            yield return null;
            Assert.IsFalse(PauseMenuSetup.IsOpen, "the key had already closed the shop");
            yield return PressEscape();
            Assert.IsTrue(PauseMenuSetup.IsOpen, "with nothing left to close the menu comes");
        }

        [UnityTest]
        public IEnumerator Settings_HoldAtOnce()
        {
            yield return Load("Main");
            var map = Object.FindFirstObjectByType<MiniMap>();
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.IsTrue(map.Shown);
            SettingsWindow.Open();
            Named(SettingsWindow.CanvasName, "Small mapSwitch").onClick.Invoke();
            GameObject.Find("SoundSlider").GetComponent<Slider>().value = 4;
            yield return null;
            Assert.IsFalse(map.Shown, "the map stayed");
            Assert.AreEqual(.4f, AudioListener.volume, .001f);
            SettingsWindow.Close();
            Assert.AreEqual(1f, Time.timeScale);
            SettingsWindow.Open();
            Assert.AreEqual(4f, GameObject.Find("SoundSlider").GetComponent<Slider>().value, "the page forgot what was chosen");
        }

        [UnityTest]
        public IEnumerator Book_ShowsEveryChapter_AndWhatTheHeroHas()
        {
            yield return Load("Main");
            Named(HudMenuButtons.CanvasName, HudMenuButtons.BookName).onClick.Invoke();
            Assert.IsTrue(RecipeBook.IsOpen);
            Assert.AreEqual(0f, Time.timeScale);
            foreach (RecipeBookRules.Chapter chapter in System.Enum.GetValues(typeof(RecipeBookRules.Chapter)))
            {
                Named(RecipeBook.CanvasName, "Tab_" + chapter).onClick.Invoke();
                yield return null;
                Assert.AreEqual(chapter, RecipeBook.Shown.Chapter);
                Assert.AreEqual(RecipeBookRules.Pages(chapter).Count, GameObject.Find(RecipeBook.CanvasName).GetComponentsInChildren<Button>().Count(b => b.name.StartsWith("Row_")));
            }

            RecipeBook.ShowItem("GrilledPork");
            yield return null;
            StringAssert.Contains("missing", State());
            InventorySystem.Instance.AddItem("Pork", 1);
            InventorySystem.Instance.AddItem("Salt", 1);
            RecipeBook.ShowItem("GrilledPork");
            yield return null;
            StringAssert.Contains("everything", State());
            InventorySystem.Instance.RemoveItem("Pork", 1);
            InventorySystem.Instance.RemoveItem("Salt", 1);

            static string State() => GameObject.Find(RecipeBook.CanvasName).GetComponentsInChildren<Text>().Single(t => t.name == "State").text;
        }

        /// <summary>No words of the book run out of their leaf or into the next line, on any page.</summary>
        [UnityTest]
        public IEnumerator Book_NothingRunsOverOnAnyPage()
        {
            yield return Load("Main");
            RecipeBook.Open();
            var bad = new System.Collections.Generic.List<string>();
            foreach (RecipeBookRules.Page page in RecipeBookRules.All().ToArray())
            {
                RecipeBook.ShowItem(page.ItemId);
                yield return null;
                Canvas.ForceUpdateCanvases();
                foreach (Text text in GameObject.Find("RightLeaf").GetComponentsInChildren<Text>())
                {
                    Rect room = text.rectTransform.rect;
                    if (text.preferredHeight > room.height + 3f) bad.Add($"{page.Name}: \"{text.text}\" needs {text.preferredHeight:0} of {room.height:0}");
                }
            }
            Assert.IsEmpty(bad.Distinct().ToArray(), string.Join("\n", bad.Distinct().Take(20)));
        }

        [UnityTest]
        public IEnumerator Buttons_LieOnNothingElse([Values("Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon")] string scene)
        {
            yield return Load(scene);
            yield return new WaitForSecondsRealtime(1.5f);
            Canvas.ForceUpdateCanvases();
            Rect[] mine = new[] { HudMenuButtons.KeysName, HudMenuButtons.BookName, HudMenuButtons.MenuName }.Select(n => OnScreen(Named(HudMenuButtons.CanvasName, n).transform)).ToArray();
            for (int i = 1; i < mine.Length; i++) Assert.Less(mine[i - 1].xMax, mine[i].xMin, "the buttons lie on each other");
            foreach (Graphic other in Object.FindObjectsByType<Graphic>(FindObjectsSortMode.None))
            {
                if (!other.canvas || !other.canvas.isActiveAndEnabled || other.canvas.rootCanvas.renderMode == RenderMode.WorldSpace || other.canvas.rootCanvas.name == HudMenuButtons.CanvasName) continue;
                if (other.color.a < .05f || other is Text { text: "" } || other is Image { enabled: false }) continue;
                Rect at = OnScreen(other.transform);
                if (at.width > Screen.width * .8f) continue;                                    // a veil over the whole screen
                foreach (Rect r in mine) Assert.IsFalse(r.Overlaps(at), $"{other.canvas.rootCanvas.name}/{other.name} at {at} lies on a button at {r}");
            }
        }

        private static Rect OnScreen(Transform t)
        {
            var c = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }
    }
}
#endif
