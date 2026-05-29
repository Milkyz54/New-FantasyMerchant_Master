using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [CreateAssetMenu(fileName = "UtilityBlueprintData", menuName = "FantasyMerchant/Utility Blueprint Data")]
    public sealed class UtilityBlueprintData : ScriptableObject
    {
        public UtilityBlueprintEntry[] entries;

        public UtilityBlueprintEntry Find(string buildingCode)
        {
            if (entries == null || string.IsNullOrWhiteSpace(buildingCode))
            {
                return null;
            }

            for (int i = 0; i < entries.Length; i++)
            {
                UtilityBlueprintEntry entry = entries[i];
                if (entry != null && entry.buildingCode == buildingCode)
                {
                    return entry;
                }
            }

            return null;
        }

        public static UtilityBlueprintData CreateRuntimeDefaults()
        {
            UtilityBlueprintData data = CreateInstance<UtilityBlueprintData>();
            data.entries = new[]
            {
                new UtilityBlueprintEntry
                {
                    buildingCode = "UT001",
                    displayName = "Blueprint: Power Station",
                    blueprintPriceGold = 3000,
                    requiresUaComplete = false,
                    serviceId = UtilityServiceId.Electricity
                },
                new UtilityBlueprintEntry
                {
                    buildingCode = "UT002",
                    displayName = "Blueprint: Waste Center",
                    blueprintPriceGold = 2000,
                    requiresUaComplete = false,
                    serviceId = UtilityServiceId.Sanitation
                },
                new UtilityBlueprintEntry
                {
                    buildingCode = "UT003",
                    displayName = "Blueprint: Water Works",
                    blueprintPriceGold = 2500,
                    requiresUaComplete = true,
                    serviceId = UtilityServiceId.Water
                },
                new UtilityBlueprintEntry
                {
                    buildingCode = "UT004",
                    displayName = "Blueprint: Transport Hub",
                    blueprintPriceGold = 2800,
                    requiresUaComplete = true,
                    serviceId = UtilityServiceId.Transport
                }
            };
            return data;
        }
    }
}
