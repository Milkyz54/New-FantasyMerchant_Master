using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Collider + tag on newly spawned commercial-pad buff markers (click + store-to-bag).</summary>
    public static class CommercialPadPlacedBuildingClickSpawnBridge
    {
        public static void EnsureSpawnedMarkerClickable(GameObject marker, BuildingEntryJson def, string instanceGuid)
        {
            if (marker == null || def == null || string.IsNullOrWhiteSpace(def.id))
            {
                return;
            }

            if (!CommercialPadPlacedBuildingVisualRules.IsCommercialPadBuffBuilding(def)
                || UtilityBlueprintRegistry.IsUtilityBuildingCode(def.id))
            {
                return;
            }

            CommercialPadPlacedBuildingMarkerTag tag = marker.GetComponent<CommercialPadPlacedBuildingMarkerTag>();
            if (tag == null)
            {
                tag = marker.AddComponent<CommercialPadPlacedBuildingMarkerTag>();
            }

            tag.Configure(def.id, instanceGuid ?? string.Empty);

            BoxCollider2D box = marker.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = marker.AddComponent<BoxCollider2D>();
            }

            CommercialPadPlacedBuildingVisualBridge.EnsurePickCollider(box);
        }
    }
}
