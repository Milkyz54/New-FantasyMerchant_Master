using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingPickBridge
    {
        public static bool TryPick(Vector2 world, out CommercialPadPlacedBuildingPick pick)
        {
            pick = null;
            bool prevQueriesHitTriggers = Physics2D.queriesHitTriggers;
            Physics2D.queriesHitTriggers = true;
            ContactFilter2D filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(Physics2D.AllLayers);

            Collider2D[] hits = new Collider2D[12];
            int count = Physics2D.OverlapCircle(world, UtilityPlacedBuildingPointerRules.PickRadius, filter, hits);
            CommercialPadPlacedBuildingPick best = null;
            float bestDistSq = UtilityPlacedBuildingPointerRules.PickRadius
                * UtilityPlacedBuildingPointerRules.PickRadius;

            for (int i = 0; i < count; i++)
            {
                if (!TryFromCollider(hits[i], world, out CommercialPadPlacedBuildingPick candidate, out float distSq))
                {
                    continue;
                }

                if (best == null || distSq < bestDistSq)
                {
                    best = candidate;
                    bestDistSq = distSq;
                }
            }

            Physics2D.queriesHitTriggers = prevQueriesHitTriggers;
            if (best != null)
            {
                pick = best;
                return true;
            }

            return TryPickByProximity(world, out pick);
        }

        private static bool TryPickByProximity(Vector2 world, out CommercialPadPlacedBuildingPick pick)
        {
            pick = null;
            float bestDistSq = UtilityPlacedBuildingPointerRules.PickRadius
                * UtilityPlacedBuildingPointerRules.PickRadius;
            CommercialPadPlacedBuildingPick best = null;

            UtilityPlacedBuildingMarkerTag[] utilityTags = Object.FindObjectsByType<UtilityPlacedBuildingMarkerTag>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < utilityTags.Length; i++)
            {
                UtilityPlacedBuildingMarkerTag tag = utilityTags[i];
                if (tag == null || string.IsNullOrWhiteSpace(tag.BuildingCode))
                {
                    continue;
                }

                float distSq = ((Vector2)tag.transform.position - world).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = CommercialPadPlacedBuildingPick.Utility(tag.BuildingCode, tag.gameObject);
                }
            }

            CommercialPadPlacedBuildingMarkerTag[] commercialTags = Object.FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < commercialTags.Length; i++)
            {
                CommercialPadPlacedBuildingMarkerTag tag = commercialTags[i];
                if (tag == null || string.IsNullOrWhiteSpace(tag.BuildingId))
                {
                    continue;
                }

                float distSq = ((Vector2)tag.transform.position - world).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = CommercialPadPlacedBuildingPick.Commercial(tag.BuildingId, tag.InstanceGuid, tag.gameObject);
                }
            }

            if (best == null)
            {
                return false;
            }

            pick = best;
            return true;
        }

        private static bool TryFromCollider(
            Collider2D col,
            Vector2 world,
            out CommercialPadPlacedBuildingPick pick,
            out float distSq)
        {
            pick = null;
            distSq = float.MaxValue;
            if (col == null)
            {
                return false;
            }

            UtilityPlacedBuildingMarkerTag utilityTag = col.GetComponent<UtilityPlacedBuildingMarkerTag>();
            if (utilityTag != null && !string.IsNullOrWhiteSpace(utilityTag.BuildingCode)
                && UtilityBlueprintRegistry.IsUtilityBuildingCode(utilityTag.BuildingCode))
            {
                distSq = ((Vector2)utilityTag.transform.position - world).sqrMagnitude;
                pick = CommercialPadPlacedBuildingPick.Utility(utilityTag.BuildingCode, utilityTag.gameObject);
                return true;
            }

            CommercialPadPlacedBuildingMarkerTag commercialTag = col.GetComponent<CommercialPadPlacedBuildingMarkerTag>();
            if (commercialTag != null && !string.IsNullOrWhiteSpace(commercialTag.BuildingId))
            {
                distSq = ((Vector2)commercialTag.transform.position - world).sqrMagnitude;
                pick = CommercialPadPlacedBuildingPick.Commercial(
                    commercialTag.BuildingId,
                    commercialTag.InstanceGuid,
                    commercialTag.gameObject);
                return true;
            }

            if (!CommercialPadPlacedBuildingPickRules.TryParseMarkerName(
                    col.gameObject.name,
                    out string buildingId,
                    out string guidSuffix))
            {
                return false;
            }

            if (!CommercialPadPlacedBuildingPickRules.IsStorableCommercialPadBuilding(buildingId))
            {
                return false;
            }

            distSq = ((Vector2)col.transform.position - world).sqrMagnitude;
            if (UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId))
            {
                pick = CommercialPadPlacedBuildingPick.Utility(buildingId, col.gameObject);
                return true;
            }

            string instanceGuid = string.Empty;
            CommercialPadPlacedBuildingResolveBridge.TryResolveInstanceGuid(guidSuffix, out instanceGuid);
            pick = CommercialPadPlacedBuildingPick.Commercial(buildingId, instanceGuid, col.gameObject);
            return true;
        }
    }
}
