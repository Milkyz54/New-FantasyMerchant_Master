using System.Collections.Generic;
using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Lawns, streets, trees and lamps around the market's shop buildings.</summary>
    public static class MarketGardens
    {
        /// <summary>The same full-grown trees, at the same size, as around the house and in the forest.</summary>
        internal static readonly string[] Trees = { "grand0", "grand1", "grand3", "birch", "grand4", "fir0", "grand2", "fir1" };
        /// <summary>Between the shops: round crowns only, so the row of roofs keeps an even line.</summary>
        private static readonly string[] Avenue = { "grand0", "grand4", "grand3", "grand1", "grand0", "grand2" };
        internal static readonly Vector2 TreeFoot = new(.64f, .5f);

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
            SpriteRenderer picture = WorldArt.LayGround(garden, "City");
            bool painted = picture;
            if (painted) picture.transform.localPosition = CityIndoorCommercialZoneLayoutRules.ZoneCenter;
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
            WorldScenery.Surround(garden, town, "t_meadow", Trees);

            Bounds pad = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            float roadEnd = roads[0][1].x;
            if (!painted) WorldArt.PlaceArea(garden, "Avenue", "t_avenue",
                Rect.MinMaxRect(roadEnd, pad.min.y - 9f, pad.max.x + 2f, pad.max.y + 8f), WorldArt.Path);

            var between = new List<(Transform, Vector2)>();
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
                    // The gap is too narrow to walk into, so its tree is felled from the pavement, over the bush and the stone.
                    if (WorldScenery.Plant(garden, "Tree" + k, Avenue[(column + row * 2) % Avenue.Length], new Vector2(x, front + 1.3f), TreeFoot) is { } tree)
                        between.Add((tree.transform, garden.TransformPoint(new Vector3(x, front))));
                    WorldScenery.Plant(garden, "Grass" + k, "bush" + (column + row) % 2, new Vector2(x - .3f, front + .4f), new Vector2(.75f, .45f));
                    WorldScenery.Plant(garden, "Stone" + k, "rock1", new Vector2(x + .34f, front + .02f), new Vector2(.7f, .4f));
                    if (column == 0) continue;
                    WorldScenery.Plant(garden, "Lamp" + k, "lamp", new Vector2(x - 3f, street - half - .1f), new Vector2(.3f, .16f));
                }
            }

            MarketHill.Dress(zone);
            var keeper = FantasyMerchant.Farm.SceneryGather.Tend(zone, town);
            foreach (var (tree, spot) in between) keeper.ReachFrom(tree, spot);

            // Cats use the verges, never the population root or the door colliders.
            for (int i = 0; i < 3; i++)
            {
                var cat = new GameObject("MarketCat_" + i, typeof(SpriteRenderer));
                cat.transform.SetParent(garden, false);
                cat.transform.localPosition = new Vector3(-29 + i * 10, i == 1 ? pad.min.y + 4.4f : pad.max.y + 1.9f);
                cat.transform.localScale = Vector3.one * .76f;
                cat.AddComponent<MarketWalkerArt>().Setup(cat.GetComponent<SpriteRenderer>(), i, true);
            }
        }

        private static GameObject Child(Transform zone, string name)
        {
            Transform child = zone.Find(name);
            return child ? child.gameObject : null;
        }
    }
}
