using System.Text;
using FantasyMerchant.House;

namespace FantasyMerchant.UI
{
    /// <summary>Detail text for Robin house furniture (left-click in shop / Tab panel).</summary>
    public static class FurnitureDetailPanelUiRules
    {
        public static string FormatTitle(string furnitureId)
        {
            if (TryGetDefinition(furnitureId, out FurnitureDefinition def))
            {
                return def.nameEn ?? furnitureId.Trim();
            }

            return furnitureId?.Trim() ?? string.Empty;
        }

        public static string FormatBody(string furnitureId, int quantity)
        {
            if (!TryGetDefinition(furnitureId, out FurnitureDefinition def))
            {
                return string.IsNullOrWhiteSpace(furnitureId) ? string.Empty : $"ID: {furnitureId.Trim()}";
            }

            var sb = new StringBuilder(128);
            sb.AppendLine("House decoration");
            sb.AppendLine("Category: " + FormatCategory(def.category));
            if (def.price > 0) sb.AppendLine("Shop price: " + def.price + "g");      // what is given or built has none
            if (def.autoLamp)
            {
                sb.AppendLine("Auto lamp — toggles with day/night.");
            }

            if (def.isTv)
            {
                sb.AppendLine("TV — shows daily news.");
            }

            if (def.isWardrobe)
            {
                sb.AppendLine("Wardrobe — opens outfit UI.");
            }

            sb.Append("Enter your house and press Tab to place it.");
            if (quantity > 1)
            {
                sb.AppendLine();
                sb.Append("Owned: x" + quantity);
            }

            return sb.ToString();
        }

        private static bool TryGetDefinition(string furnitureId, out FurnitureDefinition def)
        {
            def = null;
            if (string.IsNullOrWhiteSpace(furnitureId))
            {
                return false;
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            return sys != null && sys.TryGetDefinition(furnitureId, out def) && def != null;
        }

        private static string FormatCategory(string categoryKey)
        {
            if (string.IsNullOrWhiteSpace(categoryKey))
            {
                return "Unknown";
            }

            string[] parts = categoryKey.Split('_');
            for (int i = 0; i < parts.Length; i++)
            {
                string s = parts[i];
                if (s.Length == 0)
                {
                    continue;
                }

                parts[i] = char.ToUpperInvariant(s[0]) + (s.Length > 1 ? s.Substring(1).ToLowerInvariant() : string.Empty);
            }

            return string.Join(" ", parts);
        }
    }
}
