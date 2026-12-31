#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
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
        private static IEnumerator Look(string name, Canvas only = null, params string[] codes)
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
                for (int i = 0; i < 4; i++) yield return null;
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
        private static IEnumerator Abroad(string name, Canvas only = null) => Look(name, only, "th", "de", "ru", "ja");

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
    }
}
#endif
