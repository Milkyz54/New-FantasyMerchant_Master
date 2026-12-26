using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>The data files sort goods under short codes such as animal_feed; a player reads words.</summary>
    public static class ItemCategoryWords
    {
        private static readonly Dictionary<string, string> Named = new()
        {
            ["animal_livestock"] = "Livestock",
            ["crop_harvest"] = "Crop",
            ["food_hp"] = "Food for health",
            ["food_stamina"] = "Food for stamina",
            ["head"] = "Headwear",
            ["mushroom_gift"] = "Mushroom",
            ["npc_only"] = "Sold in shops only",
            ["rd"] = "Research"
        };

        public static string Of(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return category;
            string code = category.Trim();
            if (Named.TryGetValue(code.ToLowerInvariant(), out string words)) return words;
            code = code.Replace('_', ' ');
            return char.ToUpperInvariant(code[0]) + code.Substring(1);
        }
    }
}
