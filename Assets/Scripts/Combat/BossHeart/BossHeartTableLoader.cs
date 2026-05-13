using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    public class BossHeartTableLoader : MonoBehaviour
    {
        [SerializeField] private string resourcesCsvPath = "Data/BossHeartDropTable";
        [SerializeField] private TextAsset dropTableCsv;

        private readonly Dictionary<string, BossHeartData> tableByBossId = new Dictionary<string, BossHeartData>();

        public void Initialize()
        {
            tableByBossId.Clear();
            TextAsset csv = dropTableCsv != null ? dropTableCsv : Resources.Load<TextAsset>(resourcesCsvPath);
            if (csv == null)
            {
                return;
            }

            string[] lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length < 3)
                {
                    continue;
                }

                string bossId = parts[0].Trim();
                string heartId = parts[1].Trim();
                if (!float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float baseRate))
                {
                    continue;
                }

                int goldReward = 0;
                if (parts.Length >= 4)
                {
                    int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out goldReward);
                }

                BossHeartData data = ScriptableObject.CreateInstance<BossHeartData>();
                SetField(data, "heartId", heartId);
                SetField(data, "baseDropRate", baseRate);
                SetField(data, "goldReward", goldReward);
                tableByBossId[bossId] = data;
            }
        }

        public bool TryGet(string bossId, out BossHeartData data)
        {
            return tableByBossId.TryGetValue(bossId, out data);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(target, value);
        }
    }
}
