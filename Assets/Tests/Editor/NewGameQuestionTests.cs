using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// What stands between the button "New Game" and the old game. The game is really closed and started again, and every button is pressed where it lies on the
    /// screen: what covers it gets the press instead. Everything stored is wiped first, so this runs only in a copy of the project with a company name of its own.
    /// </summary>
    public sealed class NewGameQuestionTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly string[] Stores = { "FantasyMerchant.SaveFile", "FantasyMerchant.SaveFile.OldSlot", "FantasyMerchant.SaveFile.ActiveSlot", "FantasyMerchant.SaveFile.Profile.v1", "FantasyMerchant.PendingNewProfile.v1" };

        private static readonly int StartingGold = (int)typeof(GameBootstrapper).GetField("DefaultPlayStartingGold", Any).GetRawConstantValue();

        private static OnboardingTitleScreenModal Page => Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include);

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && !StudioLogoScene.IsVisible && Object.FindFirstObjectByType<SaveSystem>() && LedgerSystem.Instance &&
            DailyCycleSystem.Instance && HeroInventorySystem.Instance && HeroProgressionSystem.Instance && EventSystem.current;

        private static (int gold, int day) Now => (LedgerSystem.Instance.Gold, DailyCycleSystem.Instance.TotalDaysElapsed + 1);

        private static string Written(int day, int gold) => "Day " + day + " · " + gold.ToString("N0") + " G";

        private static string Which => GameObject.Find(NewGameQuestion.OldGameName).GetComponent<Text>().text;

        private static string Stored() => string.Join("\n", Stores.Select(key => key + "=" + (PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : "-")));

        private static Button OnTitle(string field) => (Button)typeof(OnboardingTitleScreenModal).GetField(field, Any).GetValue(Page);

        private static Button InQuestion(string name) => GameObject.Find(name).GetComponent<Button>();

        /// <summary>A click in the middle of the button. Says what took it.</summary>
        private static string Click(Button button)
        {
            Canvas.ForceUpdateCanvases();
            var place = (RectTransform)button.transform;
            var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = place.TransformPoint(place.rect.center) };
            var under = new List<RaycastResult>();
            EventSystem.current.RaycastAll(click, under);
            Assert.IsNotEmpty(under, "nothing at all lies at " + button.name);
            GameObject taker = ExecuteEvents.GetEventHandler<IPointerClickHandler>(under[0].gameObject);
            if (!taker) return string.Empty;
            ExecuteEvents.Execute(taker, click, ExecuteEvents.pointerClickHandler);
            return taker.name;
        }

        private static IEnumerator PressEscape()
        {
            var menu = Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include);
            object watch = typeof(PauseMenuSetup).GetField("watch", Any).GetValue(menu);
            watch.GetType().GetMethod("Note", Any).Invoke(watch, null);
            typeof(PauseMenuSetup).GetMethod("Escape", Any).Invoke(menu, null);
            yield return null;
            yield return null;
        }

        private static void SaveAndQuit()
        {
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            typeof(PauseMenuSetup).GetMethod("HandleSaveQuitPressed", Any).Invoke(Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include), null);
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _), "nothing was saved");
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TheOldGame_IsAskedAbout_AndStaysUntilTheNewOneIsSaved()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            SaveFileOnDiskTests.Wipe();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.IsFalse(NewGameQuestion.IsOpen, "there is no old game to ask about");
            Assert.IsFalse(OnboardingTitleScreenModal.IsVisible, "the first game of all does not start at once");
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(13);
            LedgerSystem.Instance.SetStartingGold(1250);
            LedgerSystem.Instance.Initialize();                    // only now it is the gold the old game has
            Assert.AreEqual((1250, 14), Now);
            SaveAndQuit();
            yield return new ExitPlayMode();

            // Asked, and nothing happens before the answer.
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            string before = Stored();
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.IsTrue(NewGameQuestion.IsOpen, "the old game is replaced without a word");
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible, "the new game has begun before the answer");
            Assert.AreEqual(Written(14, 1250), Which);
            foreach (string covered in new[] { "newGameButton", "playOldButton" }) Assert.IsEmpty(Click(OnTitle(covered)), "the title can still be pressed through the question, so a double click answers it");
            Assert.IsTrue(NewGameQuestion.IsOpen && OnboardingTitleScreenModal.IsVisible);

            // Every language says it, within the window.
            for (int i = 0; i < GameLanguage.All.Length; i++)
            {
                GameLanguage.Speak(i);
                yield return null;
                yield return null;
                foreach (Text text in GameObject.Find(NewGameQuestion.PageName).GetComponentsInChildren<Text>())
                {
                    string drawn = GameLanguage.Drawn(text.text);
                    if (i > 0) Assert.AreNotEqual(text.text, drawn, GameLanguage.Code + " does not say \"" + text.text + "\"");
                }
            }
            GameLanguage.Speak(0);
            yield return null;

            // Back, and the Esc key: as if nothing had been pressed.
            Assert.AreEqual(NewGameQuestion.BackName, Click(InQuestion(NewGameQuestion.BackName)));
            yield return null;
            Assert.IsFalse(NewGameQuestion.IsOpen);
            Assert.IsNull(GameObject.Find(NewGameQuestion.PageName), "the question still lies there");
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible);
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.IsTrue(NewGameQuestion.IsOpen, "it is asked only once");
            yield return PressEscape();
            Assert.IsFalse(NewGameQuestion.IsOpen, "Esc does not close it");
            Assert.IsFalse(SettingsWindow.IsOpen || PauseMenuSetup.IsOpen, "one press did two things");
            Assert.AreEqual(before, Stored(), "only asking has changed what is stored");
            Assert.AreEqual((1250, 14), Now);

            // The answer is yes, but the game is closed before the new one was ever saved.
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.AreEqual(NewGameQuestion.StartName, Click(InQuestion(NewGameQuestion.StartName)));
            yield return null;
            Assert.IsFalse(NewGameQuestion.IsOpen || OnboardingTitleScreenModal.IsVisible, "the new game does not begin");
            Assert.AreEqual((StartingGold, 1), Now);
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.AreEqual(Written(14, 1250), Which, "the old game went before the new one was saved");
            Click(InQuestion(NewGameQuestion.StartName));
            yield return null;
            SaveAndQuit();
            yield return new ExitPlayMode();

            // Now it is the new one that would be replaced.
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.AreEqual(Written(1, StartingGold), Which);
            yield return new ExitPlayMode();
        }
    }
}
