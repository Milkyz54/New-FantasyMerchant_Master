using System.Collections.Generic;
using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Builds the living quarter of the market town over its painted ground: homes with their yards, the terrace walls, the park,
    /// and trees and flowers wherever they hide neither a lane nor a front door. Nobody trades here; it is there to be lived in.
    /// </summary>
    public static class MarketHill
    {
        public const string RootName = "Hillside";
        private const float TreeSpacing = 2.6f;
        private const int Trees = 150, Blooms = 330;

        private static readonly string[] Low = { "bush0", "hydrangea0", "bush1", "hydrangea1", "bush0", "hydrangea2" };
        private static readonly string[] Floor = { "bed0", "flowers0", "bed3", "tallgrass", "bed1", "flowers2", "bed6", "fern", "bed2", "flowers3", "bed7", "tallgrass", "bed5", "flowers1", "bed6" };
        private static readonly string[] Beds = { "bed0", "bed1", "bed2", "bed3", "bed5", "bed6", "bed7" };
        // What a family keeps beside the house: picture, solid foot.
        private static readonly (string Id, Vector2 Foot)[] Yard =
        {
            ("vegbed0", new(2.1f, .9f)), ("laundry0", new(2.8f, .2f)), ("handcart", new(1.8f, .4f)), ("vegbed1", new(2.1f, .9f)), ("laundry1", new(2.8f, .2f)), ("well", new(1.7f, .7f)), ("hay", new(1.3f, .5f)),
        };

        /// <summary>Places where the townsfolk like to stop, with the lane they reach them from close by.</summary>
        public static readonly Vector2[] Benches =
        {
            new(-21f, 23.1f), new(-5.6f, 23.1f), new(17.4f, 23.1f), new(33f, 23.1f), new(-31.5f, 34.7f), new(-14f, 34.7f), new(9.7f, 34.7f), new(24.4f, 34.7f), new(12f, -23.1f), new(29f, -23.2f), new(-10f, -21.6f),
        };

        public static readonly Vector2 Bandstand = new(37f, -22.2f);

        public static void Dress(Transform zone)
        {
            if (zone.Find(RootName)) return;
            Transform root = new GameObject(RootName).transform;
            root.SetParent(zone, false);
            root.localPosition = -zone.localPosition;
            var taken = new List<Rect>();

            MarketHillLayoutRules.Build(root);
            Homes(root, taken);
            Park(root, taken);
            int way = 0;
            GateWalk.Lay(root, "gate_home", CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal, MarketHillLayoutRules.HomeWay, CityIndoorSidewalkPathLayoutRules.PavementWidth * .5f,
                (id, at, foot) => MarketHillLayoutRules.Paved(at, .1f) ? null : Put(root, taken, "HomeWay" + way++, id, at, foot));
            Lamps(root, taken);
            Plants(root, taken);
            root.gameObject.AddComponent<MarketHillFolk>();
        }

        private static void Homes(Transform root, List<Rect> taken)
        {
            for (int i = 0; i < MarketHillLayoutRules.Homes.Length; i++)
            {
                MarketHillLayoutRules.Home home = MarketHillLayoutRules.Homes[i];
                SpriteRenderer house = WorldArt.Place(root, "Home" + i, "home" + home.Look, home.Door);
                if (!house) return;
                Vector2 foot = MarketHillLayoutRules.HomeFoot;
                WorldArt.Block(house.gameObject, foot, new Vector2(0f, .4f + foot.y * .5f));
                taken.Add(Rect.MinMaxRect(home.Door.x - 2.5f, home.Door.y - .2f, home.Door.x + 2.5f, home.Door.y + 3f));
            }
            for (int i = 0; i < MarketHillLayoutRules.Homes.Length; i++)
            {
                Vector2 door = MarketHillLayoutRules.Homes[i].Door;
                float yard = door.y - MarketHillLayoutRules.Gates[i].y;
                if (yard > 2.3f)
                {
                    float line = door.y - .95f;
                    foreach (int side in new[] { -1, 1 })
                        if ((i + side) % 3 != 0) Put(root, taken, $"Picket{i}_{side}", "picket", new Vector2(door.x + side * 1.8f, line), new Vector2(2f, .2f));
                    Put(root, taken, "Mailbox" + i, "mailbox", new Vector2(door.x + (i % 2 == 0 ? .95f : -.95f), line - .08f), new Vector2(.3f, .15f));
                }
                var (id, size) = Yard[i % Yard.Length];
                float beside = 2.6f + size.x * .5f;
                for (int side = i % 2 == 0 ? 1 : -1, n = 0; n < 2; n++, side = -side)
                    if (Put(root, taken, "Yard" + i, id, new Vector2(door.x + side * beside, door.y + .25f), size)) break;
            }
        }

        private static void Park(Transform root, List<Rect> taken)
        {
            WorldTerraces.Pond(root, "ParkPond", MarketHillLayoutRules.PondMiddle, MarketHillLayoutRules.PondSize);
            Put(root, taken, "Bandstand", "gazebo", Bandstand, new Vector2(3.7f, 1.2f));
            Put(root, taken, "PondWillow", "willow", new Vector2(11f, -20.4f), MarketGardens.TreeFoot);
            Put(root, taken, "PondWillowEast", "willow", new Vector2(28.6f, -20.2f), MarketGardens.TreeFoot);
            for (int i = 0; i < Benches.Length; i++) Put(root, taken, "Bench" + i, "bench", Benches[i], new Vector2(1.7f, .4f));
        }

        private static void Lamps(Transform root, List<Rect> taken)
        {
            int n = 0;
            foreach (WorldPath lane in MarketHillLayoutRules.Lanes)
                for (int i = 6; i < lane.Line.Count - 4; i += 15)
                {
                    Vector2 along = (lane.Line[i + 1] - lane.Line[i - 1]).normalized;
                    var side = new Vector2(-along.y, along.x) * (n % 2 == 0 ? 1f : -1f);
                    foreach (int turn in new[] { 1, -1 })
                    {
                        Vector2 spot = lane.Line[i] + side * (turn * (MarketHillLayoutRules.LaneHalfWidth + .3f));
                        if (MarketHillLayoutRules.KeepClear(spot, .05f) || !Put(root, taken, "Lamp" + n, "lamp", spot, new Vector2(.3f, .16f))) continue;
                        n++;
                        break;
                    }
                }
        }

        private static void Plants(Transform root, List<Rect> taken)
        {
            var random = new System.Random(20261223);
            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
            Vector2 centre = CityIndoorCommercialZoneLayoutRules.ZoneCenter, size = CityIndoorCommercialZoneLayoutRules.ZoneScale;
            var town = new Rect(centre - size * .5f, size);
            var trunks = new List<Vector2>();
            for (int i = 0, n = 0; i < 5200 && n < Trees; i++)
            {
                var spot = new Vector2(Next(town.xMin + .8f, town.xMax - .8f), Next(town.yMin + .4f, town.yMax - .4f));
                if (trunks.Exists(other => (other - spot).sqrMagnitude < TreeSpacing * TreeSpacing)) continue;
                bool tall = !Hides(spot, 4.1f, 1.5f);
                if (!tall && Hides(spot, 1.1f, .6f)) continue;
                string id = tall ? MarketGardens.Trees[random.Next(MarketGardens.Trees.Length)] : Low[random.Next(Low.Length)];
                Vector2 foot = tall ? MarketGardens.TreeFoot : new Vector2(1f, .45f);
                if (!Put(root, taken, (tall ? "HillTree" : "HillBush") + n, id, spot, foot)) continue;
                trunks.Add(spot);
                n++;
            }

            // Flower borders: along the foot of the walls, on their rims, beside the lots, then all over the lawns.
            int bloom = 0;
            for (float x = town.xMin + 1.5f; x < town.xMax - 1f; x += 2.7f)
            {
                for (int wall = 0; wall < MarketHillLayoutRules.Rims.Length; wall++)
                {
                    float top = MarketHillLayoutRules.RimAt(wall, x);
                    Bloom(new Vector2(x, top - MarketHillLayoutRules.WallHeight - .42f), .02f, Beds[random.Next(Beds.Length)]);
                    Bloom(new Vector2(x + Next(.6f, 1.8f), top + .28f), 0f, "flowers" + random.Next(4));
                }
                if (x > 2f && x < 47f) WorldArt.Place(root, "Border" + bloom++, Beds[random.Next(Beds.Length)], new Vector2(x, 12.55f), WorldArt.Flat);
                if (x > 2f && x < 47f) WorldArt.Place(root, "Border" + bloom++, Beds[random.Next(Beds.Length)], new Vector2(x + .9f, -18.1f), WorldArt.Flat);
            }
            for (int i = 0; i < Blooms; i++)
                Bloom(new Vector2(Next(town.xMin + 1f, town.xMax - 1f), Next(town.yMin + .4f, town.yMax - 1f)), .1f, Floor[random.Next(Floor.Length)]);

            void Bloom(Vector2 spot, float margin, string id)
            {
                if (MarketHillLayoutRules.OnWall(spot + Vector2.up * .1f) || MarketHillLayoutRules.OnFlight(spot, .8f) || MarketHillLayoutRules.Paved(spot, margin)
                    || MarketHillLayoutRules.Paved(spot + Vector2.up * .7f, margin) || (margin > .05f && MarketHillLayoutRules.KeepClear(spot, margin))) return;
                foreach (Rect other in taken) if (other.Contains(spot)) return;
                WorldArt.Place(root, "Bloom" + bloom++, id, spot, WorldArt.Flat);
            }
        }

        // A crown over a lane, the steps, a front door or a shop the player has built would hide what is there.
        private static bool Hides(Vector2 foot, float height, float half)
        {
            Vector2 lots = CityIndoorCommercialZoneLayoutRules.ZoneCenter + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset, reach = CityIndoorCommercialZoneLayoutRules.BuildingPadScale * .5f;
            float edge = lots.y - reach.y;
            if (foot.y < edge && foot.y + height > edge + 1.4f && Mathf.Abs(foot.x - lots.x) < reach.x + half) return true;
            for (float y = 0f; y <= height; y += .7f)
                for (int side = -1; side <= 1; side++)
                    if ((y < .1f && MarketHillLayoutRules.KeepClear(foot + Vector2.right * (side * half * .5f), .3f))
                        || (y > .1f && (MarketHillLayoutRules.Paved(foot + new Vector2(side * half, y)) || MarketHillLayoutRules.OnFlight(foot + new Vector2(side * half, y))))) return true;
            foreach (MarketHillLayoutRules.Home home in MarketHillLayoutRules.Homes)
                if (foot.y < home.Door.y && foot.y + height > home.Door.y - .3f && Mathf.Abs(foot.x - home.Door.x) < 2f + half) return true;
            foreach (Vector2 bench in Benches)
                if (foot.y < bench.y && foot.y + height > bench.y && Mathf.Abs(foot.x - bench.x) < .8f + half) return true;
            return foot.y < Bandstand.y && foot.y + height > Bandstand.y && Mathf.Abs(foot.x - Bandstand.x) < 2.2f + half;
        }

        private static SpriteRenderer Put(Transform root, List<Rect> taken, string name, string id, Vector2 spot, Vector2 foot)
        {
            var area = new Rect(spot.x - foot.x * .5f - .08f, spot.y - .05f, foot.x + .16f, foot.y + .1f);
            foreach (Rect other in taken) if (other.Overlaps(area)) return null;
            foreach (float x in new[] { area.xMin, area.center.x, area.xMax })
                if (MarketHillLayoutRules.Paved(new Vector2(x, area.yMin)) || MarketHillLayoutRules.Paved(new Vector2(x, area.yMax))
                    || MarketHillLayoutRules.OnWall(new Vector2(x, area.yMin)) || MarketHillLayoutRules.OnWall(new Vector2(x, area.yMax))) return null;
            SpriteRenderer art = WorldScenery.Plant(root, name, id, spot, foot);
            if (art) taken.Add(area);
            return art;
        }
    }
}
