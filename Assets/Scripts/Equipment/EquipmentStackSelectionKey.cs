namespace FantasyMerchant.Equipment
{
    /// <summary>Workstation list row key: itemId + upgrade tier (§HS9b).</summary>
    public static class EquipmentStackSelectionKey
    {
        public const char Separator = '|';

        public static string Format(string itemId, int upgradeTier)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            return itemId.Trim() + Separator + upgradeTier;
        }

        public static bool TryParse(string key, out string itemId, out int upgradeTier)
        {
            itemId = string.Empty;
            upgradeTier = 0;
            if (string.IsNullOrWhiteSpace(key))
            {
                return false;
            }

            int sep = key.LastIndexOf(Separator);
            if (sep < 0)
            {
                itemId = key.Trim();
                return true;
            }

            itemId = key.Substring(0, sep).Trim();
            if (sep + 1 < key.Length)
            {
                int.TryParse(key.Substring(sep + 1), out upgradeTier);
            }

            return !string.IsNullOrWhiteSpace(itemId);
        }
    }
}
