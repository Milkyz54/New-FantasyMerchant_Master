using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Pearlmere;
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
    /// A game saved by a newer version (owner 2027-01-01): this one does not open it, changes no letter of it, says so on the title page, and lets only a new game
    /// that the player has agreed to take its place.
    /// </summary>
    public sealed class NewerGameTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Main = "FantasyMerchant.SaveFile", Old = Main + ".OldSlot", Active = Main + ".ActiveSlot", Kept = Main + ".Profile.v1", Broken = Main + ".Unreadable",
            Pending = "FantasyMerchant.PendingNewProfile.v1", Newer = "9.9.9";

        private readonly List<GameObject> made = new();
        private Dictionary<string, string> before;

        [Serializable]
        private sealed class Envelope
        {
            public int version;
            public string dataJson, signature;
        }

        private static IEnumerable<string> Keys => ((List<string>)typeof(OnboardingEntrySaveSlotBridge).GetMethod("ProfileKeys", Any).Invoke(null, null))
            .Concat(new[] { Main, Old, Active, Kept, Broken, Pending, Main + ".OnDisk.v1" });

        private static string Stored() => string.Join("\n", new[] { Main, Old, Active, Kept, Broken, Pending }.Select(key => key + "=" + (PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : "-")));

        private static string Sealed(string record, int version = 2)
        {
            string seal = (string)typeof(SaveSystem).GetMethod("ComputeSignature", Any).Invoke(null, new object[] { record });
            return JsonUtility.ToJson(new Envelope { version = version, dataJson = record, signature = seal });
        }

        private static string Written(int gold, string by, int record = 1) => Sealed(JsonUtility.ToJson(new GameSaveFile { saveDataVersion = record, gold = gold, isFirstSession = false, savedByGame = by }));

        [SetUp]
        public void Begin()
        {
            // EnterPlayMode reruns SetUp after startup recovery. Keep the restarted profile intact.
            if (EditorApplication.isPlaying) return;
            before = Keys.Distinct().ToDictionary(key => key, key => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null);
            foreach (string key in before.Keys) PlayerPrefs.DeleteKey(key);
            SaveFileOnDiskTests.Wipe();
        }

        [TearDown]
        public void End()
        {
            foreach (GameObject one in made) Object.DestroyImmediate(one);
            made.Clear();
            SaveFileOnDiskTests.Wipe();
            if (before == null) return;                                             // the game was really started, and scripts were loaded anew
            foreach (var one in before)
                if (one.Value == null) PlayerPrefs.DeleteKey(one.Key);
                else PlayerPrefs.SetString(one.Key, one.Value);
            PlayerPrefs.Save();
        }

        private T Make<T>() where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            made.Add(go);
            T one = go.AddComponent<T>();
            typeof(T).GetMethod("Awake", Any)?.Invoke(one, null);
            return one;
        }

        [TestCase("9.9.9", true)]
        [TestCase("next patch", true)]
        [TestCase("ten minor versions later", true)]
        [TestCase("current", false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        [TestCase("the day after tomorrow", false)]
        public void OnlyAHigherVersionIsNewer(string version, bool newer)
        {
            var current = Version.Parse(Application.version);
            if (version == "current") version = Application.version;
            if (version == "next patch") version = $"{current.Major}.{current.Minor}.{current.Build + 1}";
            if (version == "ten minor versions later") version = $"{current.Major}.{current.Minor + 10}.0";
            Assert.AreEqual(newer, NewerGame.Is(version));
        }

        [Test]
        public void TheSaveSaysWhoWroteIt()
        {
            Assert.IsTrue(NewerGame.Wrote(Written(5, Newer)), "a newer game");
            Assert.IsTrue(NewerGame.Wrote(Written(5, Application.version, 2)), "another record");
            Assert.IsTrue(NewerGame.Wrote("{\"version\":3}"), "an envelope this game has never seen");
            foreach (string mine in new[] { Written(5, Application.version), Written(5, "0.1.0"), Written(5, null), "{\"gold\":5}", "{\"version\":2}", "{}", "{\"version\":2,\"dataJ", "", null })
                Assert.IsFalse(NewerGame.Wrote(mine), mine ?? "nothing");
        }

        [Test]
        public void EverySaveFromNowOnSaysIt()
        {
            SaveSystem save = Make<SaveSystem>();
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out GameSaveFile file));
            Assert.AreEqual(Application.version, file.savedByGame);
        }

        /// <summary>The bootstrap asks the save system straight, past every rule on the title page.</summary>
        [Test]
        public void TheSaveSystemItself_LeavesItClosed()
        {
            LedgerSystem ledger = Make<LedgerSystem>();
            SaveSystem save = Make<SaveSystem>();
            save.Initialize(ledger, null, null);
            foreach ((string raw, int gold) in new[] { (Written(1250, Application.version), 1250), (Written(1250, null), 1250), (Written(1250, Newer), 77), ("{\"version\":3,\"box\":\"1250\"}", 77) })
            {
                ledger.SetStartingGold(77);
                ledger.Initialize();
                PlayerPrefs.SetString(Main, raw);
                save.LoadGame();
                Assert.AreEqual(gold, ledger.Gold, raw);
            }
        }

        private static void Starts()
        {
            Step(typeof(SaveFileOnDisk), "OpenWhatCameFromElsewhere");
            Step(typeof(OnboardingEntrySaveSlotBridge), "PutProfileBackBesideItsSave");
            Step(typeof(OnboardingEntrySaveSlotBridge), "RecoverInterruptedNewGame");
            Step(typeof(OnboardingEntrySaveSlotBridge), "RestoreActiveSlotIntoMainBeforeBootstrap");
            Step(typeof(SaveFileOnDisk), "CatchUp");
        }

        private static void Step(Type of, string name) => of.GetMethod(name, Any).Invoke(null, null);

        private static string House
        {
            get => PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey);
            set => PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, value);
        }

        /// <summary>The game that is stored here, as if <paramref name="version"/> had saved it: the save, the records beside it and the file.</summary>
        private static void SaidToBeOf(string version)
        {
            foreach (string key in new[] { Main, Old })
            {
                if (!PlayerPrefs.HasKey(key)) continue;
                var envelope = JsonUtility.FromJson<Envelope>(PlayerPrefs.GetString(key));
                var file = JsonUtility.FromJson<GameSaveFile>(envelope.dataJson);
                file.savedByGame = version;
                PlayerPrefs.SetString(key, Sealed(JsonUtility.ToJson(file)));
            }
            if (PlayerPrefs.HasKey(Main)) OnboardingEntrySaveSlotBridge.KeepProfileWithSave();
            SaveFileOnDiskTests.Wipe();
            if (PlayerPrefs.HasKey(Main))
            {
                // Simulate the other writer without asking this older build to validate a future format.
                var sheet = typeof(SaveFileOnDisk).GetMethod("Of", Any).Invoke(null, new object[] { PlayerPrefs.GetString(Main), PlayerPrefs.GetString(Kept) });
                typeof(SaveFileOnDisk).GetMethod("Put", Any).Invoke(null, new object[] { SaveFileOnDisk.FileName, sheet });
            }
            PlayerPrefs.Save();
        }

        private static byte[] FileNow => File.ReadAllBytes(Path.Combine(SaveFileOnDisk.Folder, SaveFileOnDisk.FileName));

        [Test]
        public void NewerLocalSlotSurvivesAnOlderFileAndUnrequestedSave()
        {
            SaveSystem save = Make<SaveSystem>();
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            string newer = Written(1234, Newer);
            PlayerPrefs.SetString(Main, newer);
            PlayerPrefs.DeleteKey(Main + ".OnDisk.v1");
            Starts();
            Assert.IsFalse(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            Assert.AreEqual(newer, PlayerPrefs.GetString(Main));
        }

        [Test]
        public void TheStepsAtTheStart_LeaveItLetterByLetter()
        {
            SaveSystem save = Make<SaveSystem>();
            House = "one bed";
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            SaidToBeOf(Newer);
            string stored = Stored();
            byte[] file = FileNow;
            Starts();
            Starts();
            Assert.IsTrue(NewerGame.Waits);
            Assert.AreEqual(stored, Stored());
            CollectionAssert.AreEqual(file, FileNow);
            SaidToBeOf(Application.version);
            Starts();
            Assert.IsFalse(NewerGame.Waits);
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _), "updated, and the game still does not open");
        }

        [Test]
        public void ANewGame_TakesItsPlaceOnlyOnceItIsSaved()
        {
            SaveSystem save = Make<SaveSystem>();
            House = "one bed";
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            SaidToBeOf(Newer);
            string newer = PlayerPrefs.GetString(Main);
            OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
            House = "the new hero's stool";
            Starts();
            Assert.IsTrue(NewerGame.Waits, "closed before the first save, and the newer game is gone");
            Assert.AreEqual(newer, PlayerPrefs.GetString(Old));

            // Updated now: everything is where it was.
            string records = PlayerPrefs.GetString(Pending), file = Path.Combine(SaveFileOnDisk.Folder, SaveFileOnDisk.FileName);
            byte[] bytes = FileNow;
            SaidToBeOf(Application.version);
            Starts();
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _));
            Assert.AreEqual("one bed", House);

            // And once more as before, but this time the new game is saved.
            PlayerPrefs.DeleteKey(Main);
            PlayerPrefs.SetString(Old, newer);
            PlayerPrefs.SetString(Pending, records);
            PlayerPrefs.SetString(Active, "new");
            Directory.CreateDirectory(SaveFileOnDisk.Folder);
            File.WriteAllBytes(file, bytes);
            Assert.IsTrue(NewerGame.Waits);
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            Starts();
            Assert.IsFalse(NewerGame.Waits, "the new game was saved, and the old one still stands in its way");
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(Path.Combine(SaveFileOnDisk.Folder, SaveFileOnDisk.ReplacedName)), "the newer file was not put aside");
        }

        /// <summary>Another machine was updated first, and its file came over (Steam Cloud). The game that lies here is older.</summary>
        [Test]
        public void ANewerFileFromElsewhere_IsNeitherOpenedNorWrittenOver()
        {
            SaveSystem save = Make<SaveSystem>();
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save));
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            string mine = PlayerPrefs.GetString(Main);
            SaidToBeOf(Newer);
            byte[] theirs = FileNow;
            PlayerPrefs.SetString(Main, mine);
            PlayerPrefs.SetString(Old, mine);
            OnboardingEntrySaveSlotBridge.KeepProfileWithSave();
            Starts();
            Assert.IsTrue(NewerGame.Waits, "played on here, the newer game would be written over");
            Assert.AreEqual(mine, PlayerPrefs.GetString(Main));
            CollectionAssert.AreEqual(theirs, FileNow);
        }

        // ---- really closed and started again

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && !StudioLogoScene.IsVisible && Object.FindFirstObjectByType<SaveSystem>() && LedgerSystem.Instance &&
            DailyCycleSystem.Instance && HeroInventorySystem.Instance && HeroProgressionSystem.Instance && HouseDecorationSystem.Instance && EventSystem.current;

        private static (int gold, int day) Now => (LedgerSystem.Instance.Gold, DailyCycleSystem.Instance.TotalDaysElapsed + 1);

        private static OnboardingTitleScreenModal Page => Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include);

        private static Button OnTitle(string field) => (Button)typeof(OnboardingTitleScreenModal).GetField(field, Any).GetValue(Page);

        private static string Hint => ((Text)typeof(OnboardingTitleScreenModal).GetField("hintText", Any).GetValue(Page)).text;

        private static Button Named(string name) => GameObject.Find(name).GetComponent<Button>();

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

        private static void SaveAndQuit()
        {
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            typeof(PauseMenuSetup).GetMethod("HandleSaveQuitPressed", Any).Invoke(Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include), null);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TheTitlePage_AsksForTheUpdate_AndTheGameWaits()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Assert.IsFalse(SaveNotice.IsOpen, "there is no game at all, and a newer one is spoken of");
            Click(OnTitle("newGameButton"));
            yield return null;
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(13);
            LedgerSystem.Instance.SetStartingGold(1730);
            LedgerSystem.Instance.Initialize();
            Assert.IsTrue(PearlMarket.TryBuy("MER_01", 480));
            Assert.AreEqual((1250, 14), Now);
            SaveAndQuit();
            Assert.IsTrue(PlayerPrefs.HasKey(Main), "Save and Quit did not write a main record");
            yield return new ExitPlayMode();
            SaidToBeOf(Newer);
            Assert.IsTrue(NewerGame.Waits, "fixture missing before the restart");

            yield return new EnterPlayMode();
            while (!Up) yield return null;
            string stored = Stored();
            Assert.IsTrue(NewerGame.Waits, $"lost future record: main={PlayerPrefs.HasKey(Main)} file={SaveFileOnDisk.HoldsNewer} old={PlayerPrefs.HasKey(Old)}");
            Assert.IsTrue(SaveNotice.IsOpen, "the game is not opened, and nobody says why");
            Assert.IsFalse(ErrorModalController.IsVisible, "the game is called damaged");
            Assert.AreNotEqual(1250, Now.gold, "the newer game was opened");
            for (int i = 1; i < GameLanguage.All.Length; i++)
            {
                GameLanguage.Speak(i);
                yield return null;
                yield return null;
                foreach (Text text in GameObject.Find(SaveNotice.PageName).GetComponentsInChildren<Text>().Where(one => one.text != "OK"))
                    Assert.AreNotEqual(text.text, GameLanguage.Drawn(text.text), GameLanguage.Code + " does not say \"" + text.text + "\"");
                foreach (string said in new[] { SaveNotice.NewerHint, SaveNotice.NewerName }) Assert.AreNotEqual(said, GameLanguage.Drawn(said), GameLanguage.Code + " does not say \"" + said + "\"");
            }
            GameLanguage.Speak(0);
            yield return null;
            Assert.AreEqual(SaveNotice.CloseName, Click(Named(SaveNotice.CloseName)));
            yield return null;
            Assert.IsFalse(SaveNotice.IsOpen);
            Assert.IsFalse(OnTitle("playOldButton").interactable, "the newer game can be opened by hand");
            Assert.AreEqual(SaveNotice.NewerHint, Hint);

            // Only the question stands between a new game and the newer one.
            Click(OnTitle("newGameButton"));
            yield return null;
            Assert.IsTrue(NewGameQuestion.IsOpen, "the newer game is replaced without a word");
            Assert.AreEqual(SaveNotice.NewerName, GameObject.Find(NewGameQuestion.OldGameName).GetComponent<Text>().text);
            Click(Named(NewGameQuestion.BackName));
            yield return null;
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible);
            Assert.AreEqual(stored, Stored(), "something was written");
            yield return new ExitPlayMode();

            // The game is updated, and everything is as it was.
            SaidToBeOf(Application.version);
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Assert.IsFalse(SaveNotice.IsOpen);
            Assert.IsTrue(OnTitle("playOldButton").interactable);
            Click(OnTitle("playOldButton"));
            yield return null;
            Assert.AreEqual((1250, 14), Now);
            Assert.AreEqual(1, HouseDecorationSystem.Instance.GetVirtualCount("MER_01"));
            yield return new ExitPlayMode();
        }
    }
}
