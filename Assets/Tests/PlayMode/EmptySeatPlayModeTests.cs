#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The pages of The Empty Seat in the running game, with its real buttons.</summary>
    public sealed class EmptySeatPlayModeTests
    {
        private static bool Qa => Application.companyName.StartsWith("MilkyzStudioQA");

        [UnityTearDown]
        public IEnumerator LeaveTestWorld()
        {
            GameLanguage.Speak(0);
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "Main") yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterSeat"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        /// <summary>What is on the screen, for the people who look at the pictures; only in a copy made for tests.</summary>
        private static IEnumerator Look(string name, Canvas only = null, float at = -1f, params string[] codes)
        {
            if (!Qa) yield break;
            var eye = new GameObject("SeatEye").AddComponent<Camera>();
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Color.black;
            eye.depth = 90;
            var screen = new RenderTexture(1280, 720, 24);
            eye.targetTexture = screen;
            var shown = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => (only ? c == only : c.isRootCanvas) && c.enabled && c.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            foreach (var one in shown) { one.renderMode = RenderMode.ScreenSpaceCamera; one.worldCamera = eye; one.planeDistance = 2; }
            var seen = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            foreach (string code in codes.Length > 0 ? codes : new[] { "" })
            {
                // The language changes in front of the camera: a line ends where it has room on the screen it is seen on.
                if (code != "") GameLanguage.Speak(System.Array.FindIndex(GameLanguage.All, l => l.Code == code));
                // A told scene does not wait for the pictures: it is brought back to the line they are taken of.
                for (int i = 0; i < 4; i++) { if (at >= 0f) PearlStage.Jump(at); yield return null; }
                Canvas.ForceUpdateCanvases();
                eye.Render();
                var old = RenderTexture.active;
                RenderTexture.active = screen;
                seen.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                seen.Apply();
                System.IO.File.WriteAllBytes("Logs/Seat" + name + (code == "" ? "" : "-" + code) + ".png", seen.EncodeToPNG());
                RenderTexture.active = old;
            }
            if (codes.Length > 0) GameLanguage.Speak(0);
            foreach (var one in shown) if (one) one.renderMode = RenderMode.ScreenSpaceOverlay;
            eye.targetTexture = null;
            Object.Destroy(eye.gameObject);
            Object.Destroy(screen);
            Object.Destroy(seen);
        }

        /// <summary>The same picture in the languages with the most and the tallest letters.</summary>
        private static IEnumerator Abroad(string name, Canvas only = null, float at = -1f) => Look(name, only, at, "th", "de", "ru", "ja");

        private static string Words(string node) => GameObject.Find(node)?.GetComponent<Text>().text ?? string.Empty;

        [UnityTest]
        public IEnumerator TheOpening_TellsOfTheChairs_AndTheLetterLiesStillWhileOneWonders()
        {
            float before = Time.timeScale;
            IntroStoryModal.Show();
            yield return null;
            var story = Object.FindFirstObjectByType<IntroStoryModal>();
            var stage = Object.FindFirstObjectByType<IntroStoryStage>();
            try
            {
                Assert.AreEqual(0f, Time.timeScale);
                foreach (StoryPage page in IntroStoryRules.Pages)
                {
                    float until = Time.realtimeSinceStartup + 4f;
                    while (IntroStoryModal.IsVisible && IntroStoryRules.Pages[IntroStoryModal.PageIndex].Id != page.Id && Time.realtimeSinceStartup < until) yield return null;
                    Assert.AreEqual(page.Id, IntroStoryRules.Pages[IntroStoryModal.PageIndex].Id);
                    if (page.Sound != null) Assert.AreEqual(page.Sound, SoundHost.LastNoise, page.Id);
                    float age = stage.Age;
                    yield return new WaitForSecondsRealtime(.7f);
                    story.Next();
                    yield return null; yield return null;
                    Assert.IsTrue(IntroStoryModal.PageFullyTold, page.Id);
                    if (page.Id == "asked")
                    {
                        Assert.Greater(age, .6f, "the letter was drawn anew");
                        Assert.AreEqual(0f, story.GetComponentsInChildren<Image>(true).First(i => i.name == "Veil").color.a, "it went dark in between");
                    }
                    if (page.Id is "chairs" or "letter" or "asked") yield return Look("Opening_" + page.Id);
                    if (page.Id is "chairs" or "asked") yield return Abroad("Opening_" + page.Id);
                    if (page.Id == "home") break;
                    story.Next();
                    yield return null;
                }
            }
            finally
            {
                if (story) Object.Destroy(story.gameObject);
                Time.timeScale = before;
            }
            yield return null;
        }

        /// <summary>The five scenes of Pearlmere from beginning to end: every line in its turn, no picture left out, and the game goes on after them.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheScenesOfPearlmere_AreToldToTheirEnd()
        {
            var looks = new (string Id, float[] At)[]
            {
                (PearlSeat.Shoal, new[] { 1.6f, 2.72f, 4.6f, 7.6f }), (PearlSeat.Chair, new[] { .7f, 4.6f }), (PearlSeat.Pan, new[] { .8f, 2.2f, 3f, 7f }),
                (PearlSeat.Cold, new[] { 1.2f, 4.5f }), (PearlSeat.Warm, new[] { 1.7f, 4f }),
            };
            CollectionAssert.AreEquivalent(PearlSeat.All, looks.Select(one => one.Id));
            yield return ToldToTheEnd(looks);
        }

        /// <summary>The page that closes the chapter: the wagon on the map, a ring, a night, another ring, and a paper that is folded.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheLastPage_IsToldToItsEnd()
        {
            var lines = PearlScene.Of(PearlSeat.Rings).Lines;
            yield return ToldToTheEnd(new[]
            {
                (PearlSeat.Rings, new[]
                {
                    1.2f, lines[3].From + 2f, lines[4].From + 1.4f, lines[5].From + 2f, lines[5].To, lines[7].To, lines[10].From + 3.9f, lines[10].To - .2f, lines[11].From + 1.5f,
                    lines[12].From + 3f, lines[13].To, lines[14].To + 1f,
                }),
            });
        }

        /// <summary>The seven of Pawprint Harbor, in the same way, for him and for her.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheScenesOfTheHarbor_AreToldToTheirEnd()
        {
            var looks = new (string Id, float[] At)[]
            {
                (PawSeat.Shop, new[] { .4f, 1.6f, 13f }), (PawSeat.Cloth, new[] { .2f, 1.6f, 4f }), (PawSeat.Crate, new[] { 3f, 13f }), (PawSeat.Paper, new[] { .3f, 4f, 13.6f }),
                (PawSeat.Lap, new[] { 1f, 4f }), (PawSeat.Joke, new[] { 1f, 3f, 7f }), (PawSeat.Bowl, new[] { .6f, 1.8f, 3.2f, 4.6f }),
            };
            CollectionAssert.AreEquivalent(PawSeat.All, looks.Select(one => one.Id));
            var was = MerchantLook.Current;
            try
            {
                Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(1, 1, 1, 1, 2, 1, false)));
                yield return ToldToTheEnd(looks);
                Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(1, 1, 1, 1, 5, 1, true)));
                Assert.IsTrue(PearlStage.Show(PawSeat.Lap, null));
                var stage = GameObject.Find("PearlStage");
                Assert.IsTrue(stage.GetComponentsInChildren<Image>(true).Any(i => i.sprite == TaleArt.Get("pawSkirt")), "she wears a skirt");
                PearlStage.Jump(4f);
                yield return Look("paw_seat_lap_her", stage.GetComponentInChildren<Canvas>(), 4f);
                PearlStage.Close();
            }
            finally { MerchantLook.Wear(was); }
        }

        private static IEnumerator ToldToTheEnd((string Id, float[] At)[] looks)
        {
            float before = Time.timeScale;
            foreach (var (id, moments) in looks)
            {
                bool over = false;
                Assert.IsTrue(PearlStage.Show(id, () => over = true), id);
                var stage = GameObject.Find("PearlStage");
                var screen = stage.GetComponentInChildren<Canvas>();
                foreach (var image in stage.GetComponentsInChildren<Image>(true).Where(i => i.transform.parent.name == "Stage")) Assert.IsTrue(image.sprite, id + ": nothing is painted on " + image.name);
                foreach (float at in moments)
                {
                    PearlStage.Jump(at);
                    yield return null;
                    yield return Look($"{id}_{Mathf.RoundToInt(at * 10f)}", screen);
                    // The rearmost picture is just as wide as the stage and may not be pushed aside: one would see where it ends. Above and below the bars hide 25 and 44 dots.
                    if (stage.GetComponentsInChildren<Image>().FirstOrDefault(i => i.enabled && i.transform.parent.name == "Stage" && i.sprite.rect.size == new Vector2(640f, 360f)) is { } image)
                    {
                        var room = RectTransformUtility.CalculateRelativeRectTransformBounds(image.transform.parent, image.rectTransform);
                        Assert.IsTrue(room.min.x < -319.9f && room.max.x > 319.9f && room.min.y < -136f && room.max.y > 155f, $"{id} at {at}: {image.name} leaves an edge of the stage empty, {room}");
                    }
                }
                foreach (var line in PearlScene.Of(id).Lines)
                {
                    PearlStage.Jump(line.To - .2f);
                    for (int i = 0; i < 900 && Words("Words") != line.Words; i++) { PearlStage.Jump(line.To - .2f); yield return null; }
                    Assert.AreEqual(line.Words, Words("Words"), id);
                    Assert.AreEqual(PearlWords.Name(line.Who), Words("Who"), id);
                    if (line == PearlScene.Of(id).Lines.OrderBy(one => one.Words.Length).Last()) yield return Abroad(id, screen, line.To - .2f);
                }
                PearlStage.Jump(PearlStage.Length - .05f);
                float until = Time.realtimeSinceStartup + 5f;
                while (PearlStage.IsOpen && Time.realtimeSinceStartup < until) yield return null;
                Assert.IsTrue(over && !PearlStage.IsOpen, id + " does not end");
                Assert.AreEqual(before, Time.timeScale, id + " leaves the game standing still");
            }
        }

        [UnityTest]
        public IEnumerator TheCartersNews_IsAPictureAndTwoVoices_AndLeadsBackToToday()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 20; i++) yield return null;
            var world = Object.FindFirstObjectByType<DebtOpening>();
            var book = world.Book;
            var news = typeof(DebtJournal).GetField("rumorId", BindingFlags.Instance | BindingFlags.NonPublic);
            typeof(DebtJournal).GetField("rumorDay", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(book, world.Day);
            news.SetValue(book, DebtJournal.CarterRumor);
            string before = JsonUtility.ToJson(book);
            var panel = DebtJournalPanel.Open(book, null, world);
            Assert.IsNotNull(panel);
            try
            {
                void Click(string name) => panel.GetComponentsInChildren<Button>().First(b => b.name == name && b.isActiveAndEnabled).onClick.Invoke();
                yield return null;
                StringAssert.Contains("flour cart", Words("DailyHint"));
                yield return Look("Rumour_hint", panel.GetComponent<Canvas>());
                Click("DailyRumor");
                Assert.AreEqual("seat_leaves", SoundHost.LastNoise);
                yield return null;
                Assert.AreEqual("A carter", Words("Speaker"));
                yield return Look("Rumour_carter", panel.GetComponent<Canvas>());
                yield return Abroad("Rumour_carter", panel.GetComponent<Canvas>());
                Click("Next");
                yield return null;
                Assert.AreEqual("You", Words("Speaker"));
                yield return Look("Rumour_you", panel.GetComponent<Canvas>());
                Click("Next");
                yield return null;
                StringAssert.Contains("flour cart", Words("DailyHint"));
                Click("DailyRumor");
                yield return null;
                Click("Back");
                yield return null;
                StringAssert.Contains("flour cart", Words("DailyHint"));
                Assert.AreEqual(before, JsonUtility.ToJson(book), "news changes nothing in the book");
            }
            finally { panel.Close(); }
        }

        /// <summary>The pages of The Forgotten Debt that the long journey through the real doors does not come to, or comes to in one language only.</summary>
        [UnityTest]
        public IEnumerator ThePagesOfTheForgottenDebt_LeadOn_GiveNothing_AndAreTold_Once()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 20; i++) yield return null;
            var world = Object.FindFirstObjectByType<DebtOpening>();
            var book = world.Book;
            const BindingFlags inside = BindingFlags.Instance | BindingFlags.NonPublic;
            var panel = DebtJournalPanel.Open(book, null, world);
            Assert.IsNotNull(panel);
            var canvas = panel.GetComponent<Canvas>();
            void Tell(string page, params object[] with) => typeof(DebtJournalPanel).GetMethod(page, inside).Invoke(panel, with);
            void Click(string name) => panel.GetComponentsInChildren<Button>().First(b => b.name == name && b.isActiveAndEnabled).onClick.Invoke();
            bool There(string name) => panel.GetComponentsInChildren<Button>().Any(b => b.name == name && b.isActiveAndEnabled);
            string bag = JsonUtility.ToJson(book);
            try
            {
                Tell("TwoSheets");
                Assert.AreEqual("seat_pen", SoundHost.LastNoise);
                Assert.AreEqual("Valerian", Words("Speaker"));
                yield return Look("Lesson", canvas);
                yield return Abroad("Lesson", canvas);
                Click("Next"); Assert.AreEqual("You", Words("Speaker"));
                Click("Next"); StringAssert.Contains("two sheets", Words("Words"));

                Tell("OtherCuff", "Nerissa");
                Click("Next"); StringAssert.Contains("other cuff", Words("Words"));
                yield return Look("Cuff", canvas);

                Tell("RainyDay", "???");
                yield return Look("Sun", canvas);
                yield return Abroad("Sun", canvas);
                var voices = new System.Collections.Generic.List<string>();
                for (int i = 0; i < 6; i++) { voices.Add(Words("Speaker")); Click("Next"); }
                Assert.AreEqual("... ... ??? ... ??? ...", string.Join(" ", voices));
                Assert.AreEqual("seat_rain", SoundHost.LastNoise);
                yield return new WaitForSecondsRealtime(.8f);
                Assert.Greater(panel.GetComponentsInChildren<Image>().Count(i => i.name == "Drop" && i.enabled), 30, "it rains");
                yield return Look("Rain", canvas);
                Click("Next");
                yield return Abroad("Rain", canvas);
                Click("Next");
                Assert.IsTrue(There("Path1") && There("Path2") && There("Path3") && There("Leave"), "after the rain the three ways are as they were");
                Tell("RainyDay", "???");
                Assert.IsTrue(There("Path1"), "the same evening it is not told again");
                Assert.AreEqual(bag, JsonUtility.ToJson(book), "none of these pages changes the book");

                var result = typeof(FinalAccount).GetField("result", inside);
                foreach (var way in new[] { Settlement.Pay, Settlement.Town, Settlement.Sign })
                {
                    result.SetValue(book.Final, way);
                    string before = SoundHost.LastNoise;
                    Tell("FirstMorning");
                    if (way == Settlement.Pay) Assert.AreEqual("paper", SoundHost.LastNoise);
                    if (way == Settlement.Town) Assert.AreEqual("seat_scrape", SoundHost.LastNoise);
                    if (way == Settlement.Sign) Assert.AreEqual(before, SoundHost.LastNoise, "the morning with the shadow is silent");
                    yield return Look("Morning" + way, canvas);
                    if (way == Settlement.Sign)
                    {
                        var stage = panel.GetComponentsInChildren<Image>().Last(i => i.name == "Illustration");
                        Assert.AreSame(TaleArt.Get("seatShade0"), stage.sprite, "he sits, his shadow stands");
                        yield return new WaitForSecondsRealtime(2.6f);
                        Assert.AreSame(TaleArt.Get("seatShade1"), stage.sprite, "it has sat down as well");
                        yield return Look("MorningSignLater", canvas);
                    }
                    yield return Abroad("Morning" + way, canvas);
                    Click("Next");
                    yield return Look("Morning" + way + "2", canvas);
                    yield return Abroad("Morning" + way + "2", canvas);
                    Click("Next");
                    Assert.IsTrue(There("Replay"), way + " leads to the page of the closed account");
                }
                result.SetValue(book.Final, Settlement.None);
            }
            finally { panel.Close(); }
        }
    }
}
#endif
