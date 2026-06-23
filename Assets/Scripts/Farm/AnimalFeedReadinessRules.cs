using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>C-3: validate held feed vs target animal before calling <see cref="AnimalFarmSystem.TryFeedSlot"/>.</summary>
    public static class AnimalFeedReadinessRules
    {
        public const string PreFeedHintEn = "RMB animal feed in [I], then press E";

        public static bool TryValidateHeldFeed(string animalDefId, string heldFeedId, out string blockMessage)
        {
            blockMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(heldFeedId))
            {
                blockMessage = PreFeedHintEn;
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetAnimalDefinition(animalDefId, out AnimalFarmDefJson def) || def == null)
            {
                blockMessage = "Unknown animal.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(def.feedItemId))
            {
                blockMessage = "This animal has no feed configured.";
                return false;
            }

            if (!string.Equals(heldFeedId.Trim(), def.feedItemId.Trim(), System.StringComparison.OrdinalIgnoreCase))
            {
                string need = ItemDatabase.GetItemDisplayName(def.feedItemId);
                string have = ItemDatabase.GetItemDisplayName(heldFeedId);
                blockMessage = $"Need {need} in hand (holding {have})";
                return false;
            }

            return true;
        }
    }
}
