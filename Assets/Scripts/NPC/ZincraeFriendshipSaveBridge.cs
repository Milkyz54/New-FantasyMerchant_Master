using System;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>PlayerPrefs persistence for <see cref="ZincraeFriendshipSystem"/> (§HS10).</summary>
    public static class ZincraeFriendshipSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.ZincraeFriendshipSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public int currentHearts;
            public bool zincraeFriendshipFull;
            public bool friendshipMaxCutscenePlayed;
            public int lastGiftDay;
        }

        public static void CaptureAndSave(int currentHearts, bool friendshipFull, bool cutscenePlayed, int giftDay = 0)
        {
            SaveRootV1 root = new SaveRootV1
            {
                currentHearts = currentHearts,
                lastGiftDay = giftDay,
                zincraeFriendshipFull = friendshipFull,
                friendshipMaxCutscenePlayed = cutscenePlayed
            };
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved(ZincraeFriendshipSystem system)
        {
            if (system == null || !TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            system.ApplySavedState(
                ZincraeFriendshipRules.ClampHearts(root.currentHearts),
                root.zincraeFriendshipFull,
                root.friendshipMaxCutscenePlayed, root.lastGiftDay);
            return true;
        }

        public static void ClearSaved()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        public static bool TryGetSavedHearts(out int hearts)
        {
            hearts = 0;
            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            hearts = ZincraeFriendshipRules.ClampHearts(root.currentHearts);
            return true;
        }

        private static bool TryLoad(out SaveRootV1 root)
        {
            root = null;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                root = JsonUtility.FromJson<SaveRootV1>(json);
                return root != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
