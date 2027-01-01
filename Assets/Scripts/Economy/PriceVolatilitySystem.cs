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

        // Bootstrap creates the market and pricing component independently on a blank scene.
        internal static PriceVolatilitySystem Active { get; private set; }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
        }

        public void Initialize()
        {
            Active = this;
            // Load before the phase changes. GetMultiplier still enforces the phase gate.
            multiplierByItem.Clear();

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

        public float GetMultiplier(string itemId) => Multiplier(itemId, false);

        // Keep the raw trend for forecasts. Only a sale caps the season, before applying CSV volatility.
        internal float SaleMultiplier(string itemId) => Multiplier(itemId, true);

        private float Multiplier(string itemId, bool sale)
        {
            if (GamePhaseManager.Current < GamePhase.Phase3)
            {
                return 1f;
            }

            float csvMultiplier = multiplierByItem.TryGetValue(itemId, out float value) ? value : defaultMultiplier;
            var cycle = dailyCycle != null ? dailyCycle : DailyCycleSystem.Instance;
            float seasonMultiplier = cycle != null ? cycle.GetSeasonMarketMultiplier() : 1f;
            if (cycle != null)
            {
                // A product-specific shift replaces the town trend, never stacks with it.
                var season = SeasonalPriceRules.ResolveCurrentSeason(cycle);
                float special = SeasonalPriceRules.GetMultiplier(itemId, season);
                // Summer supply is lower for the rainy and winter crops. Replace the Phase 3 trend, never stack it.
                if (sale && season == SeasonType.Summer)
                {
                    if (string.Equals(itemId, "Apple", System.StringComparison.OrdinalIgnoreCase)) special = 1.07f;
                    if (string.Equals(itemId, "Cucumber", System.StringComparison.OrdinalIgnoreCase)) special = 1.06f;
                }
                if (special != 1f || string.Equals(itemId, "IceFish", System.StringComparison.OrdinalIgnoreCase)
                    || string.Equals(itemId, "MagicFruit", System.StringComparison.OrdinalIgnoreCase))
                    seasonMultiplier = special;
            }
            if (sale) seasonMultiplier = Mathf.Clamp(seasonMultiplier, SeasonalPriceRules.LeastPaid, SeasonalPriceRules.MostPaid);
            return Mathf.Max(0f, csvMultiplier * seasonMultiplier);
        }
    }
}
