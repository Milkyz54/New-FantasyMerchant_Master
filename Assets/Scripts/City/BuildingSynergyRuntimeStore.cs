using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    public static class BuildingSynergyRuntimeStore
    {
        public static int ActivePairCount { get; private set; }
        public static int CritPercentBonus { get; private set; }
        public static float PairedBuildingIncomeBonus { get; private set; }
        public static float ResidentSpendingBonus { get; private set; }

        public static void SetFromActive(
            int activeCount,
            int critPercentBonus,
            float pairedIncomeBonus,
            float residentSpendingBonus)
        {
            ActivePairCount = activeCount;
            CritPercentBonus = critPercentBonus;
            PairedBuildingIncomeBonus = pairedIncomeBonus;
            ResidentSpendingBonus = residentSpendingBonus;
        }

        private static readonly Dictionary<string, float> Local = new Dictionary<string, float>();
        public static int Happiness { get; private set; }
        public static int CarbonOffset { get; private set; }
        public static int Tourism { get; private set; }
        public static int Attack { get; private set; }
        public static float CityIncome { get; private set; }

        public static float IncomeBonus(string guid)
        {
            Local.TryGetValue(guid ?? string.Empty, out float value);
            return Mathf.Min(.25f, CityIncome + value);
        }

        public static void UpdateEffects(IReadOnlyList<BuildingSynergyActiveEntry> entries)
        {
            Reset();
            foreach (var e in entries)
            {
                float value = e.Pair.bonusValue;
                int points = Mathf.RoundToInt(value);
                switch (e.SynergyId)
                {
                    case "SY001":
                    case "SY005": Local[e.InstanceGuidA] = value; break;
                    case "SY002": Local[e.InstanceGuidA] = Local[e.InstanceGuidB] = value; break;
                    case "SY003":
                        Local[e.InstanceGuidB] = value;
                        Happiness += e.Pair.secondaryValue;
                        break;
                    case "SY004": CarbonOffset += points; break;
                    case "SY006": Tourism = Mathf.RoundToInt(value * 100); break;
                    case "SY008": CityIncome = value; break;
                    case "SY009": Attack = Mathf.RoundToInt(value * 100); break;
                    case "SY010":
                        Happiness += points;
                        CarbonOffset += e.Pair.secondaryValue;
                        break;
                }
            }
        }

        public static void ClearForTests() => Reset();

        public static void Reset()
        {
            Local.Clear();
            Happiness = CarbonOffset = Tourism = Attack = 0;
            CityIncome = 0;
            ActivePairCount = 0;
            CritPercentBonus = 0;
            PairedBuildingIncomeBonus = 0f;
            ResidentSpendingBonus = 0f;
        }
    }
}
