using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class HeroSpecializationBalanceTable : MonoBehaviour
    {
        private struct BalanceRow
        {
            public float combatMultiplier;
            public float resourceCostMultiplier;
            public float marketProfitMultiplier;
        }

        [SerializeField] private TextAsset specializationCsv;
        [SerializeField] private string resourcesCsvPath = "Data/HeroSpecialization";

        private readonly Dictionary<HeroSpecialization, BalanceRow> rows = new Dictionary<HeroSpecialization, BalanceRow>();

        public void Initialize()
        {
            rows.Clear();
            AddDefaultRow(HeroSpecialization.None, 1f, 1f, 1f);
            TextAsset source = specializationCsv != null ? specializationCsv : Resources.Load<TextAsset>(resourcesCsvPath);
            if (source == null)
            {
                return;
            }

            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length < 4 || !System.Enum.TryParse(parts[0].Trim(), true, out HeroSpecialization specialization))
                {
                    continue;
                }

                if (!float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float combat))
                {
                    continue;
                }

                if (!float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float resourceCost))
                {
                    continue;
                }

                if (!float.TryParse(parts[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float marketProfit))
                {
                    continue;
                }

                AddDefaultRow(specialization, combat, resourceCost, marketProfit);
            }
        }

        public float GetCombatMultiplier(HeroSpecialization specialization)
        {
            return GetRow(specialization).combatMultiplier;
        }

        public float GetResourceCostMultiplier(HeroSpecialization specialization)
        {
            return GetRow(specialization).resourceCostMultiplier;
        }

        public float GetMarketProfitMultiplier(HeroSpecialization specialization)
        {
            return GetRow(specialization).marketProfitMultiplier;
        }

        private BalanceRow GetRow(HeroSpecialization specialization)
        {
            return rows.TryGetValue(specialization, out BalanceRow row) ? row : rows[HeroSpecialization.None];
        }

        private void AddDefaultRow(HeroSpecialization specialization, float combat, float resourceCost, float marketProfit)
        {
            rows[specialization] = new BalanceRow
            {
                combatMultiplier = combat,
                resourceCostMultiplier = resourceCost,
                marketProfitMultiplier = marketProfit
            };
        }
    }
}
