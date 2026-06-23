namespace FantasyMerchant.Farm
{
    public static class FarmCropDetailFormatRules
    {
        public static bool TryFormatPopup(FarmCropDetailSnapshot snap, out string title, out string body)
        {
            title = string.Empty;
            body = string.Empty;
            if (string.IsNullOrWhiteSpace(snap.CropDisplayName))
            {
                return false;
            }

            title = snap.CropDisplayName;
            if (snap.ReadyToHarvest)
            {
                body = "Ready to harvest!\n\nPress [E] on this tile to collect.";
                return true;
            }

            if (snap.IsWilted)
            {
                body = "This crop is wilted.\n\nEquip the Watering Can and press [E] to water.";
                return true;
            }

            if (snap.MinutesUntilHarvest <= 0)
            {
                body = "Growing — water daily and sleep to advance days.";
                return true;
            }

            body =
                $"Estimated until harvest: ~{snap.MinutesUntilHarvest} minutes\n\n" +
                "Tip: water with [E] and sleep to grow faster.";
            return true;
        }

        public static string FormatPrompt(FarmCropDetailSnapshot snap)
        {
            if (string.IsNullOrWhiteSpace(snap.CropDisplayName))
            {
                return string.Empty;
            }

            if (snap.ReadyToHarvest)
            {
                return $"{snap.CropDisplayName} — ready to harvest";
            }

            if (snap.IsWilted)
            {
                return $"{snap.CropDisplayName} — wilted (water to recover)";
            }

            if (snap.MinutesUntilHarvest <= 0)
            {
                return $"{snap.CropDisplayName} — growing";
            }

            return $"{snap.CropDisplayName} — ~{snap.MinutesUntilHarvest} min until harvest (est.)";
        }
    }
}
