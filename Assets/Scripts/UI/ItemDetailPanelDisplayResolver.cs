using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.UI
{
    /// <summary>Display name + detail lines for ItemDB, BuildingDB, and livestock defs (§HS6c polish).</summary>
    public static class ItemDetailPanelDisplayResolver
    {
        public static string ResolveTitle(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            string id = itemId.Trim();
            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(id, out ItemDbEntry entry) && entry != null)
            {
                return ItemDatabase.GetItemDisplayName(entry);
            }

            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson building) && building != null)
            {
                return BuildingDataCatalog.GetBuildingDisplayName(building);
            }

            if (ItemDatabase.TryGetAnimalDefinition(id, out AnimalFarmDefJson animal) && animal != null)
            {
                return ItemDatabase.GetAnimalDisplayName(animal);
            }

            return id;
        }

        public static void AppendDetailLines(string itemId, List<string> lines, int upgradeTierOverride = -1)
        {
            if (lines == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string id = itemId.Trim();
            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(id, out ItemDbEntry entry) && entry != null)
            {
                AppendItemDbLines(entry, lines, upgradeTierOverride);
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson building) && building != null)
            {
                AppendBuildingLines(building, lines);
                return;
            }

            if (ItemDatabase.TryGetAnimalDefinition(id, out AnimalFarmDefJson animal) && animal != null)
            {
                AppendAnimalLines(animal, lines);
            }
        }

        private static void AppendItemDbLines(ItemDbEntry entry, List<string> lines, int upgradeTierOverride)
        {
            AppendIfPresent(lines, "Category", ItemCategoryWords.Of(entry.category));
            AppendIfPresent(lines, "Grade", string.IsNullOrWhiteSpace(entry.tier) ? entry.rarity : entry.tier);
            if (IsWeaponOrArmor(entry.category))
            {
                int upgradeTier = upgradeTierOverride >= 0
                    ? upgradeTierOverride
                    : EquipmentUpgradeTierStore.GetTier(entry.id);
                lines.Add(upgradeTier > 0 ? $"Upgrade tier: +{upgradeTier}" : "Upgrade tier: +0");
            }

            if (HasDurability(entry.category))
            {
                int max = EquipmentDurabilityRules.GetMaxDurability(entry.id);
                int current = EquipmentDurabilityStore.GetCurrent(entry.id);
                lines.Add($"Durability: {current}/{max}");
            }
            if (entry.sellPrice > 0)
            {
                lines.Add($"Sell price: {entry.sellPrice:N0} G");
            }

            if (entry.hpBonus > 0)
            {
                lines.Add($"HP +{entry.hpBonus}");
            }

            if (entry.staminaBonus > 0)
            {
                lines.Add($"Stamina +{entry.staminaBonus}");
            }
        }

        private static void AppendBuildingLines(BuildingEntryJson building, List<string> lines)
        {
            AppendIfPresent(lines, "Category", ItemCategoryWords.Of(building.category));
            if (building.gridW > 0 && building.gridH > 0)
            {
                lines.Add($"Footprint: {building.gridW}×{building.gridH}");
            }

            if (building.npcBuyPrice > 0)
            {
                lines.Add($"NPC price: {building.npcBuyPrice:N0} G");
            }

            string daily = BuildingDailyEconomicsDisplayRules.FormatLine(building); // V9 round 6 A1
            if (!string.IsNullOrEmpty(daily))
            {
                lines.Add(daily);
            }

            // What it does is told in sentences. Only how long it works is kept as a number, which the game counts with.
            AppendSentence(lines, building.primaryEffect);
            AppendSentence(lines, ResearchBuildingRules.TryGetDurationDays(building, out int days)
                ? $"It works for {days} days after you place it."
                : building.secondaryEffect);
        }

        private static void AppendSentence(List<string> lines, string words)
        {
            if (!string.IsNullOrWhiteSpace(words))
            {
                lines.Add(words.Trim());
            }
        }

        private static void AppendAnimalLines(AnimalFarmDefJson animal, List<string> lines)
        {
            lines.Add("Category: Livestock");
            AppendIfPresent(lines, "Product", NameOf(animal.productItemId));
            AppendIfPresent(lines, "Feed", NameOf(animal.feedItemId));
        }

        private static string NameOf(string itemId) => string.IsNullOrWhiteSpace(itemId) ? itemId : ItemDatabase.GetItemDisplayName(itemId.Trim());

        private static bool IsWeaponOrArmor(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            return string.Equals(c, "weapon", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "armor", System.StringComparison.OrdinalIgnoreCase);
        }

        // Gear that wears down: weapons, armor and farm tools (Axe/Hoe/Sickle/Shovel — category "tool").
        private static bool HasDurability(string category)
        {
            if (IsWeaponOrArmor(category))
            {
                return true;
            }

            return !string.IsNullOrWhiteSpace(category)
                && string.Equals(category.Trim(), "tool", System.StringComparison.OrdinalIgnoreCase);
        }

        private static void AppendIfPresent(List<string> lines, string label, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            lines.Add($"{label}: {value.Trim()}");
        }
    }
}
