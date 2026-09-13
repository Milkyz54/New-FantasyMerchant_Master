using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.3 — จุดกด F ตกปลาบนปลายสะพาน (local ใต้ LakeFishingBridge).</summary>
    public static class LakeFishingBridgeCastRules
    {
        public const string BridgeCastSpotName = "FishingSpot_BridgeEnd";

        public static readonly Vector3 ZoneLocalPosition = new Vector3(6.4f, -0.85f, 0f);
        public static readonly Vector2 ZoneColliderSize = new Vector2(14f, 3.8f);
        public static readonly Vector3 ZoneScale = new Vector3(1f, 1f, 1f);
    }
}
