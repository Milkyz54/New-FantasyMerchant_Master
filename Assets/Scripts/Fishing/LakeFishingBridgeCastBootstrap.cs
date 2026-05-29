using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.3 — โซน F ตกปลาคลุมทั้งสะพาน (ไม่แก้ FishingSpot.cs).</summary>
    public static class LakeFishingBridgeCastBootstrap
    {
        public static void EnsureBridgeCastZone()
        {
            GameObject bridge = GameObject.Find(LakeZoneContentLayoutRules.BridgeRootName);
            if (bridge == null)
            {
                return;
            }

            EnsureBridgeCastZone(bridge.transform);
        }

        public static void EnsureBridgeCastZone(Transform bridgeRoot)
        {
            if (bridgeRoot == null)
            {
                return;
            }

            Transform existing = bridgeRoot.Find(LakeFishingBridgeCastRules.BridgeCastSpotName);
            GameObject spotGo = existing != null ? existing.gameObject : new GameObject(LakeFishingBridgeCastRules.BridgeCastSpotName);
            if (existing == null)
            {
                spotGo.transform.SetParent(bridgeRoot, false);
            }

            spotGo.transform.localPosition = LakeFishingBridgeCastRules.ZoneLocalPosition;
            spotGo.transform.localScale = LakeFishingBridgeCastRules.ZoneScale;

            if (!spotGo.TryGetComponent(out BoxCollider2D col))
            {
                col = spotGo.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = LakeFishingBridgeCastRules.ZoneColliderSize;

            FishingSpot spot = spotGo.GetComponent<FishingSpot>() ?? spotGo.AddComponent<FishingSpot>();
            spot.ConfigureZone(FishRarity.Common);

            if (!spotGo.TryGetComponent<FishingSpotLakeDriver>(out _))
            {
                spotGo.AddComponent<FishingSpotLakeDriver>();
            }
        }
    }
}
