using System;
using System.IO;
using System.Text;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// The kept game as one file, which a player can copy and Steam Cloud can carry (plan §11.5: save and save.bak, written beside, looked at again, then swapped).
    /// The game goes on living in PlayerPrefs as before. After every save that succeeded, the main save and the records kept beside it are written here as well.
    /// At the start the file is opened only if it is not the one this machine wrote last, for then it was brought from another machine. What belongs to the
    /// machine itself (sound, language, keys, camera) is not in it. There is no Steam code: Auto-Cloud looks at the folder on its own.
    /// </summary>
    public static class SaveFileOnDisk
    {
        public const string FileName = "save.json", BackupName = "save.bak";

        /// <summary>The game that lay here when another machine's was opened, and a file that could not be read. Neither is ever opened by the game.</summary>
        public const string ReplacedName = "replaced.json", DamagedName = "damaged.json";

        private const string TempName = "save.tmp", Main = "FantasyMerchant.SaveFile", Old = Main + ".OldSlot", Active = Main + ".ActiveSlot", Records = Main + ".Profile.v1",
            Unreadable = Main + ".Unreadable", Pending = "FantasyMerchant.PendingNewProfile.v1";

        /// <summary>The seal of the file that this machine wrote or opened last.</summary>
        private const string Known = Main + ".OnDisk.v1";

        private const int Format = 1;

        [Serializable]
        private sealed class Sheet
        {
            public int format;
            /// <summary>The version of the game that wrote it.</summary>
            public string game;
            /// <summary>The main save and the records beside it, letter by letter as PlayerPrefs holds them. Each has a seal of its own.</summary>
            public string save, records;
            public string seal;
        }

        public static string Folder
        {
            get
            {
#if UNITY_EDITOR
                // A game played in the editor is another one than that of the built game, and the tests' (PlayerSaveKeptDuringTests) is neither.
                return File.Exists("Library/PlayerSaveBeforeTests.json") ? FolderOfTests : Path.Combine(Application.persistentDataPath, "Editor");
#elif UNITY_STANDALONE_OSX
                // Unity gives a Mac player one of two folders, depending on whether the other is there already. Steam has to be told one, the same on every Mac.
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", Application.companyName, Application.productName);
#else
                return Application.persistentDataPath;
#endif
            }
        }

#if UNITY_EDITOR
        public static string FolderOfTests => Path.Combine(Application.persistentDataPath, "EditorTests");
#endif

        private static string At(string name) => Path.Combine(Folder, name);

        /// <summary>A newer version of the game wrote the file (<see cref="NewerGame"/>). It is not opened, and nothing but a new game is written over it.</summary>
        public static bool HoldsNewer
        {
            get
            {
                try { return Raw(FileName) is { } sheet && (sheet.format > Format || NewerGame.Is(sheet.game) || NewerGame.Wrote(sheet.save)); }
                catch (IOException) { return false; } // Write verifies the file again before replacing it.
                catch (UnauthorizedAccessException) { return false; }
            }
        }

        // Ahead of everything: the records go back to their save and the slots are looked after right after this, and then each system reads its own key.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OpenWhatCameFromElsewhere()
        {
            try
            {
                RecoveryReport.Begin();
                if (NewerGame.Waits) return;
                string mine = Mine(out GameSaveFile here);
                Sheet file = Read(FileName);
                if (file == null)
                {
                    // Nothing else to play from, and the file itself is damaged or was never swapped in: the one before it.
                    if (here == null && Read(BackupName) is { } previous)
                    {
                        Take(previous);
                        RecoveryReport.Backup(previous.save);
                    }
                    return;
                }

                string known = PlayerPrefs.GetString(Known);
                if (here != null && file.seal == known) return;
                if (here != null && file.save == mine)
                {
                    PlayerPrefs.SetString(Known, file.seal);
                    PlayerPrefs.Save();
                    return;
                }
                // The two meet for the first time, and nobody has chosen between them: the one that was saved later.
                if (here != null && known.Length == 0 && SaveSystemSavePayloadParseRules.TryParseRaw(file.save, out GameSaveFile there) && there.savedAtUnixSeconds < here.savedAtUnixSeconds) return;
                if (here != null) Put(ReplacedName, Of(mine, PlayerPrefs.GetString(Records)));
                bool restore = here == null && (PlayerPrefs.HasKey(Main) || file.seal == known);
                Take(file);
                if (restore) RecoveryReport.Backup(file.save);
                else RecoveryReport.Transfer();
            }
            catch (Exception refused) { Told("The save file could not be opened", refused); }
        }

        /// <summary>What this machine would open by itself, and where it has to come from for that.</summary>
        private static string Mine(out GameSaveFile file)
        {
            foreach (string key in new[] { Main, Old })
            {
                string raw = PlayerPrefs.GetString(key);
                if (SaveSystemSavePayloadParseRules.TryParseRaw(raw, out file)) return raw;
            }
            file = null;
            return string.Empty;
        }

        private static void Take(Sheet file)
        {
            if (file == null) return;
            PlayerPrefs.SetString(Main, file.save);
            PlayerPrefs.SetString(Old, file.save);
            PlayerPrefs.SetString(Active, "old");
            PlayerPrefs.SetString(Records, file.records);
            PlayerPrefs.DeleteKey(Pending);
            PlayerPrefs.DeleteKey(Unreadable);
            PlayerPrefs.SetString(Known, file.seal);
            PlayerPrefs.Save();
            Debug.Log("[SaveFile] The game of the save file is opened.");
        }

        // A game saved before there was a file, or a save whose file could not be written then.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CatchUp()
        {
            try
            {
                if (NewerGame.Waits || PlayerPrefs.HasKey(Pending) || !SaveSystemSavePayloadParseRules.TryParseStoredSave(out _)) return;
                string save = PlayerPrefs.GetString(Main);
                if (Read(FileName)?.save == save) return;
                if (!OnboardingEntrySaveSlotBridge.BelongTogether(save, PlayerPrefs.GetString(Records))) OnboardingEntrySaveSlotBridge.KeepProfileWithSave();
                Write();
            }
            catch (Exception refused) { Told("The save file could not be looked at", refused); }
        }

        /// <summary>After every save that succeeded. A full or locked disk spoils nothing: the save itself is kept, and the next save or start tries again.</summary>
        public static bool Write()
        {
            try
            {
                if (HoldsNewer && PlayerPrefs.GetString(Active) != "new") return false;
                string save = PlayerPrefs.GetString(Main), records = PlayerPrefs.GetString(Records);
                if (!OnboardingEntrySaveSlotBridge.BelongTogether(save, records)) return false;
                Sheet sheet = Of(save, records);
                Put(TempName, sheet);
                if (Read(TempName)?.seal != sheet.seal) throw new IOException("What was written does not read the same.");
                // A damaged file never pushes the good one before it out of its place.
                if (File.Exists(At(FileName))) Move(FileName, Read(FileName) != null ? BackupName : HoldsNewer ? ReplacedName : DamagedName);
                Move(TempName, FileName);
                PlayerPrefs.SetString(Known, sheet.seal);
                PlayerPrefs.Save();
                return true;
            }
            catch (Exception refused)
            {
                Told("The game is saved, but its file could not be written", refused);
                return false;
            }
        }

        private static Sheet Of(string save, string records)
        {
            var sheet = new Sheet { format = Format, game = Application.version, save = save, records = records };
            sheet.seal = Seal(sheet);
            return sheet;
        }

        private static string Seal(Sheet sheet) => Hash128.Compute(sheet.format + "\n" + sheet.game + "\n" + sheet.save + "\n" + sheet.records).ToString();

        private static void Put(string name, Sheet sheet)
        {
            Directory.CreateDirectory(Folder);
            byte[] bytes = new UTF8Encoding(false).GetBytes(JsonUtility.ToJson(sheet));
            using var file = new FileStream(At(name), FileMode.Create, FileAccess.Write, FileShare.None);
            file.Write(bytes, 0, bytes.Length);
            file.Flush(true);
        }

        private static void Move(string from, string to)
        {
            File.Delete(At(to));
            File.Move(At(from), At(to));
        }

        private static Sheet Raw(string name)
        {
            if (!File.Exists(At(name))) return null;
            try { return JsonUtility.FromJson<Sheet>(File.ReadAllText(At(name), Encoding.UTF8)); }
            catch (ArgumentException) { return null; }
        }

        /// <summary>A file that is whole from end to end, or null.</summary>
        private static Sheet Read(string name)
        {
            Sheet sheet = Raw(name);
            return sheet != null && sheet.format == Format && sheet.seal == Seal(sheet) && SaveSystemSavePayloadParseRules.TryParseRaw(sheet.save, out _) &&
                OnboardingEntrySaveSlotBridge.BelongTogether(sheet.save, sheet.records) ? sheet : null;
        }

        private static void Told(string what, Exception refused) => Debug.LogWarning("[SaveFile] " + what + ": " + refused.Message);
    }
}
