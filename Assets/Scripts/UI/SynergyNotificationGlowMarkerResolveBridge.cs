using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C — resolve placed-building SpriteRenderer by instanceGuid (commercial tag or generic Placed_* marker).</summary>
    public static class SynergyNotificationGlowMarkerResolveBridge
    {
        public static SpriteRenderer ResolveByInstanceGuid(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return null;
            }

            string guid = instanceGuid.Trim();

            CommercialPadPlacedBuildingMarkerTag[] tags = Object.FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < tags.Length; i++)
            {
                CommercialPadPlacedBuildingMarkerTag tag = tags[i];
                if (tag == null || !string.Equals(tag.InstanceGuid, guid, System.StringComparison.Ordinal))
                {
                    continue;
                }

                SpriteRenderer sr = tag.GetComponent<SpriteRenderer>();
                if (sr == null)
                {
                    sr = tag.GetComponentInChildren<SpriteRenderer>(true);
                }

                if (sr != null)
                {
                    return sr;
                }
            }

            string suffix = guid.Length >= 8 ? guid.Substring(0, 8) : guid;
            string nameSuffix = "_" + suffix;
            SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null)
                {
                    continue;
                }

                string name = sr.gameObject.name;
                if (name.StartsWith("Placed_", System.StringComparison.Ordinal)
                    && name.EndsWith(nameSuffix, System.StringComparison.Ordinal))
                {
                    return sr;
                }
            }

            return null;
        }
    }
}
