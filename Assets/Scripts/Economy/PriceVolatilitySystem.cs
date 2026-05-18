using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class PriceVolatilitySystem : MonoBehaviour
    {
        [SerializeField] private string resourcesCsvPath = "Data/PriceVolatility";
        [SerializeField] private TextAsset volatilityCsv;
        [SerializeField] private float defaultMultiplier = 1f;
        [SerializeField] private DailyCycleSystem dailyCycle;

        private readonly Dictionary<string, float> multiplierByItem = new Dictionary<string, float>();

        public void Initialize()
        {
            multiplierByItem.Clear();
            if (GamePhaseManager.Current < GamePhase.Phase3)
            {
                return;
            }

            TextAsset csv = volatilityCsv != null ? volatilityCsv : Resources.Load<TextAsset>(resourcesCsvPath);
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
                if (parts.Length < 2)
                {
                    continue;
                }

                if (float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float multiplier))
                {
                    multiplierByItem[parts[0].Trim()] = multiplier;
                }
            }
        }

        public int Apply(string itemId, int basePrice)
        {
            float multiplier = GetMultiplier(itemId);
            return Mathf.Max(0, Mathf.RoundToInt(basePrice * multiplier));
        }

        public float GetMultiplier(string itemId)
        {
            SeasonType season = SeasonalPriceRules.ResolveCurrentSeason(dailyCycle);
            float seasonMultiplier = SeasonalPriceRules.GetMultiplier(itemId, season);
            if (GamePhaseManager.Current < GamePhase.Phase3)
            {
                return seasonMultiplier;
            }

            float csvMultiplier = multiplierByItem.TryGetValue(itemId, out float value) ? value : defaultMultiplier;
            return Mathf.Max(0f, csvMultiplier * seasonMultiplier);
        }
    }
}
