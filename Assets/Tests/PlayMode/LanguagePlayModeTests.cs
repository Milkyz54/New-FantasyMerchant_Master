#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The ten languages while the game runs (owner, 2026-12-27): the button in the settings and on the title screen, a press that changes every word at
    /// once and is remembered, and English again without a trace. The texts themselves go on holding their English words.
    /// </summary>
    public sealed class LanguagePlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private string kept;
        private GameObject stage;
        private bool inTheGame;

        [SetUp]
        public void Remember()
        {
            kept = PlayerPrefs.HasKey(GameLanguage.Key) ? PlayerPrefs.GetString(GameLanguage.Key) : null;
            inTheGame = false;
            OnboardingSaveBridge.ResetForTests();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            LanguagePage.Close();
            SettingsWindow.Close();
            ItemDetailPanelOpenBridge.Close();
            OnboardingTitleScreenModal.Hide();
            foreach (SummonScene scene in Object.FindObjectsByType<SummonScene>(FindObjectsSortMode.None)) Object.DestroyImmediate(scene.gameObject);
            GameLanguage.Speak(0);
            if (kept == null) PlayerPrefs.DeleteKey(GameLanguage.Key);
            else PlayerPrefs.SetString(GameLanguage.Key, kept);
            if (stage) Object.Destroy(stage);
            if (Menu && PauseMenuSetup.IsOpen) typeof(PauseMenuSetup).GetMethod("ResumeGame", Any).Invoke(Menu, null);
            OnboardingSaveBridge.ResetForTests();
            if (!inTheGame) yield break;                                                        // the scene of the test runner itself must stay
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheLanguages" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static PauseMenuSetup Menu => Object.FindFirstObjectByType<PauseMenuSetup>();
        private static int Place(string code) => System.Array.FindIndex(GameLanguage.All, l => l.Code == code);
        private static Button Named(string canvas, string name) => GameObject.Find(canvas).GetComponentsInChildren<Button>().Single(b => b.name == name);
        private static T Its<T>(Object of, string field) => (T)of.GetType().GetField(field, Any).GetValue(of);

        [UnityTest]
        public IEnumerator Lavender_KeepsTheOldHeartsAndIsNotTheWallpaper()
        {
            yield return Load();
            var rel = FantasyMerchant.NPC.NPCRelationshipSystem.Instance;
            Assert.IsTrue(rel.TryGetNPCData("puri", out var npc));
            Assert.AreEqual("Lavender", npc.nameEn);
            const string key = "FantasyMerchant.NPCRelationshipSave.v1";
            string original = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
            var bridge = Object.FindFirstObjectByType<FantasyMerchant.NPC.NPCRelationshipSaveBridge>();
            var panel = Object.FindFirstObjectByType<RelationshipPanel>();
            Assert.IsTrue(bridge && panel);
            var toggle = typeof(RelationshipPanel).GetMethod("TogglePanel", Any);
            var load = bridge.GetType().GetMethod("TryLoad", Any);
            Assert.IsTrue(rel.TryGetRelationshipState("puri", out var state));
            string before = JsonUtility.ToJson(state);
            try
            {
                PlayerPrefs.SetString(key, "{\"version\":1,\"states\":[{\"npcId\":\"puri\",\"redHearts\":10,\"pinkHearts\":4,\"married\":true}]}");
                load.Invoke(bridge, null);
                Assert.AreEqual(10, rel.GetRedHearts("puri"));
                Assert.AreEqual(4, rel.GetPinkHearts("puri"));
                Assert.IsTrue(state.married);
                toggle.Invoke(panel, null);
                for (int i = 0; i < GameLanguage.All.Length; i++)
                {
                    GameLanguage.Speak(i);
                    for (int frame = 0; frame < 5; frame++) yield return null;
                    Canvas.ForceUpdateCanvases();
                    Assert.AreEqual("Lavender", GameLanguage.Say("Lavender"));
                    if (i > 0) Assert.AreNotEqual("Lavender", GameLanguage.Say("Lavender\u200b").TrimEnd('\u200b'), GameLanguage.Code);
                    var content = (RectTransform)typeof(RelationshipPanel).GetField("listContentRt", Any).GetValue(panel);
                    var label = content.GetComponentsInChildren<Text>().FirstOrDefault(t => t.text == "Lavender");
                    Assert.IsTrue(label, GameLanguage.Code);
                    Assert.LessOrEqual(label.preferredWidth, label.rectTransform.rect.width + 1f, GameLanguage.Code);
                }
            }
            finally
            {
                typeof(RelationshipPanel).GetMethod("SetPanelVisible", Any).Invoke(panel, new object[] { false });
                JsonUtility.FromJsonOverwrite(before, state);
                if (original == null) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetString(key, original);
            }
        }

        private IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = inTheGame = true;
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

        // What the key does: everybody may hear it, then the menu.
        private static IEnumerator PressEscape()
        {
            object watch = typeof(PauseMenuSetup).GetField("watch", Any).GetValue(Menu);
            watch.GetType().GetMethod("Note", Any).Invoke(watch, null);
            typeof(PauseMenuSetup).GetMethod("Escape", Any).Invoke(Menu, null);
            yield return null;
            yield return null;
        }

        /// <summary>The words a text has drawn on the screen, not those it holds.</summary>
        private static string Seen(Text text)
        {
            Canvas.ForceUpdateCanvases();
            if (!text.TryGetComponent(out LanguageText other) || GameLanguage.Drawn(text.text) == text.text) return text.text;
            return Its<string>(other, "laid")?.Replace("\u200b", string.Empty) ?? text.text;
        }

        private Text Label(string words, float wide, float high, int size = 20)
        {
            if (!stage)
            {
                stage = new GameObject("Stage", typeof(Canvas), typeof(GraphicRaycaster));
                stage.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            }
            Text text = PixelUi.Label(stage.transform, "Label", words, size, Color.white, TextAnchor.MiddleCenter);
            text.rectTransform.sizeDelta = new Vector2(wide, high);
            return text;
        }

        // ---- the button ------------------------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator TheButtonInTheSettings_ChangesEveryWord_AndEnglishComesBackWithoutATrace()
        {
            yield return Load();
            Dictionary<Text, Font> before = Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToDictionary(t => t, t => t.font);
            yield return PressEscape();
            Named(nameof(PauseMenuSetup), "SettingsButton").onClick.Invoke();
            yield return null;
            Text title = GameObject.Find(SettingsWindow.CanvasName).GetComponentsInChildren<Text>().First(t => t.text == "Settings");
            Button key = Named(SettingsWindow.CanvasName, LanguagePage.KeyName);
            Assert.AreEqual("English", key.GetComponentInChildren<Text>().text);

            key.onClick.Invoke();
            yield return null;
            Assert.IsTrue(LanguagePage.IsOpen, "the button opens nothing");
            Assert.Greater(GameObject.Find(LanguagePage.CanvasName).GetComponent<Canvas>().sortingOrder, GameObject.Find(SettingsWindow.CanvasName).GetComponent<Canvas>().sortingOrder, "it lies under the settings");
            foreach (GameLanguage.Tongue one in GameLanguage.All) Assert.AreEqual(one.Name, Named(LanguagePage.CanvasName, one.Code).GetComponentInChildren<Text>().text);

            foreach (string code in new[] { "th", "ja", "ru", "de" })
            {
                Named(LanguagePage.CanvasName, code).onClick.Invoke();
                yield return null;
                yield return null;
                Assert.AreEqual(code, GameLanguage.Code);
                Assert.AreEqual(code, PlayerPrefs.GetString(GameLanguage.Key), "it will be forgotten");
                Assert.AreEqual("Settings", title.text, "the words the game works with have changed");
                Assert.AreEqual(GameLanguage.Drawn("Settings").Replace("\u200b", string.Empty), Seen(title), code);
                Assert.AreNotEqual("Settings", Seen(title), code);
                Assert.AreEqual(GameLanguage.All[Place(code)].Name, key.GetComponentInChildren<Text>().text, "the button does not tell which one it is");
                Assert.AreEqual(PixelUi.Skin.Green, Named(LanguagePage.CanvasName, code).GetComponent<PixelUiLook>().Skin);
                Assert.AreEqual(1, GameObject.Find(LanguagePage.CanvasName).GetComponentsInChildren<PixelUiLook>().Count(l => l.Skin == PixelUi.Skin.Green), "more than one looks chosen");
                Assert.AreEqual(code == "ja" ? "MerchantPixel-ja" : "MerchantPixel", title.font.name, "Japan draws some signs in its own way, nobody else does");
            }

            yield return PressEscape();
            Assert.IsFalse(LanguagePage.IsOpen, "Esc does not close it");
            Assert.IsTrue(SettingsWindow.IsOpen, "one press did two things");
            yield return PressEscape();
            Assert.IsFalse(SettingsWindow.IsOpen);

            GameLanguage.Choose(0);
            yield return null;
            yield return null;
            Assert.IsEmpty(Object.FindObjectsByType<LanguageText>(FindObjectsInactive.Include, FindObjectsSortMode.None), "English is not plain");
            foreach (KeyValuePair<Text, Font> text in before) if (text.Key && !text.Key.TryGetComponent(out PixelUiInk _)) Assert.AreSame(text.Value, text.Key.font, text.Key.name + " has kept other letters");
        }

        [UnityTest]
        public IEnumerator TheTitleScreen_HasTheButton_Too()
        {
            LogAssert.ignoreFailingMessages = inTheGame = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Show();
            yield return new WaitForSecondsRealtime(.5f);
            Button key = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b => b.name == LanguagePage.KeyName);
            Canvas canvas = key.GetComponentInParent<Canvas>().rootCanvas;
            var corners = new Vector3[4];
            ((RectTransform)key.transform).GetWorldCorners(corners);
            var screen = new Vector3[4];
            ((RectTransform)canvas.transform).GetWorldCorners(screen);
            Assert.IsTrue(corners[0].x >= screen[0].x && corners[0].y >= screen[0].y && corners[2].x <= screen[2].x && corners[2].y <= screen[2].y, "it hangs over the edge of the screen");

            key.onClick.Invoke();
            yield return null;
            Assert.IsTrue(LanguagePage.IsOpen);
            yield return PressEscape();
            Assert.IsFalse(LanguagePage.IsOpen, "Esc does not close it");
            Assert.IsFalse(SettingsWindow.IsOpen, "one press did two things");
            key.onClick.Invoke();
            yield return null;
            Assert.Greater(GameObject.Find(LanguagePage.CanvasName).GetComponent<Canvas>().sortingOrder, canvas.sortingOrder, "it lies under the title");
            Named(LanguagePage.CanvasName, "zh-Hans").onClick.Invoke();
            Named(LanguagePage.CanvasName, "BackButton").onClick.Invoke();
            yield return null;
            Assert.IsFalse(LanguagePage.IsOpen);
            Assert.AreEqual("zh-Hans", GameLanguage.Code);
            Text begin = canvas.GetComponentsInChildren<Text>().First(t => t.text.StartsWith("New Game", System.StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(Seen(begin).Any(c => c >= '\u4e00' && c <= '\u9fff'), "the title still says " + Seen(begin));
        }

        // ---- the words -------------------------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator WhatIsWrittenLater_IsSaidToo_AndANameThatIsTypedIsNot()
        {
            GameLanguage.Speak(Place("de"));
            Text label = Label("Warehouse", 400f, 60f);
            var field = new GameObject("Field", typeof(RectTransform), typeof(InputField)).GetComponent<InputField>();
            field.transform.SetParent(stage.transform, false);
            Text typed = PixelUi.Label(field.transform, "Text", string.Empty, 20, Color.white);
            typed.supportRichText = false;
            field.textComponent = typed;
            field.text = "Summer";
            yield return null;
            yield return null;
            Assert.AreEqual(GameLanguage.Drawn("Warehouse"), Seen(label));
            Assert.AreEqual("Summer", Seen(typed), "what the player types was translated");
            Assert.IsFalse(typed.TryGetComponent(out LanguageText _));

            label.text = "Tomato x3";
            yield return null;
            Assert.AreEqual("Tomate x3", Seen(label));
            label.text = "1,250";
            yield return null;
            Assert.AreEqual("1,250", Seen(label));

            GameLanguage.Speak(0);
            yield return null;
            Assert.IsFalse(label.TryGetComponent(out LanguageText _));
        }

        [UnityTest]
        public IEnumerator ASignInTheWorld_IsRepainted_AndPutBack()
        {
            var sign = new GameObject("Sign", typeof(TextMesh)).GetComponent<TextMesh>();
            sign.text = "Warehouse";
            GameLanguage.Speak(Place("ru"));
            Label("Tomato", 100f, 30f);                                                   // somebody looks at the screen
            yield return null;
            yield return null;
            string shown = sign.text;
            GameLanguage.Speak(Place("es"));
            yield return null;
            yield return null;
            string other = sign.text;
            GameLanguage.Speak(0);
            yield return null;
            string back = sign.text;
            Object.Destroy(sign.gameObject);
            Assert.IsTrue(shown.Any(c => c >= '\u0410' && c <= '\u044f'), shown);
            Assert.IsFalse(other.Any(c => c >= '\u0410' && c <= '\u044f') || other == "Warehouse", other);
            Assert.AreEqual("Warehouse", back);
        }

        /// <summary>Unity cuts Thai, Chinese and Japanese lines at any letter; the marks in the tables say where one may end.</summary>
        [UnityTest]
        public IEnumerator Lines_EndWhereAWordEnds()
        {
            const string english = "You grew up on the road. Grandfather's wagon was your home, and every market town was your playground.";
            foreach (string code in new[] { "th", "zh-Hans", "zh-Hant", "ja" })
            {
                GameLanguage.Speak(Place(code));
                foreach (float wide in new[] { 160f, 240f, 330f, 470f })
                {
                    Text label = Label(english, wide, 400f, 30);
                    yield return null;
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    var mine = label.GetComponent<LanguageText>();
                    string laid = Its<string>(mine, "laid"), drawn = GameLanguage.Drawn(english);
                    TextGenerator pen = Its<TextGenerator>(mine, "pen");
                    Assert.AreEqual(drawn.Length, laid.Length, code);
                    Assert.AreEqual(1 + laid.Count(c => c == '\n'), pen.lineCount, $"{code}, {wide}: Unity has cut a line of its own in \"{laid}\"");
                    for (int i = 0; i < laid.Length; i++) if (laid[i] != drawn[i]) Assert.IsTrue(laid[i] == '\n' && drawn[i] is '\u200b' or ' ', $"{code}: a line ends at '{drawn[i]}'");
                    foreach (UILineInfo line in pen.lines) Assert.IsFalse("、。，！？」』）".Contains(laid[line.startCharIdx]), $"{code}, {wide}: a stop begins a line in \"{laid}\"");
                    Object.Destroy(label.gameObject);
                }
            }
        }

        [UnityTest]
        public IEnumerator LongerWords_StayInTheirLabel()
        {
            string[] words = { "Settings", "Repair", "Requires hero level 7 (yours: 5)", "Not enough gold.", "Relationships", "Move speed +16% max", "Hold and drag" };
            for (int i = 1; i < GameLanguage.All.Length; i++)
            {
                GameLanguage.Speak(i);
                foreach (string english in words)
                {
                    Text label = Label(english, 10f, 30f);
                    label.horizontalOverflow = HorizontalWrapMode.Overflow;
                    float wide = Mathf.Ceil(label.preferredWidth) + 4f;                  // cut to the English words
                    label.rectTransform.sizeDelta = new Vector2(wide, 30f);
                    yield return null;
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    var mine = label.GetComponent<LanguageText>();
                    int size = Its<int>(mine, "fittedTo");
                    IList<UIVertex> verts = Its<TextGenerator>(mine, "pen").verts;
                    float across = (verts.Max(v => v.position.x) - verts.Min(v => v.position.x)) / label.pixelsPerUnit;
                    Assert.IsTrue(across <= wide + size * .3f || size == 11, $"{GameLanguage.All[i].Code}: \"{Seen(label)}\" is {across:0} wide in {wide:0} at {size}");     // the picture of a letter has an edge
                    Assert.GreaterOrEqual(size, 11, "nobody can read that");
                    Assert.LessOrEqual(size, label.fontSize);
                    Object.Destroy(label.gameObject);
                }
            }
        }

        /// <summary>From where to where the letters of a text reach on the screen, as they are drawn.</summary>
        private static (float low, float high) Reach(Text text)
        {
            using var mesh = new VertexHelper();
            typeof(Text).GetMethod("OnPopulateMesh", Any, null, new[] { typeof(VertexHelper) }, null).Invoke(text, new object[] { mesh });
            foreach (IMeshModifier effect in text.GetComponents<IMeshModifier>()) effect.ModifyMesh(mesh);
            var all = new List<UIVertex>();
            mesh.GetUIVertexStream(all);
            List<float> drawn = Enumerable.Range(0, all.Count / 6).Select(i => all.GetRange(i * 6, 6)).Where(q => q.Max(v => v.position.x) - q.Min(v => v.position.x) > .5f)
                .SelectMany(q => q).Select(v => text.rectTransform.TransformPoint(v.position).y).ToList();
            return (drawn.Min(), drawn.Max());
        }

        /// <summary>
        /// Chinese, Japanese and Korean signs are much taller than Latin letters, Thai ones carry marks above and below, and a g or a p hangs down; a large name
        /// stands close above the line that greets it. Looked at for every hero, in the window most people have and in a small one.
        /// </summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator TheNameOfWhoeverComes_DoesNotTouchTheLineBelow()
        {
            yield return Load();
            var wrong = new List<string>();
            var eye = new GameObject("Eye").AddComponent<Camera>();
            foreach ((int wide, int high) in new[] { (1920, 1080), (1280, 720) })
            {
                var screen = new RenderTexture(wide, high, 24);
                eye.targetTexture = screen;
                for (int i = 0; i < GameLanguage.All.Length; i++)
                    foreach (string hero in new[] { "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" })
                    {
                        GameLanguage.Speak(i);
                        Assert.IsTrue(SummonScene.ShowUnlock(hero, 2), hero);
                        SummonScene scene = Object.FindFirstObjectByType<SummonScene>();
                        Text name = Its<Text>(scene, "title"), line = Its<Text>(scene, "words"), small = Its<Text>(scene, "small");
                        Canvas canvas = line.canvas.rootCanvas;
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = eye;
                        canvas.planeDistance = 1f;
                        scene.Skip();
                        float until = Time.realtimeSinceStartup + 8f;
                        while (line.text.Length == 0 && Time.realtimeSinceStartup < until) yield return null;      // letters that are still to come are there, only unseen
                        yield return null;
                        yield return null;
                        string where = $"{wide}x{high} {GameLanguage.Code} {hero}";
                        float unit = line.rectTransform.lossyScale.y;
                        Assert.AreEqual(high / 1080f, canvas.scaleFactor, .01f, "the letters are not drawn for this window");
                        if (Reach(name).low - Reach(line).high < unit) wrong.Add($"{where}: \"{Seen(name)}\" stands on \"{Seen(line)}\"");
                        if (Reach(line).low - Reach(small).high < unit) wrong.Add($"{where}: \"{Seen(line)}\" stands on \"{Seen(small)}\"");
                        if (Reach(small).low < Reach((RectTransform)line.transform.parent).low + 3f * unit) wrong.Add($"{where}: \"{Seen(small)}\" lies on the frame");
                        Object.DestroyImmediate(scene.gameObject);
                        yield return null;
                    }
                eye.targetTexture = null;
                screen.Release();
            }
            Object.Destroy(eye.gameObject);
            Assert.That(wrong, Is.Empty);
        }

        private static (float low, float high) Reach(RectTransform box) => (box.TransformPoint(box.rect.min).y, box.TransformPoint(box.rect.max).y);

        /// <summary>The gear under the map can be pressed while a card is open; its rows are cut to the length of the words.</summary>
        [UnityTest]
        public IEnumerator ACardThatIsOpen_IsLaidOutForTheOtherWords()
        {
            yield return Load();
            ItemDetailPanelOpenBridge.Show("DragonGrillSteak", 1);
            yield return null;
            ItemCardPage card = Object.FindFirstObjectByType<ItemCardPage>();
            Text Name() => card.GetComponentsInChildren<Text>().Last(t => t.name == "Name");
            int english = Name().fontSize;
            GameLanguage.Speak(Place("ja"));
            yield return null;
            yield return null;
            Assert.Less(Name().fontSize, english, "twelve signs are wider than the English name");
            Assert.LessOrEqual(LanguageText.Wide(Name()), Name().rectTransform.rect.width);
            GameLanguage.Speak(0);
            yield return null;
            yield return null;
            Assert.AreEqual(english, Name().fontSize);
            ItemDetailPanelOpenBridge.Close();
        }

        /// <summary>It is done between two pictures, so it must not be felt (owner: nothing may jerk).</summary>
        [UnityTest]
        public IEnumerator LookingForNewTexts_CostsNextToNothing()
        {
            yield return Load();
            GameLanguage.Speak(Place("th"));
            for (int i = 0; i < 30; i++) yield return null;
            var sweep = Object.FindFirstObjectByType<LanguageSweep>();
            MethodInfo look = typeof(LanguageSweep).GetMethod("Look", Any);
            var watch = new System.Diagnostics.Stopwatch();
            var times = new List<double>();
            for (int i = 0; i < 60; i++)
            {
                watch.Restart();
                look.Invoke(sweep, null);
                times.Add(watch.Elapsed.TotalMilliseconds);
                yield return null;
            }
            times.Sort();
            Debug.Log($"[Languages] one look takes {times[30]:0.000} ms, at most {times[^1]:0.000} ms");
            Assert.Less(times[30], 1.5, "a look every picture is too slow");
        }
    }
}
#endif
