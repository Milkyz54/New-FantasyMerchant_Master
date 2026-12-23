using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Split commercial pad visuals: shop lane (left) + building pad (right).</summary>
    public static class CityIndoorCommercialZoneVisualBootstrap
    {
        private static readonly Color GroundColor = new Color(0.55f, 0.52f, 0.48f, 1f);
        private static readonly Color ShopLaneColor = new Color(0.5f, 0.56f, 0.46f, 0.55f);
        private static readonly Color BuildingPadColor = new Color(0.62f, 0.54f, 0.44f, 0.55f);
        private static readonly Color DividerColor = new Color(0.92f, 0.88f, 0.72f, 0.85f);

        public static Transform EnsureZoneRoot(Transform cityIndoorRoot)
        {
            if (cityIndoorRoot == null)
            {
                return null;
            }

            Transform zone = cityIndoorRoot.Find(CityIndoorCommercialZoneLayoutRules.ZoneRootName);
            if (zone == null)
            {
                GameObject zoneGo = new GameObject(CityIndoorCommercialZoneLayoutRules.ZoneRootName);
                zoneGo.transform.SetParent(cityIndoorRoot, false);
                zone = zoneGo.transform;
            }

            zone.localPosition = CityIndoorCommercialZoneLayoutRules.ZoneCenter;
            zone.localScale = Vector3.one;

            EnsureSpriteChild(zone, "CommercialZone_Ground", Vector3.zero, CityIndoorCommercialZoneLayoutRules.ZoneScale, GroundColor, 1);
            EnsureSpriteChild(
                zone,
                CityIndoorCommercialZoneLayoutRules.ShopLaneName,
                CityIndoorCommercialZoneLayoutRules.ShopLaneLocalOffset,
                CityIndoorCommercialZoneLayoutRules.ShopLaneScale,
                ShopLaneColor,
                2);
            EnsureSpriteChild(
                zone,
                CityIndoorCommercialZoneLayoutRules.BuildingPadName,
                CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset,
                CityIndoorCommercialZoneLayoutRules.BuildingPadScale,
                BuildingPadColor,
                2);
            EnsureSpriteChild(
                zone,
                CityIndoorCommercialZoneLayoutRules.DividerName,
                Vector3.left * CityIndoorCommercialZoneLayoutRules.ZoneCenter.x,
                new Vector3(0.25f, CityIndoorCommercialZoneLayoutRules.ZoneScale.y, 1f),
                DividerColor,
                3);

            var rows = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            for (int i = 0; i < rows.Count; i++)
            {
                Vector3 left = rows[i][0];
                Vector3 right = rows[i][1];
                EnsureSpriteChild(zone, $"MarketSidewalk_{i}", (left + right) * 0.5f - zone.localPosition,
                    new Vector3(right.x - left.x, CityIndoorSidewalkPathLayoutRules.PavementWidth, 1f),
                    new Color(0.86f, 0.79f, 0.63f, 0.42f), 3);
            }

            if (Application.isPlaying) MarketGardens.Dress(zone);
            return zone;
        }

        private static void EnsureSpriteChild(
            Transform parent,
            string childName,
            Vector3 localPos,
            Vector3 localScale,
            Color color,
            int sortingOrder)
        {
            Transform child = parent.Find(childName);
            if (child == null)
            {
                GameObject go = new GameObject(childName);
                go.transform.SetParent(parent, false);
                child = go.transform;
                child.gameObject.AddComponent<SpriteRenderer>();
            }

            child.localPosition = localPos;
            child.localScale = localScale;
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortingOrder;
        }

        private static Sprite CreateWhiteSprite()
        {
            // 64 ppu on the 4x4 whiteTexture made this 0.0625 unit, so CommercialZone_Ground at
            // localScale (72, 22) measured 4.5 x 1.375 — and WorldMovementPlayAreaBoundsRules takes the
            // commercial zone's play area straight from that object's bounds.
            return UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
        }
    }
}
