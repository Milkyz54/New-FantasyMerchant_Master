using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>PlayerPrefs persistence for per-hero skill EXP (HS6b).</summary>
    public static class SkillProgressionSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.SkillProgressionSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string[] farmingHeroIds;
            public int[] farmingTotalExp;
            public string[] fishingHeroIds;
            public int[] fishingTotalExp;
        }

        public static void CaptureAndSave()
        {
            CaptureAndSave(SkillProgressionSystem.Instance);
        }

        public static void CaptureAndSave(SkillProgressionSystem skills)
        {
            if (skills == null)
            {
                return;
            }

            SerializeRows(skills.CaptureFarmingRows(), out string[] farmIds, out int[] farmExp);
            SerializeRows(skills.CaptureFishingRows(), out string[] fishIds, out int[] fishExp);
            SaveRootV1 root = new SaveRootV1
            {
                farmingHeroIds = farmIds,
                farmingTotalExp = farmExp,
                fishingHeroIds = fishIds,
                fishingTotalExp = fishExp
            };

            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved()
        {
            return TryApplySaved(SkillProgressionSystem.Instance);
        }

        public static bool TryApplySaved(SkillProgressionSystem skills)
        {
            if (skills == null)
            {
                return false;
            }

            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            skills.ApplyFarmingRows(DeserializeRows(root.farmingHeroIds, root.farmingTotalExp));
            skills.ApplyFishingRows(DeserializeRows(root.fishingHeroIds, root.fishingTotalExp));
            return true;
        }

        private static void SerializeRows(
            IReadOnlyList<SkillProgressionSystem.SkillExpSaveRow> rows,
            out string[] heroIds,
            out int[] totalExp)
        {
            if (rows == null || rows.Count == 0)
            {
                heroIds = Array.Empty<string>();
                totalExp = Array.Empty<int>();
                return;
            }

            heroIds = new string[rows.Count];
            totalExp = new int[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                heroIds[i] = rows[i].heroId;
                totalExp[i] = rows[i].totalExp;
            }
        }

        private static IEnumerable<SkillProgressionSystem.SkillExpSaveRow> DeserializeRows(string[] heroIds, int[] totalExp)
        {
            if (heroIds == null || totalExp == null)
            {
                yield break;
            }

            int count = Mathf.Min(heroIds.Length, totalExp.Length);
            for (int i = 0; i < count; i++)
            {
                yield return new SkillProgressionSystem.SkillExpSaveRow
                {
                    heroId = heroIds[i],
                    totalExp = totalExp[i]
                };
            }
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

            root = Core.SaveSystemSavePayloadParseRules.ReadRecord<SaveRootV1>(PlayerPrefsKey);
            return root != null;
        }
    }
}
