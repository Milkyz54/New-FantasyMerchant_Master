#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The trophy hall and its notices in their trial scene, with an invented player and real presses of the mouse. The game itself takes no part in this.</summary>
    public sealed class TrophyHallPlayModeTests
    {
        private const string Scene = "Assets/Achievements/Trial/AchievementTrial.unity";
        private TrophyTrial trial;
        private Camera eye;
        private RenderTexture glass;

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            trial = Object.FindFirstObjectByType<TrophyTrial>();
            Assert.IsTrue(trial, "The trial scene has lost its script.");
            trial.HideButtons();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            trial.Page.Close();
            GameLanguage.Speak(0);
            if (eye) Object.Destroy(eye.gameObject);
            if (glass) Object.Destroy(glass);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheTrophies"));
            yield return SceneManager.UnloadSceneAsync(last);
            Assert.IsFalse(MenuPause.Held, "The page has gone and the game still stands.");
        }

        // ---- helpers ----------------------------------------------------------------------------------------------------------------------

        private TrophyPage Page => trial.Page;
        private RectTransform Sheet => (RectTransform)Page.Canvas.transform.Find("Page");
        private string Said(string path) => Sheet.Find(path).GetComponent<Text>().text;
        private static string Seen(Transform node) => node.GetComponent<Image>().sprite ? node.GetComponent<Image>().sprite.name : null;
        private IEnumerable<Transform> Niches => Enumerable.Range(0, 16).Select(i => Sheet.Find("View/Niche" + i)).Where(n => n && n.gameObject.activeSelf);

        private IEnumerator Rest()
        {
            yield return null;
            Page.Settle();
        }

        /// <summary>A window of this size: what is drawn over the screen is drawn for a picture of that many pixels instead.</summary>
        private IEnumerator Window(int wide, int high)
        {
            if (!eye)
            {
                eye = new GameObject("Eye").AddComponent<Camera>();
                eye.transform.position = new Vector3(5000f, 5000f, -10f);
                eye.orthographic = true;
            }

            if (glass) Object.Destroy(glass);
            eye.targetTexture = glass = new RenderTexture(wide, high, 24);
            foreach (Canvas one in new[] { Page.Canvas, trial.Toast.Canvas, trial.Progress.Canvas })
            {
                one.renderMode = RenderMode.ScreenSpaceCamera;
                one.worldCamera = eye;
            }

            yield return null;
            yield return null;
            yield return null;
        }

        /// <summary>Presses what lies uppermost at this dot of the page, as the mouse would.</summary>
        private GameObject Press(float x, float y)
        {
            float dot = Sheet.sizeDelta.x / 736f;
            Vector3 there = Sheet.TransformPoint(new Vector3((x - 368f) * dot, (220f - y) * dot, 0f));
            var data = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(Page.Canvas.worldCamera, there), button = PointerEventData.InputButton.Left };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);
            Assert.IsNotEmpty(hits, $"Nothing lies at {x}, {y}.");
            data.pointerCurrentRaycast = hits[0];
            return ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, data, ExecuteEvents.pointerClickHandler);
        }

        private static Rect On(Canvas canvas, RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, corners[0]), b = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, corners[2]);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        // ---- the page ---------------------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator TheSums_StandOnThePage([Values(0, 1, 40, 79, 80)] int got)
        {
            trial.Player.First(got);
            Page.Open();
            yield return Rest();
            Assert.IsTrue(MenuPause.Held, "The game stands still behind it.");
            int percent = got * 100 / 80;
            Assert.AreEqual($"{got} / 80 · {percent}%", Said("Total"));
            Assert.AreEqual($"{got} / 80 · {percent}%", Said("HeadCount"));
            Assert.AreEqual(got / 80f, Sheet.Find("HeadFlow").GetComponent<Image>().fillAmount, .004f);
            Assert.AreEqual(got + "/80", Said("Group0/Count"));
            for (int g = 1; g <= 10; g++) Assert.AreEqual(Mathf.Clamp(got - (g - 1) * 8, 0, 8) + "/8", Said($"Group{g}/Count"));
            for (int g = 1; g <= 10; g++)
            {
                Page.Choose(g, TrophyFilter.Everything);
                yield return Rest();
                Transform[] niches = Niches.ToArray();
                Assert.AreEqual(8, niches.Length, TrophyList.Full[g]);
                foreach (Transform niche in niches)
                {
                    string art = Seen(niche.Find("Art"));
                    int number = Page.List.First(t => TrophyRules.PictureOf(t, trial.Player) == art && niche.Find("Name").GetComponent<Text>().text == TrophyRules.NameOf(t, trial.Player)).Number;
                    bool has = trial.Player.Has(number);
                    Assert.AreEqual(has ? "niche-on" : "niche-off", Seen(niche.Find("Niche")), art);
                    Assert.AreEqual(has, art.StartsWith("on"), art);
                }
            }
        }

        [UnityTest]
        public IEnumerator EverythingCanBePressed_WithTheMouse()
        {
            trial.Player.First(40);
            Page.Open();
            yield return Rest();
            for (int g = 10; g >= 0; g--)
            {
                Assert.AreEqual("Group" + g, Press(90f, 74f + g * 32.4f).name);
                yield return Rest();
                Assert.AreEqual(g, Page.Group);
                Assert.AreEqual(g == 0 ? 80 : 8, Page.List.Count);
                Assert.AreEqual(TrophyList.Full[g], Said("HeadName"));
                Assert.AreEqual("row-on", Seen(Sheet.Find("Group" + g)));
            }

            Press(340f, 117f);                                                                     // earned
            yield return Rest();
            Assert.AreEqual(TrophyFilter.Earned, Page.Filter);
            Assert.AreEqual(40, Page.List.Count);
            Press(450f, 117f);                                                                     // not yet
            yield return Rest();
            Assert.AreEqual(TrophyFilter.NotYet, Page.Filter);
            Assert.AreEqual(40, Page.List.Count);
            Assert.AreEqual(41, Page.List[0].Number);
            Press(230f, 117f);                                                                     // everything
            yield return Rest();
            Assert.AreEqual(80, Page.List.Count);

            for (int i = 0; i < 8; i++)
            {
                Press(174f + 40f + i % 4 * 81f, 130f + 40f + i / 4 * 138f);
                yield return Rest();
                Assert.AreEqual(i + 1, Page.Chosen);
                Assert.AreEqual(TrophyList.Get(i + 1).Name, Said("Name"));
                Assert.AreEqual(TrophyList.Get(i + 1).Tale, Said("Tale"));
                Assert.AreEqual("on" + (i + 1), Seen(Sheet.Find("Shown/Art")));
            }

            bool asked = false;
            Page.ProgressAsked += () => asked = true;
            Press(70f, 12f);                                                                       // the other pennant
            yield return null;
            Assert.IsTrue(asked);
            Assert.IsFalse(Page.IsOpen);
            Assert.IsTrue(trial.Progress.IsOpen);
            trial.Progress.Show(false);
            Page.Open(true);
            yield return Rest();
            Press(713f, 29f);                                                                      // X
            Assert.IsFalse(Page.IsOpen);
            Assert.IsFalse(MenuPause.Held);
        }

        [UnityTest]
        public IEnumerator TheWall_IsScrolled_ByWheel_ByHand_AndByKnob_AndEveryTrophyIsReached()
        {
            trial.Player.First(80);
            Page.Open();
            yield return Rest();
            Assert.AreEqual(20 * 138 - 280 + 2, Page.Most, .01f);
            var view = Sheet.Find("View").gameObject;
            var wheel = new PointerEventData(EventSystem.current) { scrollDelta = new Vector2(0f, -1f) };
            var met = new HashSet<string>();
            for (int i = 0; i < 60; i++)
            {
                foreach (Transform niche in Niches) met.Add(Seen(niche.Find("Art")));
                ExecuteEvents.ExecuteHierarchy(Niches.First().Find("Niche").gameObject, wheel, ExecuteEvents.scrollHandler);
                Page.Settle();
            }

            Assert.AreEqual(Page.Most, Page.Scrolled, .01f, "The wheel comes to the end and stays there.");
            Assert.AreEqual(80, met.Count, "Some trophies never came into sight.");
            var hand = new PointerEventData(EventSystem.current) { delta = new Vector2(0f, -300f) };
            ExecuteEvents.Execute(view, hand, ExecuteEvents.beginDragHandler);
            ExecuteEvents.Execute(view, hand, ExecuteEvents.dragHandler);
            Assert.Less(Page.Scrolled, Page.Most, "Pulled down, the wall comes down.");
            ExecuteEvents.Execute(view, hand, ExecuteEvents.endDragHandler);
            Page.Settle();
            hand.delta = new Vector2(0f, 5000f);
            ExecuteEvents.Execute(Sheet.Find("Knob").gameObject, hand, ExecuteEvents.dragHandler);
            Page.Settle();
            Assert.AreEqual(0f, Page.Scrolled, .01f, "The knob pushed up shows the first ones.");

            Page.Pick(1);
            for (int i = 0; i < 19; i++) Page.Walk(4);
            Page.Settle();
            Assert.AreEqual(77, Page.Chosen);
            Assert.IsTrue(Niches.Any(n => Seen(n.Find("Art")) == "on77"), "The wall comes along with the keys.");
        }

        [UnityTest]
        public IEnumerator AHiddenOne_TellsNothing_UntilItIsEarned()
        {
            trial.Player.First(0);
            trial.Player.Set(75, 9);
            Page.Open();
            Page.Choose(10, TrophyFilter.Everything);
            Page.Pick(75);
            yield return Rest();
            var words = Page.Canvas.GetComponentsInChildren<Text>(true).Select(t => t.text).ToArray();
            foreach (Trophy one in TrophyList.All.Where(t => t.Hidden))
            {
                CollectionAssert.DoesNotContain(words, one.Name);
                CollectionAssert.DoesNotContain(words, one.Tale);
            }

            Assert.AreEqual(TrophyRules.HiddenName, Said("Name"));
            Assert.AreEqual("veil10", Seen(Sheet.Find("Shown/Art")));
            Assert.IsFalse(Sheet.Find("WayWords").GetComponent<Text>().enabled);
            trial.Player.Earn(75);                                                                 // while the page lies open
            yield return Rest();
            Assert.AreEqual(TrophyList.Get(75).Name, Said("Name"));
            Assert.AreEqual("on75", Seen(Sheet.Find("Shown/Art")));
            Assert.AreEqual("1 / 80 · 1%", Said("Total"));
        }

        [UnityTest]
        public IEnumerator ACountedOne_ShowsItsWay()
        {
            trial.Player.First(0);
            trial.Player.Set(3, 250);
            Page.Open();
            Page.Pick(3);
            yield return Rest();
            Assert.AreEqual("250 / 1,000", Said("WayWords"));
            Assert.AreEqual(.25f, Sheet.Find("WayFlow").GetComponent<Image>().fillAmount, .01f);
            Transform niche = Niches.First(n => Seen(n.Find("Art")) == "off3");
            Assert.AreEqual(.25f, niche.Find("Flow").GetComponent<Image>().fillAmount, .02f);
            Page.Pick(1);
            yield return Rest();
            Assert.IsFalse(Sheet.Find("WayFlow").GetComponent<Image>().enabled, "The first coin is earned at one stroke.");
        }

        [UnityTest]
        public IEnumerator InEveryWindow_TheWholePageIsSeen([Values("1280x720", "1920x1080", "1024x768", "1600x1200", "2560x1080", "3440x1440", "800x600", "2560x1440")] string size)
        {
            string[] p = size.Split('x');
            int wide = int.Parse(p[0]), high = int.Parse(p[1]);
            yield return Window(1280, 720);
            trial.Player.Some(40);
            Page.Open();
            Page.Choose(5, TrophyFilter.Everything);
            yield return Window(wide, high);                                                       // the window changes while the page lies open
            yield return Rest();
            Assert.AreEqual(5, Page.Group, "The group stays chosen.");
            var screen = new Rect(-1f, -1f, wide + 2f, high + 2f);
            foreach (string part in new[] { "Leaf", "Close", "TrophiesTab", "ProgressTab", "Title", "Group10", "Name", "Knob" })
            {
                Rect at = On(Page.Canvas, (RectTransform)Sheet.Find(part));
                Assert.IsTrue(screen.Contains(at.min) && screen.Contains(at.max), $"{part} at {at} is not in {size}.");
            }

            Rect leaf = On(Page.Canvas, (RectTransform)Sheet.Find("Leaf"));
            Assert.AreEqual(736f / 440f, leaf.width / leaf.height, .01f);
            Assert.Greater(Mathf.Max(leaf.width / wide, leaf.height / high), .6f, "It is too small to be read.");
            foreach (int number in new[] { 2, 1, 80 })
            {
                trial.Toast.Forget();
                trial.Toast.Tell(number);
                yield return null;
                yield return null;
                for (int i = 0; i < 20; i++) trial.Toast.Move(.05f);
                Rect at = On(trial.Toast.Canvas, trial.Toast.Board);
                Assert.IsTrue(screen.Contains(at.min) && screen.Contains(at.max), $"The notice at {at} is not in {size}.");
            }
        }

        [UnityTest]
        public IEnumerator OpenedAndClosed_AgainAndAgain_NothingIsLeftBehind()
        {
            trial.Player.Some(40);
            yield return Window(1280, 720);
            Page.Open();
            yield return Rest();
            Page.Close();
            yield return null;
            int things = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, sprites = Resources.FindObjectsOfTypeAll<Sprite>().Length, sheets = Resources.FindObjectsOfTypeAll<Texture2D>().Length;
            for (int i = 0; i < 30; i++)
            {
                Page.Open(i % 2 == 0);
                Page.Choose(i % 11, (TrophyFilter)(i % 3));
                if (Page.List.Count > 0) Page.Pick(Page.List[i % Page.List.Count].Number);
                yield return null;
                if (i % 10 == 9) yield return Window(i % 20 == 9 ? 1920 : 1280, i % 20 == 9 ? 1080 : 720);
                Page.Close();
                Page.Close();
                Assert.IsFalse(MenuPause.Held);
            }

            Page.Choose(0, TrophyFilter.Everything);
            yield return null;
            yield return null;
            int now = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            Assert.Less(now - things, 24, "Things are left behind.");
            Assert.LessOrEqual(Resources.FindObjectsOfTypeAll<Sprite>().Length - sprites, 260, "A picture is cut out of its sheet once.");
            Assert.LessOrEqual(Resources.FindObjectsOfTypeAll<Texture2D>().Length - sheets, 6);
        }

        /// <summary>A spark belongs to the trophy it was lit on: it does not wait for the next opening, when its picture would be a white square, and no other trophy inherits it.</summary>
        [UnityTest]
        public IEnumerator ASpark_GoesOut_WithItsTrophy()
        {
            trial.Player.First(40);
            IEnumerable<Image> Sparks() => Sheet.GetComponentsInChildren<Image>(true).Where(i => i.name == "Spark");
            for (int round = 0; round < 6; round++)
            {
                Page.Open();
                Page.Choose(0, TrophyFilter.Everything);
                for (int i = 0; i < 400 && (i < 120 || !Sparks().Any()); i++) Page.Move(.02f);
                Assert.IsTrue(Sparks().Any(), "No spark was lit at all, so this test would prove nothing.");
                if (round % 2 == 0)
                {
                    Page.Close();
                    yield return null;
                    Page.Open();
                }
                else Page.Choose(10, TrophyFilter.Everything);                                     // nothing of this group is earned

                Page.Move(.02f);
                yield return null;
                foreach (Image spark in Sparks())
                {
                    Assert.IsTrue(spark.sprite, "A spark of the last opening is left as a white square.");
                    Assert.AreEqual("niche-on", Seen(spark.transform.parent.Find("Niche")), "A trophy that is not earned has inherited a spark.");
                }

                Page.Close();
                yield return null;
            }
        }

        // ---- the notices ------------------------------------------------------------------------------------------------------------------

        private IEnumerator Until(System.Func<bool> so, float seconds)
        {
            float end = Time.unscaledTime + seconds;
            while (!so() && Time.unscaledTime < end) yield return null;
            Assert.IsTrue(so(), "It did not come.");
        }

        [UnityTest]
        public IEnumerator Three_AreToldOneAfterTheOther_AndAreGoneThen()
        {
            trial.Player.First(1);
            trial.Earn(2, 3, 4);
            trial.Earn(2);
            var told = new List<int>();
            float end = Time.unscaledTime + 14f;
            while (Time.unscaledTime < end && (told.Count < 3 || trial.Toast.IsUp))
            {
                if (trial.Toast.IsUp && (told.Count == 0 || told[^1] != trial.Toast.Now.First.Number)) told.Add(trial.Toast.Now.First.Number);
                yield return null;
            }

            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, told);
            Assert.IsFalse(trial.Toast.IsUp);
            Assert.AreEqual(0, trial.Toast.Flakes);
        }

        [UnityTest]
        public IEnumerator Many_ShareANotice_AndNothingOfItCatchesTheMouse()
        {
            trial.Player.First(0);
            trial.Earn(trial.Missing(12));
            yield return Until(() => trial.Toast.IsUp, 1f);
            Assert.AreEqual(12, trial.Toast.Now.About.Count);
            Assert.IsTrue(trial.Toast.Canvas.GetComponentsInChildren<Text>().Any(t => t.text == "12 Trophies Earned!"));
            Assert.IsNull(trial.Toast.Canvas.GetComponent<GraphicRaycaster>());
            Assert.IsFalse(trial.Toast.Canvas.GetComponent<CanvasGroup>().blocksRaycasts);
            Assert.IsFalse(MenuPause.Held, "The game goes on.");
            Page.Open();
            yield return Rest();
            Press(90f, 74f);                                                                       // under a notice the page is pressed as ever
            Assert.IsTrue(trial.Toast.IsUp);
        }

        [UnityTest]
        public IEnumerator TheLast_RainsGold_AndEndsByItself()
        {
            trial.Player.First(79);
            trial.Earn(80);
            yield return Until(() => trial.Toast.IsUp, 1f);
            Assert.AreEqual(TrophyShow.Last, trial.Toast.Now.Show);
            Assert.AreEqual(TrophySounds.Last, TrophySounds.Heard);
            int most = 0;
            float end = Time.unscaledTime + 12f;
            while (trial.Toast.IsUp && Time.unscaledTime < end)
            {
                most = Mathf.Max(most, trial.Toast.Flakes);
                yield return null;
            }

            Assert.IsFalse(trial.Toast.IsUp);
            Assert.Greater(most, 12);
            Assert.Less(most, 90, "So much at once would be felt.");
        }

        [UnityTest]
        public IEnumerator WithLessMotion_NothingFliesAndNothingSprings()
        {
            trial.Calm(true);
            trial.Player.First(79);
            Page.Open();
            yield return null;
            Assert.AreEqual(Vector3.one, Sheet.localScale);
            foreach (Transform niche in Niches) Assert.AreEqual(Vector3.one, niche.localScale);
            Page.ScrollTo(900f);
            Assert.AreEqual(900f, Page.Scrolled, .01f, "It is there at once.");
            Page.Close();
            trial.Earn(80);
            yield return Until(() => trial.Toast.IsUp, 1f);
            Vector2 first = trial.Toast.Board.anchoredPosition;
            for (int i = 0; i < 30; i++)
            {
                trial.Toast.Move(.05f);
                Assert.AreEqual(first, trial.Toast.Board.anchoredPosition);
                Assert.AreEqual(0, trial.Toast.Flakes);
            }
        }

        // ---- words, pictures and sounds ---------------------------------------------------------------------------------------------------

        /// <summary>Every name and every line in every language has room where it stands; where the letters become smaller, they stay readable.</summary>
        [UnityTest]
        public IEnumerator InEveryLanguage_TheWordsHaveRoom([ValueSource(nameof(Codes))] string code)
        {
            trial.Player.First(80);
            yield return Window(1920, 1080);
            Page.Open();
            GameLanguage.Speak(System.Array.FindIndex(GameLanguage.All, l => l.Code == code));
            yield return Rest();
            var wrong = new List<string>();
            Text niche = Niches.First().Find("Name").GetComponent<Text>(), name = Sheet.Find("Name").GetComponent<Text>(), tale = Sheet.Find("Tale").GetComponent<Text>();
            foreach (Trophy one in TrophyList.All)
            {
                Fits(niche, one.Name, .7f, wrong);
                Fits(name, one.Name, .7f, wrong);
                Fits(tale, one.Tale, .75f, wrong);
            }

            Fits(tale, TrophyRules.HiddenTale, .75f, wrong);
            Fits(niche, TrophyRules.HiddenName, .7f, wrong);
            Text row = Sheet.Find("Group3/Name").GetComponent<Text>(), head = Sheet.Find("HeadName").GetComponent<Text>(), group = Sheet.Find("GroupName").GetComponent<Text>();
            foreach (string one in TrophyList.Short) Fits(row, one, .7f, wrong);
            foreach (string one in TrophyList.Full) Fits(group, one, .7f, wrong);
            for (int g = 0; g <= 10; g++)
            {
                Page.Choose(g, TrophyFilter.Everything);
                Fits(head, head.text, .6f, wrong);
            }

            for (int g = 0; g <= 10; g++)                                                          // the name of a group ends where its number begins
            {
                Text name0 = Sheet.Find($"Group{g}/Name").GetComponent<Text>(), count = Sheet.Find($"Group{g}/Count").GetComponent<Text>();
                float ends = name0.rectTransform.anchoredPosition.x + name0.rectTransform.rect.xMax, begins = count.rectTransform.anchoredPosition.x + count.rectTransform.rect.xMax - count.preferredWidth;
                if (ends > begins) wrong.Add($"Group{g}: the name may reach to {ends:0.0} and the number begins at {begins:0.0}");
            }

            Text title = Sheet.Find("Title").GetComponent<Text>();                                 // the ribbon behind it is 22 dots high between its golden lines
            if (GameLanguage.Code is "zh-Hans" or "zh-Hant" or "ja" or "ko" && title.fontSize > 18f * Sheet.sizeDelta.x / 736f + 1f) wrong.Add("The title stands out of its ribbon.");
            foreach (string chip in new[] { "Filter0", "Filter1", "Filter2" }) Fits(Sheet.Find(chip + "/Words").GetComponent<Text>(), null, .7f, wrong);
            foreach (string tab in new[] { "ProgressTab", "TrophiesTab" }) Fits(Sheet.Find(tab + "/Words").GetComponent<Text>(), null, .7f, wrong);
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }

        private static IEnumerable<string> Codes => GameLanguage.All.Select(l => l.Code);

        private static void Fits(Text text, string words, float least, List<string> wrong)
        {
            string before = text.text;
            int size = text.fontSize;
            words ??= before;
            text.text = words;
            Vector2 room = text.rectTransform.rect.size;
            float found = 0f;
            for (float share = 1f; share >= least - .001f; share -= .05f)                          // as LanguageText does it: smaller until it fits
            {
                text.fontSize = Mathf.Max(11, Mathf.RoundToInt(size * share));
                if (LanguageText.High(text) > room.y + size * .35f || Longest(text) > room.x + 1f) continue;
                found = share;
                break;
            }

            text.fontSize = size;
            text.text = before;
            if (found <= 0f) wrong.Add($"{text.transform.parent.name}/{text.name}: {GameLanguage.Drawn(words)}");
        }

        private static float Longest(Text text)
        {
            string whole = text.text;
            float most = 0f;
            string drawn = GameLanguage.Drawn(whole);
            var pen = new TextGenerator();
            foreach (string word in drawn.Split(' ', '\u200b', '\n'))
            {
                TextGenerationSettings set = text.GetGenerationSettings(Vector2.zero);
                most = Mathf.Max(most, pen.GetPreferredWidth(word, set) / text.pixelsPerUnit);
            }

            return most;
        }

        [UnityTest]
        public IEnumerator EverySound_IsThere_AndIsShort()
        {
            foreach (string name in TrophySounds.All)
            {
                AudioClip clip = TrophySounds.Clip(name);
                Assert.IsTrue(clip, name);
                Assert.Less(clip.length, name == TrophySounds.Last ? 10f : 5f, name);
            }

            trial.Player.First(0);
            Page.Open();
            Assert.AreEqual(TrophySounds.Open, TrophySounds.Heard);
            Page.Choose(3, TrophyFilter.Everything);
            Assert.AreEqual(TrophySounds.Group, TrophySounds.Heard);
            Page.Pick(18);
            Assert.AreEqual(TrophySounds.Choose, TrophySounds.Heard);
            Page.Pick(18);
            Assert.AreEqual(TrophySounds.Look, TrophySounds.Heard);
            Page.Close();
            trial.Earn(2);
            yield return Until(() => trial.Toast.IsUp, 1f);
            Assert.AreEqual(TrophySounds.Earned, TrophySounds.Heard);
            trial.Toast.Forget();
            trial.Earn(1);
            yield return Until(() => trial.Toast.IsUp, 1f);
            Assert.AreEqual(TrophySounds.Special, TrophySounds.Heard);
        }

        [UnityTest]
        public IEnumerator ItIsLight_InMemoryAndInTime()
        {
            long bytes = 0, editor = 0;
            foreach (string path in new[] { TrophyPictures.TrophyPath, TrophyPictures.HallPath })
            {
                var sheet = Resources.Load<Texture2D>(path);
                // What the finished game holds: four bytes to a dot, once. The editor's own count (beside it in the log) is twice that, because it keeps a second copy.
                Assert.AreEqual(TextureFormat.RGBA32, sheet.format, path);
                Assert.AreEqual(1, sheet.mipmapCount, path);
                bytes += sheet.width * (long)sheet.height * 4;
                editor += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(sheet);
                Assert.AreEqual(FilterMode.Point, sheet.filterMode, path);
                Assert.IsFalse(sheet.isReadable, path + " is kept twice.");
            }

            Assert.Less(bytes, 8 * 1024 * 1024);
            trial.Player.Some(40);
            yield return Window(1920, 1080);
            var clock = System.Diagnostics.Stopwatch.StartNew();
            Page.Open();
            double open = clock.Elapsed.TotalMilliseconds;
            yield return Rest();
            clock.Restart();
            for (int i = 0; i < 200; i++) Page.Move(.016f);
            double each = clock.Elapsed.TotalMilliseconds / 200;
            clock.Restart();
            for (int i = 0; i < 100; i++) Page.ScrollTo(i * 24f, true);
            double scroll = clock.Elapsed.TotalMilliseconds / 100;
            Debug.Log($"TROPHIES pictures {bytes / 1048576f:0.0} MB (the editor counts {editor / 1048576f:0.0}), open {open:0.0} ms, a frame {each:0.000} ms, scrolling {scroll:0.000} ms");
            Assert.Less(each, 1.5, "A sixtieth of a second has 16 ms.");
            Assert.Less(scroll, 3.0);
        }
    }
}
#endif
