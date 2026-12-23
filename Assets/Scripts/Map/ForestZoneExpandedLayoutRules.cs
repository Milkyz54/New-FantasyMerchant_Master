using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L8.2 — ขนาดป่าใหญ่ + ตำแหน่ง LakeZoneGate กลางล่าง (ไม่แก้ <c>ForestZoneSceneBootstrap</c>).</summary>
    public static class ForestZoneExpandedLayoutRules
    {
        /// <summary>The land the hero can walk, as large as the market; see <see cref="ForestHillLayoutRules"/>.</summary>
        public static readonly Vector3 ForestTrailScale = new Vector3(ForestHillLayoutRules.ZoneScale.x, ForestHillLayoutRules.ZoneScale.y, 1f);
        public static readonly Vector3 ForestTrailLocalPosition = ForestHillLayoutRules.ZoneCenter;
        public static readonly Vector3 LakeGateLocalPosition = new Vector3(0f, -9f, 0f);
        /// <summary>ฮีโร่โผล่หน้า LakeZoneGate เมื่อกลับจาก Lake (§L8.3).</summary>
        public static readonly Vector3 ForestSpawnInFrontOfLakeGate = new Vector3(0f, -6.5f, 0f);
        public static readonly Vector3 LakeGateScale = new Vector3(3f, 3f, 1f);
        public static readonly Color LakeGateColor = new Color(0.1f, 0.45f, 0.75f, 1f);

        public static readonly Vector3 ForestExitLocalPosition = new Vector3(-32f, -6f, 0f);
        /// <summary>ฮีโร่โผล่หน้า ForestExitPortal เมื่อเข้าจาก Main (§L8).</summary>
        public static readonly Vector3 ForestSpawnInFrontOfMainExit = new Vector3(-29.5f, -6f, 0f);
        /// <summary>The kappa's pool, below the great falls. The picture is wider; this is the deep middle.</summary>
        public static readonly Vector3 WaterZoneLocalPosition = new Vector3(0f, 6.1f, 0f);
        public static readonly Vector3 WaterZoneScale = new Vector3(14.6f, 4.6f, 1f);
        public static readonly Vector3 DungeonGateLocalPosition = new Vector3(32f, -6f, 0f);

        public static Vector3 ResolveForestSpawnWorld()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                return root.TransformPoint(ForestSpawnInFrontOfLakeGate);
            }

            return ForestSpawnInFrontOfLakeGate;
        }

        public static Vector3 ResolveForestSpawnFromMain()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                Transform portal = root.Find("ForestExitPortal");
                if (portal != null)
                {
                    return portal.position + new Vector3(2.5f, 0f, 0f);
                }

                return root.TransformPoint(ForestSpawnInFrontOfMainExit);
            }

            return ForestSpawnInFrontOfMainExit;
        }
    }
}
