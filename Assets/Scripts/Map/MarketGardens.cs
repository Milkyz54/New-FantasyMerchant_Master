using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    public static class MarketGardens
    {
        public static void Dress(Transform zone)
        {
            var lane = zone.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName);
            CoastMarketArt.Cover(lane, CoastMarketArt.Cut(0,0,680,400),34,20,2);
            var roads = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            for (int i = 0; i < roads.Count; i++)
                CoastMarketArt.Cover(zone.Find("MarketSidewalk_" + i), CoastMarketArt.Cut(0,400,640,76),
                    roads[i][1].x - roads[i][0].x, CityIndoorSidewalkPathLayoutRules.PavementWidth,3);
            if (zone.Find("StreetGardens")) return;
            Transform garden = new GameObject("StreetGardens").transform;
            garden.SetParent(zone, false);
            garden.localPosition = -zone.localPosition;
            for (int row = 0; row < 3; row++)
            for (int column = 0; column < 6; column++)
            {
                int k = row * 6 + column;
                var p = new Vector2(-33 + column * 6, 3 - row * 5);
                Plant(garden, "Tree" + k, CoastMarketArt.Cut(682 + (column + row) % 3 * 46,162,44,50),
                    p + Vector2.up * .49f,1.76f,2, new Vector2(.64f,.68f),-.49f);
                Plant(garden, "Grass" + k, CoastMarketArt.Cut(860,164,28,20),
                    p + Vector2.left * .72f,.96f,.68f,new Vector2(.75f,.48f),0);
                Plant(garden, "Stone" + k, CoastMarketArt.Cut(824,164,30,18),
                    p + Vector2.right * .72f,.94f,.56f,new Vector2(.82f,.48f),0);
            }

            // Cats use the verges, never the population root or the door colliders.
            for (int i = 0; i < 3; i++)
            {
                var cat = new GameObject("MarketCat_" + i, typeof(SpriteRenderer));
                cat.transform.SetParent(garden, false);
                cat.transform.localPosition = new Vector3(-29 + i * 10, i == 1 ? -11.85f : 7.85f);
                cat.transform.localScale = Vector3.one * .76f;
                cat.AddComponent<MarketWalkerArt>().Setup(cat.GetComponent<SpriteRenderer>(), i, true);
            }
        }

        private static void Plant(Transform parent, string id, Sprite sprite, Vector2 point,
            float width, float height, Vector2 footprint, float yOffset)
        {
            var art = CoastMarketArt.Place(parent,id,sprite,point,width,height,5);
            art.tag = WorldMovementTagDefinitions.Solid;
            var box = art.gameObject.AddComponent<BoxCollider2D>();
            var scale = art.transform.lossyScale;
            box.offset = new Vector2(0, yOffset / scale.y);
            box.size = new Vector2(footprint.x / scale.x, footprint.y / scale.y);
        }
    }
}
