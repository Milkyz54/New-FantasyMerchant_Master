using System.Text;

namespace FantasyMerchant.Utilities
{
    /// <summary>Tooltip + InfoPanel copy for UT001–UT004 (§U3 · PHASE4_UtilityShop.md §7).</summary>
    public static class UtilityBlueprintInfoCatalog
    {
        public const float TooltipShowDelaySeconds = 0.3f;

        public static string GetDisplayTitle(string buildingCode)
        {
            UtilityBlueprintEntry entry = ResolveBlueprintEntry(buildingCode);
            if (entry != null && !string.IsNullOrWhiteSpace(entry.displayName))
            {
                return entry.displayName.Trim();
            }

            UtilityServiceDefinition def = ResolveServiceDefinition(buildingCode);
            return def != null ? def.displayName : buildingCode;
        }

        public static string BuildTooltipText(string buildingCode)
        {
            UtilityServiceDefinition def = ResolveServiceDefinition(buildingCode);
            UtilityBlueprintEntry blueprint = ResolveBlueprintEntry(buildingCode);
            UtilityTierEntry tier1 = GetTier1(def);
            StringBuilder sb = new StringBuilder(256);
            sb.AppendLine(GetDisplayTitle(buildingCode));
            sb.AppendLine("Tier 1 -> Happiness baseline");
            if (tier1 != null)
            {
                sb.AppendLine($"Daily Cost: {tier1.dailyCostGold}G/day");
            }

            if (blueprint != null)
            {
                sb.AppendLine($"Blueprint: {blueprint.blueprintPriceGold}G");
            }

            sb.Append("Press [E] for full details");
            return sb.ToString().TrimEnd();
        }

        public static string BuildInfoPanelBody(string buildingCode)
        {
            switch (buildingCode?.Trim().ToUpperInvariant())
            {
                case "UT001":
                    return BuildUt001Body();
                case "UT002":
                    return BuildUt002Body();
                case "UT003":
                    return BuildUt003Body();
                case "UT004":
                    return BuildUt004Body();
                default:
                    return "Unknown utility blueprint.";
            }
        }

        public static int GetBlueprintPriceGold(string buildingCode)
        {
            UtilityBlueprintEntry entry = ResolveBlueprintEntry(buildingCode);
            return entry != null ? entry.blueprintPriceGold : 0;
        }

        public static int GetBuildCostGold(string buildingCode)
        {
            UtilityTierEntry tier1 = GetTier1(ResolveServiceDefinition(buildingCode));
            return tier1 != null ? tier1.buildOrUpgradeCostGold : 0;
        }

        private static string BuildUt001Body()
        {
            UtilityTierEntry t1 = GetTier1(ResolveServiceDefinition("UT001"));
            int daily = t1 != null ? t1.dailyCostGold : 50;
            int build = t1 != null ? t1.buildOrUpgradeCostGold : 3000;
            int blueprint = GetBlueprintPriceGold("UT001");
            return
                "What: Main city power — unlocks Street Lamps and Night Market.\n\n" +
                "Tier 1 when built:\n" +
                "- Happiness baseline (no penalty)\n" +
                "- Street Lamps ON\n" +
                "- Night Market can open\n" +
                $"- Daily cost: {daily}G/day\n\n" +
                "If missing:\n" +
                "- Street Lamps OFF city-wide\n" +
                "- Night Market closed\n" +
                "- Happiness -10/day\n\n" +
                "Upgrade at building (after place):\n" +
                "Tier 2: +5 Happiness · 8,000G\n" +
                "Tier 3: +12 Happiness · Night Market x1.3 · 15,000G + Crystal x2\n\n" +
                $"Blueprint: {blueprint}G · Build: {build}G · Total: {blueprint + build}G";
        }

        private static string BuildUt002Body()
        {
            UtilityTierEntry t1 = GetTier1(ResolveServiceDefinition("UT002"));
            int daily = t1 != null ? t1.dailyCostGold : 35;
            int build = t1 != null ? t1.buildOrUpgradeCostGold : 2000;
            int blueprint = GetBlueprintPriceGold("UT002");
            return
                "What: City sanitation — supports pedestrians and tourism.\n\n" +
                "Tier 1 when built:\n" +
                "- Happiness baseline\n" +
                "- Tourism x1.0\n" +
                $"- Daily cost: {daily}G/day\n\n" +
                "If missing:\n" +
                "- Pedestrian x0.7\n" +
                "- Tourism x0.8\n" +
                "- Happiness -8/day\n\n" +
                "Upgrade at building:\n" +
                "Tier 2: +5 Hap · Tourism x1.05 · 6,000G\n" +
                "Tier 3: +12 Hap · Tourism x1.15 · 12,000G + Iron Ore x3\n\n" +
                $"Blueprint: {blueprint}G · Build: {build}G · Total: {blueprint + build}G";
        }

        private static string BuildUt003Body()
        {
            UtilityTierEntry t1 = GetTier1(ResolveServiceDefinition("UT003"));
            int daily = t1 != null ? t1.dailyCostGold : 40;
            int build = t1 != null ? t1.buildOrUpgradeCostGold : 2500;
            int blueprint = GetBlueprintPriceGold("UT003");
            return
                "What: City water — farm yield and residential revenue.\n\n" +
                "Tier 1 when built:\n" +
                "- Happiness baseline\n" +
                "- Farm yield x1.0\n" +
                $"- Daily cost: {daily}G/day\n\n" +
                "If missing:\n" +
                "- Farm yield x0.8\n" +
                "- Happiness -6/day\n\n" +
                "Upgrade at building:\n" +
                "Tier 2: +5 Hap · Farm x1.1 · 7,000G\n" +
                "Tier 3: +12 Hap · Farm x1.2 · Legendary fish +2% · 14,000G + Silver Ore x2\n\n" +
                $"Blueprint: {blueprint}G · Build: {build}G · Total: {blueprint + build}G\n" +
                "Build the Power Station and the Waste Center first.";
        }

        private static string BuildUt004Body()
        {
            UtilityTierEntry t1 = GetTier1(ResolveServiceDefinition("UT004"));
            int daily = t1 != null ? t1.dailyCostGold : 45;
            int build = t1 != null ? t1.buildOrUpgradeCostGold : 2800;
            int blueprint = GetBlueprintPriceGold("UT004");
            return
                "What: Public transport — tourism and Trade Harbor income.\n\n" +
                "Tier 1 when built:\n" +
                "- Happiness baseline\n" +
                "- Tourism x1.0\n" +
                $"- Daily cost: {daily}G/day\n\n" +
                "If missing:\n" +
                "- Tourism x0.7\n" +
                "- Trade Harbor x0.85\n" +
                "- Happiness -5/day\n\n" +
                "Upgrade at building:\n" +
                "Tier 2: +5 Hap · Tourism x1.2 · Trade Harbor x1.1 · 7,500G\n" +
                "Tier 3: +12 Hap · Tourism x1.5 · 16,000G + Brass Gear x4\n\n" +
                $"Blueprint: {blueprint}G · Build: {build}G · Total: {blueprint + build}G\n" +
                "Build the Power Station and the Waste Center first.";
        }

        private static UtilityBlueprintEntry ResolveBlueprintEntry(string buildingCode)
        {
            UtilityBlueprintData data = UtilityBlueprintData.CreateRuntimeDefaults();
            UtilityBlueprintData asset = UnityEngine.Resources.Load<UtilityBlueprintData>("Data/UtilityBlueprintData");
            if (asset != null)
            {
                data = asset;
            }

            return data.Find(buildingCode);
        }

        private static UtilityServiceDefinition ResolveServiceDefinition(string buildingCode)
        {
            UtilityServiceConfig config = UtilityServiceConfig.LoadFromResources();
            if (string.Equals(buildingCode, "UT001", System.StringComparison.OrdinalIgnoreCase))
            {
                return config.electricity;
            }

            if (string.Equals(buildingCode, "UT002", System.StringComparison.OrdinalIgnoreCase))
            {
                return config.sanitation;
            }

            if (string.Equals(buildingCode, "UT003", System.StringComparison.OrdinalIgnoreCase))
            {
                return config.water;
            }

            if (string.Equals(buildingCode, "UT004", System.StringComparison.OrdinalIgnoreCase))
            {
                return config.transport;
            }

            return null;
        }

        private static UtilityTierEntry GetTier1(UtilityServiceDefinition def)
        {
            if (def?.tiers == null)
            {
                return null;
            }

            for (int i = 0; i < def.tiers.Length; i++)
            {
                UtilityTierEntry entry = def.tiers[i];
                if (entry != null && entry.tier == 1)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
