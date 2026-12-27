#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The page of the shortcut keys: it opens from the small keyboard and from the menu, one press puts it away, and everything on it can be read.</summary>
    public sealed class KeysWindowPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            KeysWindow.Close();
            RecipeBook.Close();
            if (PauseMenuSetup.IsOpen) typeof(PauseMenuSetup).GetMethod("ResumeGame", Any).Invoke(Menu, null);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheKeys"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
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

        [UnityTest]
        public IEnumerator ChoosingAKey_CanBeCancelled_UpdatesBothUses_AndResets()
        {
            yield return Load();
            const string pref = "FantasyMerchant.Shortcuts.v1";
            string was = PlayerPrefs.GetString(pref, "");
            try
            {
                ShortcutKeys.Reset();
                Keyboard();
                yield return null;
                var window = Object.FindFirstObjectByType<KeysWindow>();
                Text[] Caps(string s) => window.GetComponentsInChildren<Text>().Where(t => t.name == "Letter" && t.text == s).ToArray();
                void Pick(string s) => Caps(s).First().GetComponentInParent<Button>().onClick.Invoke();
                void Send(KeyCode key) => typeof(KeysWindow).GetMethod("Accept", Any).Invoke(window, new object[] { key });
                Pick("F");
                Assert.IsTrue(KeysWindow.Capturing);
                yield return PressEscape();
                Assert.IsTrue(KeysWindow.IsOpen && !KeysWindow.Capturing);
                Pick("F");
                Send(KeyCode.I);
                Assert.IsTrue(KeysWindow.Capturing);
                Send(KeyCode.X);
                Assert.AreEqual(2, Caps("X").Length);
                Assert.IsFalse(ShortcutKeys.Listening);
                yield return null;
                Assert.IsTrue(ShortcutKeys.Listening);
                Pick("K");
                Send(KeyCode.Alpha4);
                Assert.AreEqual("4", Named(HudMenuButtons.CanvasName, HudMenuButtons.KeysName).transform.Find("Key").GetComponent<Text>().text);
                Named(KeysWindow.CanvasName, "ResetKeys").onClick.Invoke();
                Assert.AreEqual(2, Caps("F").Length);
                Assert.IsFalse(ShortcutKeys.Custom);
                Assert.AreEqual(0f, Time.timeScale);
            }
            finally
            {
                if (was.Length == 0) PlayerPrefs.DeleteKey(pref);
                else PlayerPrefs.SetString(pref, was);
                PlayerPrefs.Save();
                ShortcutKeys.Reload();
            }
        }

        private static PauseMenuSetup Menu => Object.FindFirstObjectByType<PauseMenuSetup>();
        private static Button Named(string canvas, string name) => GameObject.Find(canvas).GetComponentsInChildren<Button>().Single(b => b.name == name);
        private static void Keyboard() => Named(HudMenuButtons.CanvasName, HudMenuButtons.KeysName).onClick.Invoke();

        // What the key does: everybody may hear it, then the menu.
        private static IEnumerator PressEscape()
        {
            object watch = typeof(PauseMenuSetup).GetField("watch", Any).GetValue(Menu);
            watch.GetType().GetMethod("Note", Any).Invoke(watch, null);
            typeof(PauseMenuSetup).GetMethod("Escape", Any).Invoke(Menu, null);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheSmallKeyboard_OpensIt_AndOnePressPutsItAway()
        {
            yield return Load();
            Keyboard();
            Assert.IsTrue(KeysWindow.IsOpen, "the button under the map opens nothing");
            Assert.AreEqual(0f, Time.timeScale, "the game runs on behind it");
            Named(KeysWindow.CanvasName, "Close").onClick.Invoke();
            Assert.IsFalse(KeysWindow.IsOpen);
            Assert.AreEqual(1f, Time.timeScale, "the game did not go on");

            Keyboard();
            yield return null;
            yield return PressEscape();
            Assert.IsFalse(KeysWindow.IsOpen, "Esc does not close it");
            Assert.IsFalse(PauseMenuSetup.IsOpen, "one press did two things");
            Assert.AreEqual(1f, Time.timeScale);

            RecipeBook.Open();
            Keyboard();
            Assert.IsFalse(KeysWindow.IsOpen, "two pages lie on each other");
        }

        [UnityTest]
        public IEnumerator FromTheMenu_ItLiesOnTop_AndGoesFirst()
        {
            yield return Load();
            yield return PressEscape();
            Assert.IsTrue(PauseMenuSetup.IsOpen);
            Named(nameof(PauseMenuSetup), "KeysButton").onClick.Invoke();
            yield return null;
            Assert.IsTrue(KeysWindow.IsOpen);
            Assert.Greater(GameObject.Find(KeysWindow.CanvasName).GetComponent<Canvas>().sortingOrder, Menu.GetComponent<Canvas>().sortingOrder, "it lies under the menu");
            yield return PressEscape();
            Assert.IsFalse(KeysWindow.IsOpen);
            Assert.IsTrue(PauseMenuSetup.IsOpen, "one press puts away one page");
            Assert.AreEqual(0f, Time.timeScale);
            yield return PressEscape();
            Assert.IsFalse(PauseMenuSetup.IsOpen);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator EveryLine_HasItsKeys_AndRoomForItsWords()
        {
            yield return Load();
            KeysWindow.Open();
            yield return new WaitForSecondsRealtime(.4f);                                    // it springs open
            Canvas.ForceUpdateCanvases();
            Transform sheet = GameObject.Find(KeysWindow.CanvasName).transform.Find("Sheet");
            Rect page = On(sheet), before = default;
            for (int i = 0; i < KeysWindow.Columns.Length; i++)
            {
                Transform well = sheet.Find("Column" + i);
                Rect column = On(well);
                Assert.IsTrue(Inside(page, column), "column " + i + " hangs over the page");
                if (i > 0) Assert.Greater(column.xMin, before.xMax, "the columns lie on each other");
                before = column;

                Text[] does = Children(well, "Does"), heads = Children(well, "Group");
                var lines = KeysWindow.Columns[i].SelectMany(g => g.Lines).ToArray();
                CollectionAssert.AreEqual(lines.Select(l => l.does), does.Select(t => t.text));
                CollectionAssert.AreEqual(KeysWindow.Columns[i].Select(g => g.Name), heads.Select(t => t.text));
                Rect[] keys = Enumerable.Range(0, well.childCount).Select(k => well.GetChild(k)).Where(k => k.name == "Cap" || k.TryGetComponent(out Image image) && image.sprite && k.name != "Line").Select(On).ToArray();
                Assert.AreEqual(lines.Sum(l => l.keys.Split(' ').Length), keys.Length, "a key or a picture of the mouse is missing");

                float under = column.yMax;
                foreach (Text line in does.Concat(heads).OrderByDescending(t => On(t.transform).center.y))
                {
                    Rect at = On(line.transform);
                    Assert.IsTrue(Inside(column, at), $"\"{line.text}\" hangs over the column");
                    Assert.LessOrEqual(at.yMax, under + .5f, $"\"{line.text}\" lies on the line above it");
                    under = at.yMin;
                    // A little to spare, because other screens draw the letters a little wider.
                    Assert.LessOrEqual(line.preferredWidth * (line.name == "Does" ? 1.15f : 1f), line.rectTransform.rect.width + .5f, $"\"{line.text}\" does not fit in its line");
                    if (line.name != "Does") continue;
                    Rect[] own = keys.Where(k => k.center.y > at.yMin && k.center.y < at.yMax).OrderBy(k => k.xMin).ToArray();
                    Assert.IsNotEmpty(own, $"\"{line.text}\" has no key");
                    Assert.Less(own.Last().xMax, at.xMin, $"the keys lie on \"{line.text}\"");
                    for (int k = 1; k < own.Length; k++) Assert.GreaterOrEqual(own[k].xMin, own[k - 1].xMax, $"two keys lie on each other before \"{line.text}\"");
                    Assert.IsTrue(own.All(k => k.yMin >= column.yMin && k.yMax <= column.yMax));
                }
            }
            foreach (Text letter in sheet.GetComponentsInChildren<Text>().Where(t => t.name == "Letter")) Assert.LessOrEqual(letter.preferredWidth * 1.15f, letter.rectTransform.rect.width + .5f, letter.text + " is wider than its key");
        }

        private static Text[] Children(Transform under, string name) => Enumerable.Range(0, under.childCount).Select(under.GetChild).Where(t => t.name == name).Select(t => t.GetComponent<Text>()).ToArray();
        private static bool Inside(Rect whole, Rect part) => part.xMin >= whole.xMin - .5f && part.xMax <= whole.xMax + .5f && part.yMin >= whole.yMin - .5f && part.yMax <= whole.yMax + .5f;

        private static Rect On(Transform t)
        {
            var c = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }
    }
}
#endif
