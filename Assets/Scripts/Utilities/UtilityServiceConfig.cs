using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [CreateAssetMenu(fileName = "UtilityServiceConfig", menuName = "FantasyMerchant/Utility Service Config")]
    public sealed class UtilityServiceConfig : ScriptableObject
    {
        public UtilityServiceDefinition electricity;
        public UtilityServiceDefinition sanitation;
        public UtilityServiceDefinition water;
        public UtilityServiceDefinition transport;

        public UtilityServiceDefinition GetDefinition(UtilityServiceId id)
        {
            return id switch
            {
                UtilityServiceId.Electricity => electricity,
                UtilityServiceId.Sanitation => sanitation,
                UtilityServiceId.Water => water,
                UtilityServiceId.Transport => transport,
                _ => null
            };
        }

        public static UtilityServiceConfig LoadFromResources()
        {
            UtilityServiceConfig asset = Resources.Load<UtilityServiceConfig>("Data/UtilityServiceConfig");
            return asset != null ? asset : CreateRuntimeDefaults();
        }

        public static UtilityServiceConfig CreateRuntimeDefaults()
        {
            UtilityServiceConfig config = CreateInstance<UtilityServiceConfig>();
            config.electricity = BuildElectricity();
            config.sanitation = BuildSanitation();
            config.water = BuildWater();
            config.transport = BuildTransport();
            return config;
        }

        private static UtilityServiceDefinition BuildElectricity()
        {
            return new UtilityServiceDefinition
            {
                serviceId = UtilityServiceId.Electricity,
                buildingCode = "UT001",
                displayName = "Power Station",
                tier0HappinessPenalty = -10,
                tiers = new[]
                {
                    new UtilityTierEntry { tier = 1, displayName = "Small Station", dailyCostGold = 50, buildOrUpgradeCostGold = 3000 },
                    new UtilityTierEntry { tier = 2, displayName = "Power Station", happinessBonus = 5, dailyCostGold = 90, buildOrUpgradeCostGold = 8000 },
                    new UtilityTierEntry { tier = 3, displayName = "Power Plant", happinessBonus = 12, dailyCostGold = 160, buildOrUpgradeCostGold = 15000, materialItemId = "Crystal", materialCount = 2 }
                }
            };
        }

        private static UtilityServiceDefinition BuildSanitation()
        {
            return new UtilityServiceDefinition
            {
                serviceId = UtilityServiceId.Sanitation,
                buildingCode = "UT002",
                displayName = "Waste Center",
                tier0HappinessPenalty = -8,
                tier0PedestrianMultiplier = 0.7f,
                tier0TourismMultiplier = 0.8f,
                tiers = new[]
                {
                    new UtilityTierEntry { tier = 1, displayName = "Trash Bins", dailyCostGold = 35, buildOrUpgradeCostGold = 2000 },
                    new UtilityTierEntry { tier = 2, displayName = "Waste Center", happinessBonus = 5, dailyCostGold = 65, buildOrUpgradeCostGold = 6000 },
                    new UtilityTierEntry { tier = 3, displayName = "Recycling Plant", happinessBonus = 12, dailyCostGold = 120, buildOrUpgradeCostGold = 12000, materialItemId = "IronOre", materialCount = 3 }
                }
            };
        }

        private static UtilityServiceDefinition BuildWater()
        {
            return new UtilityServiceDefinition
            {
                serviceId = UtilityServiceId.Water,
                buildingCode = "UT003",
                displayName = "Water Works",
                tier0HappinessPenalty = -6,
                tiers = new[]
                {
                    new UtilityTierEntry { tier = 1, displayName = "Well", dailyCostGold = 40, buildOrUpgradeCostGold = 2500 },
                    new UtilityTierEntry { tier = 2, displayName = "Water System", happinessBonus = 5, dailyCostGold = 75, buildOrUpgradeCostGold = 7000 },
                    new UtilityTierEntry { tier = 3, displayName = "Filtration Plant", happinessBonus = 12, dailyCostGold = 140, buildOrUpgradeCostGold = 14000, materialItemId = "SilverOre", materialCount = 2 }
                }
            };
        }

        private static UtilityServiceDefinition BuildTransport()
        {
            return new UtilityServiceDefinition
            {
                serviceId = UtilityServiceId.Transport,
                buildingCode = "UT004",
                displayName = "Transport Hub",
                tier0HappinessPenalty = -5,
                tier0TourismMultiplier = 0.7f,
                tier0HarborRevenueMultiplier = 0.85f,
                tiers = new[]
                {
                    new UtilityTierEntry { tier = 1, displayName = "Wagon Stop", dailyCostGold = 45, buildOrUpgradeCostGold = 2800 },
                    new UtilityTierEntry { tier = 2, displayName = "Coach Station", happinessBonus = 5, dailyCostGold = 85, buildOrUpgradeCostGold = 7500 },
                    new UtilityTierEntry { tier = 3, displayName = "Transport Hub", happinessBonus = 12, dailyCostGold = 150, buildOrUpgradeCostGold = 16000, materialItemId = "BrassGear", materialCount = 4 }
                }
            };
        }
    }
}
