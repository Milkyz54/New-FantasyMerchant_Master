using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Resolve spawn หน้า gate หลังซีนเป้าหมายโหลดแล้ว (§L8).</summary>
    public static class ZoneWarpSpawnPositionResolver
    {
        public static Vector3 Resolve(ZoneWarpSpawnKind kind)
        {
            switch (kind)
            {
                case ZoneWarpSpawnKind.LakeFromForest:
                    return ResolveInFrontOfGate(
                        "LakeForestExitGate",
                        LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition);

                case ZoneWarpSpawnKind.ForestFromLake:
                    return ForestZoneExpandedLayoutRules.ResolveForestSpawnWorld();

                case ZoneWarpSpawnKind.ForestFromMain:
                    return ForestZoneExpandedLayoutRules.ResolveForestSpawnFromMain();

                case ZoneWarpSpawnKind.CityFromMain:
                    return CityIndoorCommercialZoneLayoutRules.ResolveCitySpawnFromMain();

                default:
                    return Vector3.zero;
            }
        }

        private static Vector3 ResolveInFrontOfGate(string gateName, Vector3 gateLocalFallback)
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                Transform gate = root.Find(gateName);
                if (gate != null)
                {
                    return ZoneReturnAnchorRules.ResolveInFrontOfGate(gate.position);
                }
            }

            GameObject gateGo = GameObject.Find(gateName);
            if (gateGo != null)
            {
                return ZoneReturnAnchorRules.ResolveInFrontOfGate(gateGo.transform.position);
            }

            root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                return ZoneReturnAnchorRules.ResolveInFrontOfGate(root.TransformPoint(gateLocalFallback));
            }

            return ZoneReturnAnchorRules.ResolveInFrontOfGate(gateLocalFallback);
        }
    }
}
