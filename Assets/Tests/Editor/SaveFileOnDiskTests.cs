using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The kept game as a file (plan §11.5). What is in it, when it is opened, and what a full disk, a power cut, a damaged file or a second machine may cost
    /// the player: nothing. Runs only in the folder that belongs to the tests.
    /// </summary>
    public sealed class SaveFileOnDiskTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private const string Main = "FantasyMerchant.SaveFile", Old = Main + ".OldSlot", Kept = Main + ".Profile.v1", Known = Main + ".OnDisk.v1", Temp = "save.tmp";
        private const string Ring = "RG-MC01", Bench = "MER_01", Merchant = "HR000";

        private static readonly string[] OfTheMachine =
            { "FantasyMerchant_Sound_v1", "FantasyMerchant_MiniMap_v1", "FantasyMerchant_CameraZoom_v1", "FantasyMerchant.Shortcuts.v1", "FantasyMerchant_Language_v1", "FantasyMerchant_ReduceMotion_v1" };

        private readonly List<GameObject> made = new();
        private Dictionary<string, string> before;
        private SaveSystem save;
        private LedgerSystem ledger;

        [Serializable]
        private sealed class Page
        {
            public string game, save, records;
        }

        [Serializable]
        private sealed class Envelope
        {
            public int version;
            public string dataJson, signature;
        }

        private static IEnumerable<string> Keys => ((List<string>)typeof(OnboardingEntrySaveSlotBridge).GetMethod("ProfileKeys", Any).Invoke(null, null))
            .Concat(new[] { Main, Old, Kept, Known, Main + ".ActiveSlot", Main + ".Unreadable", "FantasyMerchant.PendingNewProfile.v1" });

        private static string At(string name) => Path.Combine(SaveFileOnDisk.Folder, name);

        internal static void Wipe()
        {
            if (Directory.Exists(SaveFileOnDisk.FolderOfTests)) Directory.Delete(SaveFileOnDisk.FolderOfTests, true);
        }

        /// <summary>Windows installed anew: what was not in a file is gone.</summary>
        private static void Lose()
        {
            foreach (string key in Keys) PlayerPrefs.DeleteKey(key);
        }

        [SetUp]
        public void Begin()
        {
            // EnterPlayMode reruns SetUp after startup recovery. Keep the restarted profile intact.
            if (EditorApplication.isPlaying) return;
            Assert.AreEqual(SaveFileOnDisk.FolderOfTests, SaveFileOnDisk.Folder, "the tests would write into the folder of a real game");
            before = Keys.Concat(OfTheMachine).Append(HouseDecorationSaveBridge.PlayerPrefsKey + ".Unreadable").Distinct().ToDictionary(key => key, key => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null);
            Lose();
            Wipe();
        }

        [TearDown]
        public void End()
        {
            foreach (GameObject one in made) Object.DestroyImmediate(one);
            made.Clear();
            Wipe();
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

        private static string House => PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey);

        private string Saved(int gold, string furniture)
        {
            if (!save)
            {
                ledger = Make<LedgerSystem>();
                save = Make<SaveSystem>();
                save.Initialize(ledger, null, null);
            }
            ledger.SetStartingGold(gold);
            ledger.Initialize();
            PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, furniture);
            Assert.IsTrue(SaveSystemErrorNotifyBridge.TrySaveGame(save), "the save itself failed");
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            Assert.AreEqual(gold, Gold(PlayerPrefs.GetString(Main)));
            return PlayerPrefs.GetString(Main);
        }

        private static int Gold(string main)
        {
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseRaw(main, out GameSaveFile file));
            return file.gold;
        }

        private static Page In(string name) => JsonUtility.FromJson<Page>(File.ReadAllText(At(name)));

        private static void Step(Type of, string name) => of.GetMethod(name, Any).Invoke(null, null);

        /// <summary>The steps of a start, in the order of Unity: what this machine opens then.</summary>
        private static (int gold, string house) Opens()
        {
            Step(typeof(SaveFileOnDisk), "OpenWhatCameFromElsewhere");
            Step(typeof(OnboardingEntrySaveSlotBridge), "PutProfileBackBesideItsSave");
            Step(typeof(OnboardingEntrySaveSlotBridge), "RecoverInterruptedNewGame");
            Step(typeof(OnboardingEntrySaveSlotBridge), "RestoreActiveSlotIntoMainBeforeBootstrap");
            Step(typeof(SaveFileOnDisk), "CatchUp");
            return PlayerPrefs.HasKey(Main) ? (Gold(PlayerPrefs.GetString(Main)), House) : (-1, House);
        }

        private static string Tear(string name)
        {
            string whole = File.ReadAllText(At(name)), torn = whole.Substring(0, whole.Length / 2);
            File.WriteAllText(At(name), torn);
            return torn;
        }

        [Test]
        public void EverySaveIsInTheFile_AndTheOneBeforeItInTheBackup()
        {
            string first = Saved(100, "one bed"), second = Saved(200, "two beds");
            Assert.AreEqual((second, first), (In(SaveFileOnDisk.FileName).save, In(SaveFileOnDisk.BackupName).save));
            StringAssert.Contains("two beds", In(SaveFileOnDisk.FileName).records);
            StringAssert.Contains("one bed", In(SaveFileOnDisk.BackupName).records);
            Assert.AreEqual(Application.version, In(SaveFileOnDisk.FileName).game);
            CollectionAssert.AreEquivalent(new[] { SaveFileOnDisk.FileName, SaveFileOnDisk.BackupName }, Directory.GetFiles(SaveFileOnDisk.Folder).Select(Path.GetFileName));
            Assert.AreEqual((200, "two beds"), Opens());
        }

        [Test]
        public void AGameFromBeforeTheFile_GetsOneAtItsFirstStart([Values] bool recordsWereKept)
        {
            string main = Saved(100, "one bed");
            Wipe();
            PlayerPrefs.DeleteKey(Known);
            if (!recordsWereKept) PlayerPrefs.DeleteKey(Kept);
            Assert.AreEqual((100, "one bed"), Opens());
            Assert.AreEqual((main, main), (PlayerPrefs.GetString(Main), In(SaveFileOnDisk.FileName).save), "the old save is not as it was");
            StringAssert.Contains("one bed", In(SaveFileOnDisk.FileName).records);
        }

        [Test]
        public void BroughtFromAnotherMachine_ItIsOpenedWhole_AndWhatLayHereIsKeptAside()
        {
            Saved(100, "one bed");
            byte[] theirs = File.ReadAllBytes(At(SaveFileOnDisk.FileName));
            Lose();
            Wipe();
            string mine = Saved(900, "nine beds");
            File.WriteAllBytes(At(SaveFileOnDisk.FileName), theirs);
            Assert.AreEqual((100, "one bed"), Opens());
            Assert.AreEqual(mine, In(SaveFileOnDisk.ReplacedName).save, "the game that lay here is gone for good");
            StringAssert.Contains("nine beds", In(SaveFileOnDisk.ReplacedName).records);
            Assert.AreEqual((100, "one bed"), Opens(), "the second start opens something else");
            Saved(150, "a bed and a lamp");
            Assert.AreEqual((150, "a bed and a lamp"), Opens(), "it does not go on from there");
        }

        /// <summary>A save with a time of its own, sealed again.</summary>
        private void Dated(int gold, string furniture, int seconds)
        {
            var envelope = JsonUtility.FromJson<Envelope>(Saved(gold, furniture));
            var file = JsonUtility.FromJson<GameSaveFile>(envelope.dataJson);
            file.savedAtUnixSeconds = seconds;
            envelope.dataJson = JsonUtility.ToJson(file);
            envelope.signature = (string)typeof(SaveSystemSavePayloadParseRules).GetMethod("ComputeSignature", Any).Invoke(null, new object[] { envelope.dataJson });
            PlayerPrefs.SetString(Main, JsonUtility.ToJson(envelope));
            OnboardingEntrySaveSlotBridge.KeepProfileWithSave();
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            Wipe();
            Assert.IsTrue(SaveFileOnDisk.Write());
        }

        [Test]
        public void MeetingForTheFirstTime_TheGameSavedLaterGoesOn([Values] bool theirsIsLater)
        {
            Dated(100, "one bed", 1_800_000_000);
            byte[] theirs = File.ReadAllBytes(At(SaveFileOnDisk.FileName));
            Lose();
            Dated(900, "nine beds", theirsIsLater ? 1_700_000_000 : 1_900_000_000);
            PlayerPrefs.DeleteKey(Known);                                           // this machine never had a file
            File.WriteAllBytes(At(SaveFileOnDisk.FileName), theirs);
            Assert.AreEqual(theirsIsLater ? (100, "one bed") : (900, "nine beds"), Opens());
            Assert.AreEqual(theirsIsLater ? 900 : 100, Gold(In(theirsIsLater ? SaveFileOnDisk.ReplacedName : SaveFileOnDisk.BackupName).save), "the other game is gone for good");
        }

        [Test]
        public void SameFileAfterMigrationIsRemembered()
        {
            Saved(100, "one bed");
            string seal = PlayerPrefs.GetString(Known);
            Assert.IsNotEmpty(seal);
            PlayerPrefs.DeleteKey(Known);
            Assert.AreEqual((100, "one bed"), Opens());
            Assert.AreEqual(seal, PlayerPrefs.GetString(Known));
        }

        [Test]
        public void WhileTheFileIsLocked_TheGameIsSavedAllTheSame()
        {
            Saved(100, "one bed");
            using (new FileStream(At(SaveFileOnDisk.FileName), FileMode.Open, FileAccess.Read, FileShare.None))
            {
                LogAssert.Expect(LogType.Warning, new Regex("its file could not be written"));
                Saved(200, "two beds");
            }
            Assert.AreEqual(100, Gold(In(SaveFileOnDisk.FileName).save), "the file was not locked, and this shows nothing");
            Assert.AreEqual((200, "two beds"), Opens(), "the older file turned back time");
            Assert.AreEqual(200, Gold(In(SaveFileOnDisk.FileName).save), "the file is still the older one");
        }

        [Test]
        public void DamagedRecordWithoutCopyReportsResetNotRecovery()
        {
            Saved(178, "one bed");
            PlayerPrefs.DeleteKey(Kept);
            PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, "{");
            Step(typeof(SaveFileOnDisk), "OpenWhatCameFromElsewhere");
            var read = typeof(SaveSystemSavePayloadParseRules).GetMethod("ReadRecord", Any).MakeGenericMethod(typeof(Page));
            Assert.IsNull(read.Invoke(null, new object[] { HouseDecorationSaveBridge.PlayerPrefsKey }));
            Assert.IsTrue(RecoveryReport.Take(out string text, out bool hint));
            Assert.IsFalse(hint);
            Assert.AreEqual(RecoveryReport.FurnitureReset, text);

        }

        [Test]
        public void BrokenMainAnnouncesTheMirrorOnce()
        {
            Saved(178, "one bed");
            PlayerPrefs.SetString(Old, PlayerPrefs.GetString(Main));
            PlayerPrefs.SetString(Main, "{");
            Assert.AreEqual(178, Opens().gold);
            Assert.IsTrue(RecoveryReport.Take(out var text, out bool hint));
            Assert.IsFalse(hint);
            StringAssert.Contains("178 G", text);
            int language = GameLanguage.Now;
            try
            {
                for (int i = 1; i < GameLanguage.All.Length; i++)
                {
                    GameLanguage.Speak(i);
                    foreach (string line in new[] { text, RecoveryReport.Heading, RecoveryReport.Back, RecoveryReport.Furniture,
                        RecoveryReport.FurnitureReset, RecoveryReport.Restored, RecoveryReport.Reset })
                        Assert.AreNotEqual(line, GameLanguage.Drawn(line), GameLanguage.Code + " " + line);
                }
            }
            finally { GameLanguage.Speak(language); }
            Assert.IsFalse(RecoveryReport.Take(out _, out _));
            Opens();
            Assert.IsFalse(RecoveryReport.Take(out _, out _));
        }

        [Test]
        public void SideRecordRollbackAndStartupDefaultsAreDistinct()
        {
            PlayerPrefs.DeleteKey(HouseTierSaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey("FantasyMerchant.HeartEventSave.v1");
            Saved(178, "one bed");
            PlayerPrefs.SetString(HouseTierSaveBridge.PlayerPrefsKey, "{\"schemaVersion\":1,\"houseTier\":1}");
            PlayerPrefs.SetString("FantasyMerchant.HeartEventSave.v1", "{\"version\":1,\"entries\":[]}");
            Opens();
            Assert.IsFalse(RecoveryReport.Take(out _, out _));
            PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, "two beds");
            Opens();
            Assert.IsTrue(RecoveryReport.Take(out string text, out bool hint));
            Assert.IsTrue(hint);
            Assert.AreEqual(RecoveryReport.Back, text);
        }

        [Test]
        public void ADamagedFile_NeitherStopsTheGame_NorCostsTheGoodOneBeforeIt()
        {
            Saved(100, "one bed");
            Saved(200, "two beds");
            string torn = Tear(SaveFileOnDisk.FileName);
            Assert.AreEqual((200, "two beds"), Opens());
            Assert.AreEqual((200, 100), (Gold(In(SaveFileOnDisk.FileName).save), Gold(In(SaveFileOnDisk.BackupName).save)));
            Assert.AreEqual(torn, File.ReadAllText(At(SaveFileOnDisk.DamagedName)), "the damaged bytes are gone");
        }

        [Test]
        public void OneLetterChanged_AndTheFileIsNotOpened()
        {
            Saved(100, "one bed");
            File.WriteAllText(At(SaveFileOnDisk.FileName), File.ReadAllText(At(SaveFileOnDisk.FileName)).Replace("one bed", "ten bed"));
            Lose();
            Assert.AreEqual(-1, Opens().gold);
        }

        [Test]
        public void AllElseLost_TheFileBringsTheGameBack([Values] bool theFileIsDamagedToo)
        {
            Saved(100, "one bed");
            Saved(200, "two beds");
            if (theFileIsDamagedToo) Tear(SaveFileOnDisk.FileName);
            Lose();
            Assert.AreEqual(theFileIsDamagedToo ? (100, "one bed") : (200, "two beds"), Opens());
            Assert.AreEqual(theFileIsDamagedToo, RecoveryReport.Take(out string message, out bool hint));
            if (theFileIsDamagedToo)
            {
                StringAssert.Contains("100 G", message);
                Assert.IsFalse(hint);
            }
        }

        /// <summary>The power may go between any two steps of writing.</summary>
        [Test]
        public void CutOffInTheMiddle_TheLastSaveIsStillThere([Values(0, 1, 2)] int after, [Values] bool allElseLost)
        {
            Saved(100, "one bed");
            byte[] first = File.ReadAllBytes(At(SaveFileOnDisk.FileName));
            string known = PlayerPrefs.GetString(Known);
            Saved(200, "two beds");
            byte[] second = File.ReadAllBytes(At(SaveFileOnDisk.FileName));
            Wipe();
            Directory.CreateDirectory(SaveFileOnDisk.Folder);
            PlayerPrefs.SetString(Known, known);
            switch (after)
            {
                case 0:                                                             // half of it written beside the old one
                    File.WriteAllBytes(At(SaveFileOnDisk.FileName), first);
                    File.WriteAllBytes(At(Temp), second.Take(second.Length / 2).ToArray());
                    break;
                case 1:                                                             // the old one moved away, the new one not yet in its place
                    File.WriteAllBytes(At(SaveFileOnDisk.BackupName), first);
                    File.WriteAllBytes(At(Temp), second);
                    break;
                default:                                                            // in its place, but this machine has not noted it
                    File.WriteAllBytes(At(SaveFileOnDisk.BackupName), first);
                    File.WriteAllBytes(At(SaveFileOnDisk.FileName), second);
                    break;
            }
            if (allElseLost) Lose();
            Assert.AreEqual(allElseLost && after < 2 ? (100, "one bed") : (200, "two beds"), Opens());
            Assert.AreEqual(Gold(PlayerPrefs.GetString(Main)), Gold(In(SaveFileOnDisk.FileName).save));
        }

        [Test]
        public void SoundLanguageAndKeys_StayWithTheMachine()
        {
            foreach (string key in OfTheMachine) PlayerPrefs.SetString(key, "theirs");
            Saved(100, "one bed");
            byte[] theirs = File.ReadAllBytes(At(SaveFileOnDisk.FileName));
            string text = File.ReadAllText(At(SaveFileOnDisk.FileName));
            foreach (string key in OfTheMachine) StringAssert.DoesNotContain(key, text);
            Lose();
            Wipe();
            foreach (string key in OfTheMachine) PlayerPrefs.SetString(key, "mine");
            Directory.CreateDirectory(SaveFileOnDisk.Folder);
            File.WriteAllBytes(At(SaveFileOnDisk.FileName), theirs);
            Assert.AreEqual((100, "one bed"), Opens());
            foreach (string key in OfTheMachine) Assert.AreEqual("mine", PlayerPrefs.GetString(key), key);
        }

        [Test]
        public void ANewGameThatWasNeverSaved_LeavesTheFileToTheOldOne()
        {
            string main = Saved(100, "one bed");
            OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
            Assert.AreEqual(main, In(SaveFileOnDisk.FileName).save);
            Assert.AreEqual((100, "one bed"), Opens());
            Assert.AreEqual(main, In(SaveFileOnDisk.FileName).save);
        }

        // ---- really closed and started again

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && Object.FindFirstObjectByType<SaveSystem>() && LedgerSystem.Instance && HouseDecorationSystem.Instance &&
            HeroInventorySystem.Instance && HeroProgressionSystem.Instance && MerchantProgressionSystem.Instance && NPCRelationshipSystem.Instance;

        private static void Title(string button) =>
            typeof(OnboardingTitleScreenModal).GetMethod(button, Any).Invoke(Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include), null);

        private static void SaveAndQuit()
        {
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            typeof(PauseMenuSetup).GetMethod("HandleSaveQuitPressed", Any).Invoke(Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include), null);
        }

        private static (int gold, int rings, int benches, int experience) Has => (LedgerSystem.Instance.Gold, HeroInventorySystem.Instance.CountItem(Merchant, Ring),
            HouseDecorationSystem.Instance.GetVirtualCount(Bench), HeroProgressionSystem.Instance.GetTotalExp(Merchant));

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        /// <summary>The only thing that goes from one machine to the other is the file.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator PlayedOnOneMachine_ItGoesOnOnTheOther()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            HeroProgressionSystem.Instance.AddExp(Merchant, 500);
            Assert.AreEqual((4520, 1, 1, 500), Has);
            SaveAndQuit();
            yield return new ExitPlayMode();

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Assert.IsTrue(File.Exists(At(SaveFileOnDisk.FileName)), "there is no file to take along");
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Assert.AreEqual((4520, 1, 1, 500), Has, "the other machine opens another game");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            SaveAndQuit();
            yield return new ExitPlayMode();
            Assert.AreEqual(4040, Gold(In(SaveFileOnDisk.FileName).save));
        }
    }
}
