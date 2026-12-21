using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C toast copy for building synergy activate/deactivate.</summary>
    public static class SynergyNotificationUiRules
    {
        public const float ActivateDurationSeconds = 3f;
        public const float DeactivateDurationSeconds = 3f;

        public static string BuildActivateMessage(BuildingSynergyActiveEntry entry)
        {
            if (entry?.Pair == null)
            {
                return "Synergy Bonus unlocked!";
            }

            string nameA = BuildingDataCatalog.GetBuildingDisplayName(entry.BuildingIdA);
            string nameB = BuildingDataCatalog.GetBuildingDisplayName(entry.BuildingIdB);
            string title = BuildingInfoPanelSynergyTabEnglishCopyRules.ResolveSynergyName(
                entry.SynergyId,
                entry.Pair.synergyName);

            string line = "Synergy Bonus unlocked! " + title + " — " + nameA + " + " + nameB;
            if (entry.Pair.isRareSynergy)
            {
                line += " (Rare, standard ATK cap applies)";
            }

            string bonus = SynergyNotificationBonusFormatRules.FormatShortLine(entry.Pair);
            if (!string.IsNullOrWhiteSpace(bonus))
            {
                line += "\n" + bonus;
            }

            return line;
        }

        public static string BuildDeactivateMessage(
            BuildingSynergyActiveEntry entry,
            BuildingSynergyDeactivateReason reason)
        {
            string title = entry?.Pair != null
                ? BuildingInfoPanelSynergyTabEnglishCopyRules.ResolveSynergyName(
                    entry.SynergyId,
                    entry.Pair.synergyName)
                : entry?.SynergyId ?? "Synergy";

            string suffix;
            switch (reason)
            {
                case BuildingSynergyDeactivateReason.BuildingSold:
                    suffix = "Building removed.";
                    break;
                case BuildingSynergyDeactivateReason.BuildingBroken:
                    suffix = "Repair building to restore synergy.";
                    break;
                case BuildingSynergyDeactivateReason.OutOfRange:
                    suffix = "Buildings too far apart.";
                    break;
                default:
                    suffix = "Synergy ended.";
                    break;
            }

            return "Synergy lost: " + title + " — " + suffix;
        }
    }
}
