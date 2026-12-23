using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Lawns, streets, trees and lamps around the market's shop buildings.</summary>
    public static class MarketGardens
    {
        private static readonly string[] Trees = { "tree0", "tree1", "tree2", "tree3" };

        public static void Dress(Transform zone)
        {
            if (zone.Find("StreetGardens/Ground_City")) return;
            var roads = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            Transform garden = zone.Find("StreetGardens");
            bool planted = garden;
            if (!planted)
            {
                garden = new GameObject("StreetGardens").transform;
                garden.SetParent(zone, false);
                garden.localPosition = -zone.localPosition;
            }
            // One painting holds the lawns, streets, avenue and square; without it each square gets its own tiles.
            bool painted = WorldArt.LayGround(garden, "City");
            Floor("CommercialZone_Ground", "t_grass", WorldArt.Ground);
            Floor(CityIndoorCommercialZoneLayoutRules.BuildingPadName, "t_plaza", WorldArt.Path);
            for (int i = 0; i < roads.Count; i++) Floor("MarketSidewalk_" + i, "t_street", WorldArt.Path);
            WorldArt.Hide(Child(zone, CityIndoorCommercialZoneLayoutRules.ShopLaneName));
            WorldArt.Hide(Child(zone, CityIndoorCommercialZoneLayoutRules.DividerName));
            if (planted) return;

            void Floor(string square, string tile, int order)
            {
                if (painted) WorldArt.Hide(Child(zone, square));
                else WorldArt.Cover(Child(zone, square), tile, order);
            }

            Vector2 centre = CityIndoorCommercialZoneLayoutRules.ZoneCenter;
            Vector2 size = CityIndoorCommercialZoneLayoutRules.ZoneScale;
            var town = new Rect(centre - size * .5f, size);
            WorldScenery.Surround(garden, town, "t_grass", Trees);

            Bounds pad = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            float roadEnd = roads[0][1].x;
            if (!painted) WorldArt.PlaceArea(garden, "Avenue", "t_avenue",
                Rect.MinMaxRect(roadEnd, town.yMin + 1f, pad.max.x + 2f, town.yMax - 1f), WorldArt.Path);

            for (int row = 0; row < CityIndoorCommercialZoneLayoutRules.ShopRows; row++)
            {
                float front = CityIndoorCommercialZoneLayoutRules.ShopFrontY(row);
                float street = roads[row][0].y;
                float half = CityIndoorSidewalkPathLayoutRules.PavementWidth * .5f;
                float width = roads[row][1].x - roads[row][0].x;
                if (!painted) WorldArt.PlaceArea(garden, "KerbNear" + row, "kerb", new Rect(roads[row][0].x, street + half - .125f, width, .25f), WorldArt.Flat);
                if (!painted) WorldArt.PlaceArea(garden, "KerbFar" + row, "kerb", new Rect(roads[row][0].x, street - half - .125f, width, .25f), WorldArt.Flat);

                // One planted gap on each side of every shop. The feet stay behind the pavement's edge.
                for (int column = 0; column <= CityIndoorCommercialZoneLayoutRules.ShopColumns; column++)
                {
                    int k = row * (CityIndoorCommercialZoneLayoutRules.ShopColumns + 1) + column;
                    float x = CityIndoorCommercialZoneLayoutRules.ShopColumnX(column)
                        - CityIndoorCommercialZoneLayoutRules.ShopColumnPitch * .5f;
                    WorldScenery.Plant(garden, "Tree" + k, Trees[(column + row) % 4], new Vector2(x, front + 1.3f), new Vector2(.64f, .5f));
                    WorldScenery.Plant(garden, "Grass" + k, "bush" + (column + row) % 2, new Vector2(x - .3f, front + .4f), new Vector2(.75f, .45f));
                    WorldScenery.Plant(garden, "Stone" + k, "rock1", new Vector2(x + .34f, front + .02f), new Vector2(.7f, .4f));
                    if (column == 0) continue;
                    WorldScenery.Plant(garden, "Lamp" + k, "lamp", new Vector2(x - 3f, street - half - .1f), new Vector2(.3f, .16f));
                }
            }

            Flowers(garden, town, pad.max.x);

            // Cats use the verges, never the population root or the door colliders.
            for (int i = 0; i < 3; i++)
            {
                var cat = new GameObject("MarketCat_" + i, typeof(SpriteRenderer));
                cat.transform.SetParent(garden, false);
                cat.transform.localPosition = new Vector3(-29 + i * 10, i == 1 ? town.yMin + .55f : town.yMax - .55f);
                cat.transform.localScale = Vector3.one * .76f;
                cat.AddComponent<MarketWalkerArt>().Setup(cat.GetComponent<SpriteRenderer>(), i, true);
            }
        }

        // The lawns above and below the building lots; the lots themselves stay clear.
        private static void Flowers(Transform garden, Rect town, float laneEnd)
        {
            float lotHalf = CityIndoorCommercialZoneLayoutRules.BuildingPadScale.y * .5f;
            float top = town.center.y + lotHalf, bottom = town.center.y - lotHalf;
            for (int i = 0; i < 9; i++)
            {
                float x = laneEnd + 5f + i * 3.7f;
                WorldArt.Place(garden, "FlowersTop" + i, "flowers" + i % 4, new Vector2(x, top + .7f), WorldArt.Flat);
                WorldArt.Place(garden, "FlowersLow" + i, "flowers" + (i + 2) % 4, new Vector2(x, bottom - 1.2f), WorldArt.Flat);
                WorldScenery.Plant(garden, "ParkTree" + i, Trees[i % 4], new Vector2(x + 1.8f, top + 1.7f), new Vector2(.64f, .5f));
                if (i % 2 == 0)
                    WorldScenery.Plant(garden, "ParkBench" + i, "bench", new Vector2(x + 1.8f, bottom - 1.4f), new Vector2(1.7f, .4f));
                else
                    WorldScenery.Plant(garden, "ParkTreeLow" + i, Trees[(i + 1) % 4], new Vector2(x + 1.8f, bottom - 3.2f), new Vector2(.64f, .5f));
            }
        }

        private static GameObject Child(Transform zone, string name)
        {
            Transform child = zone.Find(name);
            return child ? child.gameObject : null;
        }
    }
}
