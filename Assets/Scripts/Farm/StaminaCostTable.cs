using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public class StaminaCostTable : MonoBehaviour
    {
        [SerializeField] private TextAsset staminaCostCsv;
        [SerializeField] private string resourcesCsvPath = "Data/StaminaCost";
        [SerializeField] private float missingActionFallback = 0f;

        private readonly Dictionary<string, float> costs = new Dictionary<string, float>();

        public void Initialize()
        {
            costs.Clear();
            TextAsset source = staminaCostCsv != null ? staminaCostCsv : Resources.Load<TextAsset>(resourcesCsvPath);
            if (source == null)
            {
                return;
            }

            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length < 2)
                {
                    continue;
                }

                string action = parts[0].Trim();
                if (float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float cost))
                {
                    costs[action] = cost;
                }
            }
        }

        public float GetCost(string action)
        {
            return costs.TryGetValue(action, out float value) ? value : missingActionFallback;
        }
    }
}
