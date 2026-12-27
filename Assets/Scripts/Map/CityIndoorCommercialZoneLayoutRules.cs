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

        /// <summary>
        /// The town grew on every side, mostly up the hill (<see cref="MarketHillLayoutRules"/>): the shops, doors and streets keep
        /// their places in the world, and so does every building already standing on the lots.
        /// </summary>
        public static readonly Vector3 ZoneCenter = new Vector3(2f, 7.5f, 0f);
        public static readonly Vector3 ZoneScale = new Vector3(108f, 71f, 1f);

        public static readonly Vector3 ShopLaneLocalOffset = new Vector3(-20f, -9.5f, 0f);
        public static readonly Vector3 ShopLaneScale = new Vector3(34f, 26f, 1f);

        public static readonly Vector3 BuildingPadLocalOffset = new Vector3(22f, -9.5f, 0f);
        public static readonly Vector3 BuildingPadScale = new Vector3(46f, 28f, 1f);

        public static readonly Vector3 RaidSpawnWorld = new Vector3(26f, -2f, 0f);
        public static readonly Vector3 MarketHallWorld = new Vector3(22f, -1f, 0f);

        /// <summary>The arch over the southern end of the avenue, at the edge of the town.</summary>
        public static readonly Vector3 CityExitDoorLocal = new Vector3(-1.3f, -23.4f, 0f);
        /// <summary>ฮีโร่โผล่ที่จุดวาร์ป CityExitDoor เมื่อเข้าจาก Main commerce hub.</summary>
        public static readonly Vector3 CitySpawnInFrontOfMainExit = ZoneReturnAnchorRules.ResolveInFrontOfGate(CityExitDoorLocal);

        /// <summary>Fifteen shops, five to a street, read from left to right and top to bottom.</summary>
        private static readonly string[] ShopGrid =
        {
            "Seed", "Livestock", "Material", "Building", "Wedding",
            "Pharmacy", "Cake", "Fortune", "Pet", "Construction",
            "Brewery", "Fishing", "OrangeFarm", "FishFarm", "ApeLoan"
        };

        public const int ShopRows = 3;
        public const int ShopColumns = 5;
        public const float ShopColumnPitch = 6f;
        public const float ShopRowPitch = 8.6f;
        private const float FirstShopX = -30f;
        private const float FirstShopFrontY = 6.4f;

        /// <summary>The door marker is 1.8 tall; its lower edge sits on the wall's lower edge.</summary>
        public const float DoorAboveShopFront = 0.9f;

        /// <summary>World y where the buildings of a row meet the pavement.</summary>
        public static float ShopFrontY(int row) => FirstShopFrontY - row * ShopRowPitch;

        public static float ShopColumnX(int column) => FirstShopX + column * ShopColumnPitch;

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
                    return ZoneReturnAnchorRules.ResolveInFrontOfGate(exit.position);
                }

                return root.TransformPoint(CitySpawnInFrontOfMainExit);
            }

            return CitySpawnInFrontOfMainExit;
        }

        /// <summary>The ground of the lots, in the world.</summary>
        public static Rect BuildingPad => new Rect(ZoneCenter + BuildingPadLocalOffset - BuildingPadScale * 0.5f, BuildingPadScale);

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
            var doors = new Dictionary<string, Vector3>();
            for (int i = 0; i < ShopGrid.Length; i++)
            {
                doors["Door_" + ShopGrid[i]] = new Vector3(ShopColumnX(i % ShopColumns),
                    ShopFrontY(i / ShopColumns) + DoorAboveShopFront, 0f);
            }

            return doors;
        }
    }
}
