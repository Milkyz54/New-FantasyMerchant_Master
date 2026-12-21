namespace FantasyMerchant.City
{
    /// <summary>§P4-D — English display copy for synergy panel (no Thai / emoji in UI).</summary>
    public static class BuildingInfoPanelSynergyTabEnglishCopyRules
    {
        public static string ResolveSynergyName(string synergyId, string fallbackFromData)
        {
            if (string.IsNullOrWhiteSpace(synergyId))
            {
                return string.IsNullOrWhiteSpace(fallbackFromData) ? "Synergy" : fallbackFromData.Trim();
            }

            switch (synergyId.Trim().ToUpperInvariant())
            {
                case "SY001": return "Warm Residential Block";
                case "SY002": return "Perfect Day Off";
                case "SY003": return "Amusement Market";
                case "SY004": return "Clean Industry";
                case "SY005": return "Health Science";
                case "SY006": return "Fantasy City Resort";
                case "SY007": return "Lakeside Relaxation";
                case "SY008": return "Downtown Finance";
                case "SY009": return "Brave Theme Park";
                case "SY010": return "Central Park";
                default:
                    return string.IsNullOrWhiteSpace(fallbackFromData) ? synergyId.Trim() : fallbackFromData.Trim();
            }
        }

        public static string FormatPartnerLabel(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return string.Empty;
            }

            string id = buildingId.Trim();
            string name = BuildingDataCatalog.GetBuildingDisplayName(id);
            return name + " (" + id + ")";
        }

        public static string FormatRequiresHint(string partnerBuildingId)
        {
            return "Requires: " + FormatPartnerLabel(partnerBuildingId);
        }

        public static string FormatBonusSummary(BuildingSynergyPairJson pair)
        {
            if (pair == null)
            {
                return string.Empty;
            }

            string type = FormatBonusTypeEnglish(pair.bonusType);
            float value = pair.bonusValue;
            string percent = (value * 100f).ToString("0") + "%";
            switch (pair.bonusType)
            {
                case "ResidentSpending" when pair.partnerCapacity > 0:
                    return "+" + percent + " home income (up to " + pair.partnerCapacity + " homes per cafe)";
                case "HappinessAndTrade": return "+" + pair.secondaryValue + " happiness, +" + percent + " market income";
                case "LabIncome": return "+" + percent + " lab income";
                case "TourismMultiplier": return "+" + percent + " tourism (city, once)";
                case "StaminaRegenFlat": return "+" + value + " stamina/h (total cap 30/h)";
                case "CityPassiveIncome": return "+" + percent + " city building income (once)";
                case "AttackPercent": return "+" + percent + " ATK (city, once)";
                case "HappinessAndCarbon": return "+" + value + " happiness, +" + pair.secondaryValue + " carbon offset";
            }
            if (value > -1f && value < 1f && value != 0f)
            {
                return "+" + (value * 100f).ToString("0") + "% " + type;
            }

            return "+" + value.ToString("0.##") + " " + type;
        }

        private static string FormatBonusTypeEnglish(string bonusType)
        {
            if (string.IsNullOrWhiteSpace(bonusType))
            {
                return "Bonus";
            }

            switch (bonusType.Trim())
            {
                case "ResidentSpending": return "Resident Spending";
                case "PairedBuildingIncome": return "Paired Building Income";
                case "CritRate": return "Crit Rate";
                case "TourismMultiplier": return "Tourism Multiplier";
                case "CityPassiveIncome": return "City Passive Income";
                case "HappinessAndTrade": return "Happiness and Trade";
                case "HappinessAndCarbon": return "Happiness and Carbon";
                case "CarbonOffsetBoost": return "Carbon Offset";
                case "CrystalProductionRate": return "Crystal Production";
                case "StaminaRegenFlat": return "Stamina Regen";
                default: return bonusType.Trim();
            }
        }
    }
}
