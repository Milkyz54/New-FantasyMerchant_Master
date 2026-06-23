namespace FantasyMerchant.City
{
    /// <summary>§P4-D — match active synergy rows for placed-building panel (guid retrofit tolerant).</summary>
    public static class BuildingInfoPanelSynergyTabMatchRules
    {
        public static bool EntryInvolvesBuilding(
            BuildingSynergyActiveEntry entry,
            string buildingId,
            string instanceGuid)
        {
            if (entry == null || string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            bool onA = string.Equals(entry.BuildingIdA, buildingId.Trim(), System.StringComparison.OrdinalIgnoreCase);
            bool onB = string.Equals(entry.BuildingIdB, buildingId.Trim(), System.StringComparison.OrdinalIgnoreCase);
            if (!onA && !onB)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return true;
            }

            string guid = instanceGuid.Trim();
            if (onA && string.Equals(entry.InstanceGuidA, guid, System.StringComparison.Ordinal))
            {
                return true;
            }

            if (onB && string.Equals(entry.InstanceGuidB, guid, System.StringComparison.Ordinal))
            {
                return true;
            }

            // Marker guid may differ after retrofit; still show active pair for this building id.
            return true;
        }
    }
}
