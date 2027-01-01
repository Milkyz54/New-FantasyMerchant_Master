using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Read-only save payload validation (mirrors frozen <see cref="SaveSystem"/> — §P1-C).</summary>
    public static class SaveSystemSavePayloadParseRules
    {
        private const string SaveKey = "FantasyMerchant.SaveFile";
        internal const string UnreadableKey = SaveKey + ".Unreadable";
        private const int SaveVersion = 2;
        private const string SignatureSalt = "FantasyMerchant_Save_Signature_v2";

        [Serializable]
        private class SavePayload
        {
            public int version;
            public string dataJson;
            public string signature;
        }

        /// <summary>One of the smaller records. A damaged one counts as missing, and its bytes are put aside instead of being written over.</summary>
        internal static T ReadRecord<T>(string key) where T : class
        {
            string raw = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrWhiteSpace(raw)) return null;
            try { return JsonUtility.FromJson<T>(raw); }
            catch (ArgumentException)
            {
                Debug.LogWarning("[SaveRecords] " + key + " cannot be read. Its bytes are kept under " + key + ".Unreadable.");
                PlayerPrefs.SetString(key + ".Unreadable", raw);
                RecoveryReport.Record(key, false);
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
                return null;
            }
        }

        public static bool HasSaveKey()
        {
            return PlayerPrefs.HasKey(SaveKey) || PlayerPrefs.HasKey(UnreadableKey);
        }

        public static bool TryParseStoredSave(out GameSaveFile file)
        {
            file = null;
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                return false;
            }

            string raw = PlayerPrefs.GetString(SaveKey, string.Empty);
            return TryParseRaw(raw, out file);
        }

        public static bool TryParseRaw(string raw, out GameSaveFile file)
        {
            file = null;
            if (string.IsNullOrWhiteSpace(raw) || NewerGame.Wrote(raw))
            {
                return false;
            }

            try { return TryRead(raw, out file); }
            catch (ArgumentException) { return false; }
        }

        private static bool TryRead(string raw, out GameSaveFile file)
        {
            file = null;
            SavePayload payload = JsonUtility.FromJson<SavePayload>(raw);
            if (payload != null
                && payload.version >= SaveVersion
                && !string.IsNullOrWhiteSpace(payload.dataJson)
                && !string.IsNullOrWhiteSpace(payload.signature))
            {
                string expected = ComputeSignature(payload.dataJson);
                if (payload.signature == expected)
                {
                    file = JsonUtility.FromJson<GameSaveFile>(payload.dataJson);
                    return file != null;
                }

                return false;
            }

            // Only a raw game record can be a legacy save. A broken envelope is never one.
            if (payload == null || payload.version >= SaveVersion || payload.dataJson != null ||
                payload.signature != null || (!raw.Contains("\"gold\"") && !raw.Contains("\"saveDataVersion\""))) return false;
            GameSaveFile legacy = JsonUtility.FromJson<GameSaveFile>(raw);
            if (legacy != null)
            {
                file = legacy;
                return true;
            }

            return false;
        }

        public static void DeleteStoredSave()
        {
            if (HasSaveKey())
            {
                PlayerPrefs.DeleteKey(UnreadableKey);
                PlayerPrefs.DeleteKey(SaveKey);
                PlayerPrefs.Save();
            }
        }

        private static string ComputeSignature(string dataJson)
        {
            byte[] bytes = Encoding.UTF8.GetBytes($"{SignatureSalt}:{dataJson}");
            using (SHA256 sha = SHA256.Create())
            {
                return Convert.ToBase64String(sha.ComputeHash(bytes));
            }
        }
    }
}
