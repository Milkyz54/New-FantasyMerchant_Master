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
                        LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition,
                        new Vector3(0f, -2.6f, 0f));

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

        private static Vector3 ResolveInFrontOfGate(string gateName, Vector3 gateLocalFallback, Vector3 offsetFromGate)
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                Transform gate = root.Find(gateName);
                if (gate != null)
                {
                    return gate.position + offsetFromGate;
                }
            }

            GameObject gateGo = GameObject.Find(gateName);
            if (gateGo != null)
            {
                return gateGo.transform.position + offsetFromGate;
            }

            root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                return root.TransformPoint(gateLocalFallback + offsetFromGate);
            }

            return gateLocalFallback + offsetFromGate;
        }
    }
}
