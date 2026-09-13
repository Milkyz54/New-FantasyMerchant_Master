using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>PlayerPrefs persistence for hero EXP + unlock state (HS2). Does not touch frozen <see cref="SaveSystem"/>.</summary>
    public static class HeroProgressionSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.HeroProgressionSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string activeHeroId = HeroProgressionRules.MerchantHeroId;
            public string[] unlockedHeroIds;
            public string[] heroIds;
            public int[] heroTotalExp;
        }

        public static void CaptureAndSave()
        {
            CaptureAndSave(HeroProgressionSystem.Instance, HeroUnlockStateSystem.Instance);
        }

        public static void CaptureAndSave(HeroProgressionSystem progression, HeroUnlockStateSystem unlock)
        {
            if (progression == null || unlock == null)
            {
                return;
            }

            IReadOnlyList<HeroProgressionSystem.HeroExpSaveRow> rows = progression.CaptureExpRows();
            var ids = new string[rows.Count];
            var exps = new int[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                ids[i] = rows[i].heroId;
                exps[i] = rows[i].totalExp;
            }

            SaveRootV1 root = new SaveRootV1
            {
                activeHeroId = unlock.ActiveHeroId,
                unlockedHeroIds = unlock.CaptureUnlockedHeroIds(),
                heroIds = ids,
                heroTotalExp = exps
            };

            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved()
        {
            return TryApplySaved(HeroProgressionSystem.Instance, HeroUnlockStateSystem.Instance);
        }

        public static bool TryApplySaved(HeroProgressionSystem progression, HeroUnlockStateSystem unlock)
        {
            if (progression == null || unlock == null)
            {
                return false;
            }

            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            unlock.ApplyUnlockedHeroIds(root.unlockedHeroIds, root.activeHeroId);
            progression.ApplyExpRows(DeserializeExpRows(root));
            return true;
        }

        private static IEnumerable<HeroProgressionSystem.HeroExpSaveRow> DeserializeExpRows(SaveRootV1 root)
        {
            if (root?.heroIds == null || root.heroTotalExp == null)
            {
                yield break;
            }

            int count = Mathf.Min(root.heroIds.Length, root.heroTotalExp.Length);
            for (int i = 0; i < count; i++)
            {
                yield return new HeroProgressionSystem.HeroExpSaveRow
                {
                    heroId = root.heroIds[i],
                    totalExp = root.heroTotalExp[i]
                };
            }
        }

        public static void ClearSaved()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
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
                return root != null && root.schemaVersion >= 1;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HeroProgressionSaveBridge] Parse failed: " + ex.Message);
                return false;
            }
        }
    }
}
