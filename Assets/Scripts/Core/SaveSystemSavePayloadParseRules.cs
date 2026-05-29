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
        private const int SaveVersion = 2;
        private const string SignatureSalt = "FantasyMerchant_Save_Signature_v2";

        [Serializable]
        private class SavePayload
        {
            public int version;
            public string dataJson;
            public string signature;
        }

        public static bool HasSaveKey()
        {
            return PlayerPrefs.HasKey(SaveKey);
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
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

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
            if (PlayerPrefs.HasKey(SaveKey))
            {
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
