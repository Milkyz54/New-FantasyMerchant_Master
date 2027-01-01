using System;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// A game saved by a newer version is not opened by an older one (owner 2027-01-01): whatever the older one does not know would be gone at its next save.
    /// It stays as it is, letter by letter, and the title page asks for the update. Only a new game that the player has agreed to takes its place.
    /// For every release: raise the version of the game (Project Settings). If an older game could not even read the save any more, raise SaveSystem.SaveVersion
    /// as well, and <see cref="Envelope"/> with it.
    /// </summary>
    public static class NewerGame
    {
        private const string Main = "FantasyMerchant.SaveFile", Old = Main + ".OldSlot";

        /// <summary>The numbers this version writes: around the save (SaveSystem.SaveVersion) and in it (saveDataVersion).</summary>
        private const int Envelope = 2, Record = 1;

        [Serializable]
        private sealed class Cover
        {
            public int version;
            public string dataJson;
        }

        [Serializable]
        private sealed class Stamp
        {
            public int saveDataVersion;
            public string savedByGame;
        }

        /// <summary>What lies here to be played on is newer than this game. That may be the file alone, brought from a machine that was updated first.</summary>
        public static bool Waits => SaveFileOnDisk.HoldsNewer ||
            !SaveSystemSavePayloadParseRules.TryParseStoredSave(out _) && (Wrote(PlayerPrefs.GetString(Main)) || Wrote(PlayerPrefs.GetString(Old)));

        /// <summary>A newer game wrote this save. Saves from before 2027-01-01 do not say which version they are of, and are older.</summary>
        public static bool Wrote(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return false;
            try
            {
                Cover cover = JsonUtility.FromJson<Cover>(raw);
                if (cover == null) return false;
                if (cover.version > Envelope) return true;
                Stamp stamp = JsonUtility.FromJson<Stamp>(string.IsNullOrWhiteSpace(cover.dataJson) ? raw : cover.dataJson);
                return stamp != null && (stamp.saveDataVersion > Record || Is(stamp.savedByGame));
            }
            catch (ArgumentException) { return false; }         // damaged, which is another matter
        }

        /// <summary>Whether this version of the game is newer than the one that is running.</summary>
        public static bool Is(string version) => Version.TryParse(version, out Version theirs) && Version.TryParse(Application.version, out Version mine) && theirs > mine;
    }
}
