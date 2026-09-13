using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Expanded CityIndoor commercial hall — shops/NPCs on the left, building placement on the right.</summary>
    public static class CityIndoorCommercialZoneLayoutRules
    {
        public const string ZoneRootName = "CommercialZone";
        public const string ShopLaneName = "CommercialZone_ShopLane";
        public const string BuildingPadName = "CommercialZone_BuildingPad";
        public const string DividerName = "CommercialZone_Divider";

        public static readonly Vector3 ZoneCenter = new Vector3(0f, -2f, 0f);
        /// <summary>ขนาดเทียบ ForestTrail (§L8.2).</summary>
        public static readonly Vector3 ZoneScale = new Vector3(72f, 22f, 1f);

        public static readonly Vector3 ShopLaneLocalOffset = new Vector3(-18f, 0f, 0f);
        public static readonly Vector3 ShopLaneScale = new Vector3(34f, 20f, 1f);

        public static readonly Vector3 BuildingPadLocalOffset = new Vector3(18f, 0f, 0f);
        public static readonly Vector3 BuildingPadScale = new Vector3(34f, 20f, 1f);

        public static readonly Vector3 RaidSpawnWorld = new Vector3(26f, -2f, 0f);
        public static readonly Vector3 MarketHallWorld = new Vector3(22f, -1f, 0f);

        public static readonly Vector3 CityExitDoorLocal = new Vector3(0f, -6f, 0f);
        /// <summary>ฮีโร่โผล่ที่จุดวาร์ป CityExitDoor เมื่อเข้าจาก Main commerce hub.</summary>
        public static readonly Vector3 CitySpawnInFrontOfMainExit = new Vector3(0f, -5.5f, 0f);

        private static readonly Dictionary<string, Vector3> ShopDoorWorldByName = BuildShopDoorMap();

        public static bool TryGetShopDoorWorldPosition(string doorName, out Vector3 worldPosition)
        {
            if (string.IsNullOrWhiteSpace(doorName))
            {
                worldPosition = default;
                return false;
            }

            return ShopDoorWorldByName.TryGetValue(doorName.Trim(), out worldPosition);
        }

        public static Vector3 ResolveCitySpawnFromMain()
        {
            Transform root = GameObject.Find("CityIndoorRoot")?.transform;
            if (root != null)
            {
                Transform exit = root.Find("CityExitDoor");
                if (exit == null)
                {
                    exit = GameObject.Find("CityExitDoor")?.transform;
                }

                if (exit != null)
                {
                    return exit.position + new Vector3(0f, 0.5f, 0f);
                }

                return root.TransformPoint(CitySpawnInFrontOfMainExit);
            }

            return CitySpawnInFrontOfMainExit;
        }

        public static bool IsWorldPositionInBuildingPad(Vector3 worldPosition)
        {
            Vector3 local = worldPosition - ZoneCenter;
            float halfW = BuildingPadScale.x * 0.5f;
            float halfH = BuildingPadScale.y * 0.5f;
            Vector3 padCenter = BuildingPadLocalOffset;
            return local.x >= padCenter.x - halfW
                && local.x <= padCenter.x + halfW
                && local.y >= padCenter.y - halfH
                && local.y <= padCenter.y + halfH;
        }

        private static Dictionary<string, Vector3> BuildShopDoorMap()
        {
            const float topY = 3f;
            const float midY = -2f;
            const float lowY = -7f;

            return new Dictionary<string, Vector3>
            {
                { "Door_Seed", new Vector3(-30f, topY, 0f) },
                { "Door_Livestock", new Vector3(-24f, topY, 0f) },
                { "Door_Material", new Vector3(-18f, topY, 0f) },
                { "Door_Building", new Vector3(-12f, topY, 0f) },
                { "Door_Wedding", new Vector3(-6f, topY, 0f) },
                { "Door_Construction", new Vector3(-6f, midY, 0f) },
                { "Door_Pharmacy", new Vector3(-30f, midY, 0f) },
                { "Door_Cake", new Vector3(-24f, midY, 0f) },
                { "Door_Fortune", new Vector3(-18f, midY, 0f) },
                { "Door_Pet", new Vector3(-12f, midY, 0f) },
                { "Door_Brewery", new Vector3(-30f, lowY, 0f) },
                { "Door_Fishing", new Vector3(-24f, lowY, 0f) },
                { "Door_OrangeFarm", new Vector3(-18f, lowY, 0f) },
                { "Door_FishFarm", new Vector3(-12f, lowY, 0f) },
                { "Door_ApeLoan", new Vector3(-14f, -4.2f, 0f) }
            };
        }
    }
}
