using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L8.2 — LakeZone = ทะเลทราย + ทะเล (spawn / สีพื้น).</summary>
    public static class LakeZoneBiomeLayoutRules
    {
        public static readonly Vector3 PlayerSpawnPosition = new Vector3(0f, 2f, 0f);
        /// <summary>The land the hero can walk, as large as the market; see <see cref="LakeHillLayoutRules"/>.</summary>
        public static readonly Vector3 DesertGroundScale = new Vector3(LakeHillLayoutRules.ZoneScale.x, LakeHillLayoutRules.ZoneScale.y, 1f);
        public static readonly Vector3 DesertGroundLocalPosition = LakeHillLayoutRules.ZoneCenter;
        public static readonly Color DesertGroundColor = new Color(0.86f, 0.74f, 0.48f, 1f);
        /// <summary>The water, open to the east and south. Its picture is painted by Doc/Dev/PixelArt/grounds.py from the same edges.</summary>
        public static readonly Vector3 SeaZoneLocalPosition = new Vector3(31f, -13.5f, 0f);
        public static readonly Vector3 SeaZoneScale = new Vector3(48f, 25f, 1f);
        public static readonly Color SeaZoneColor = new Color(0.12f, 0.55f, 0.82f, 1f);

        /// <summary>At the northern edge, on the upper terrace above the steps: the whole shore lies below whoever arrives.</summary>
        public static readonly Vector3 ForestExitGateLocalPosition = new Vector3(-6f, 35.2f, 0f);
        public static readonly Vector3 ForestExitGateScale = new Vector3(2.5f, 2.5f, 1f);
        public static readonly Color ForestExitGateColor = new Color(0.35f, 0.65f, 0.35f, 1f);

        public static Vector3 ResolveLakeSpawnWorld()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root != null)
            {
                return root.TransformPoint(PlayerSpawnPosition);
            }

            return PlayerSpawnPosition;
        }
    }
}
