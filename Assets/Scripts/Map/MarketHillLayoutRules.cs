using System.Collections.Generic;
using FantasyMerchant.Ambient;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Where the townsfolk live around the market: two terraces on the hill behind the shops, a lane of homes to the west,
    /// a few more by the park in the south. The ground painter (Doc/Dev/PixelArt/grounds.py) reads the numbers in this file,
    /// so walls, steps and lanes are painted exactly where the hero meets them.
    /// </summary>
    public static class MarketHillLayoutRules
    {
        /// <summary>A family's house: which of the ten pictures, and the middle of its doorstep.</summary>
        public readonly struct Home
        {
            public readonly int Look;
            public readonly Vector2 Door;

            public Home(int look, float x, float y)
            {
                Look = look;
                Door = new Vector2(x, y);
            }
        }

        public const int Looks = 10;
        /// <summary>From the foot of a terrace wall up to the grass on top of it.</summary>
        public const float WallHeight = 2.4f; // the painter reads it here; the same as WorldTerraces.WallHeight
        public const float LaneHalfWidth = 1.15f;

        /// <summary>The upper edge of each terrace wall, the lower terrace first. Level where a flight of steps goes through.</summary>
        public static readonly WorldPath[] Rims =
        {
            new(true, new(-60f, 18.6f), new(-51f, 19.8f), new(-44f, 19.4f), new(-40.5f, 19f), new(-34.5f, 19f), new(-29f, 19.6f), new(-21f, 19.9f), new(-13f, 19.3f), new(-5.5f, 19f), new(3f, 19f), new(11f, 19.7f), new(20f, 19.9f), new(28f, 19.4f), new(33.2f, 19f), new(38.8f, 19f), new(45f, 19.6f), new(53f, 19.3f), new(64f, 18.8f)),
            new(true, new(-60f, 30.1f), new(-51f, 31.1f), new(-42f, 31.4f), new(-32f, 30.9f), new(-24f, 30.6f), new(-20f, 30.6f), new(-14f, 30.6f), new(-7f, 31.2f), new(2f, 31.4f), new(10f, 30.9f), new(18f, 30.6f), new(24f, 30.6f), new(32f, 31.3f), new(42f, 31.1f), new(50f, 30.7f), new(64f, 30.3f)),
        };

        /// <summary>Steps through the walls: x of the middle, which wall, and how wide.</summary>
        public static readonly Vector3[] Flights = { new(-37.6f, 0f, 2.4f), new(-1.3f, 0f, 3.8f), new(36f, 0f, 2.4f), new(-17f, 1f, 2.6f), new(21f, 1f, 2.6f) };

        /// <summary>Cobbled lanes: along the foot of the hill, over each terrace, down the west side, and round the park.</summary>
        public static readonly WorldPath[] Lanes =
        {
            new(true, new(-49f, 14.5f), new(-37.6f, 14.9f), new(-20f, 14.4f), new(-1.3f, 14.7f), new(18f, 14.9f), new(36f, 14.5f), new(51.4f, 14.8f)),
            new(true, new(-48f, 21.4f), new(-37.6f, 21.2f), new(-28f, 21.5f), new(-17f, 21.4f), new(-1.3f, 21.1f), new(10f, 21.6f), new(21f, 21.4f), new(36f, 21.2f), new(50.5f, 21.5f)),
            new(true, new(-46f, 33.1f), new(-30f, 32.8f), new(-17f, 32.6f), new(-4f, 33.1f), new(8f, 33f), new(21f, 32.6f), new(34f, 33.1f), new(48f, 32.9f)),
            new(true, new(-37.6f, 21.2f), new(-37.6f, 19f)), new(true, new(-37.6f, 16.8f), new(-37.6f, 4f), new(-37.5f, -10f), new(-37.6f, -23.4f)),
            new(true, new(36f, 21.2f), new(36f, 19f)), new(true, new(36f, 16.8f), new(36f, 14.5f)),
            new(true, new(-1.3f, 21.1f), new(-1.3f, 19f)),
            new(true, new(-17f, 32.6f), new(-17f, 30.6f)), new(true, new(-17f, 28.4f), new(-17f, 21.4f)),
            new(true, new(21f, 32.6f), new(21f, 30.6f)), new(true, new(21f, 28.4f), new(21f, 21.4f)),
            new(true, new(-49f, -23.4f), new(-37.6f, -23.4f), new(-20f, -23.2f), new(-1.3f, -23.6f), new(8f, -24.5f), new(20f, -25.2f), new(32f, -24.5f), new(43f, -23.1f), new(50f, -20f), new(51.9f, -12f), new(51.3f, -1f), new(51.9f, 8f), new(51.4f, 14.8f)),
            // through the arch at the end of the avenue
            new(true, new(-1.3f, -23.6f), new(-1.3f, -26.6f)),
        };

        /// <summary>The avenue past the last shops, down to the arch where the town ends.</summary>
        public static readonly WorldPath[] HomeWay = { new(true, new(AvenueX, -16.5f), new(AvenueX, -26.6f)) };

        public static readonly Home[] Homes =
        {
            // the upper terrace
            new(5, -43.5f, 35.4f), new(0, -35.5f, 35.4f), new(9, -27.5f, 35.4f), new(6, -10.6f, 35.4f), new(1, -3f, 35.4f), new(4, 5f, 35.4f), new(3, 14.4f, 35.4f), new(8, 28f, 35.4f), new(7, 36f, 35.4f), new(2, 44.5f, 35.4f),
            // the lower terrace
            new(7, -45f, 23.8f), new(2, -31.5f, 23.8f), new(3, -24f, 23.8f), new(8, -10f, 23.8f), new(5, 5f, 23.8f), new(0, 13.5f, 23.8f), new(9, 28.5f, 23.8f), new(4, 40.5f, 23.8f), new(1, 48f, 23.8f),
            // the west lane, in line with the shops
            new(4, -47f, 6.4f), new(1, -41.8f, 6.4f), new(6, -47f, -2.2f), new(9, -41.8f, -2.2f), new(8, -47f, -10.8f), new(3, -41.8f, -10.8f),
            // by the park
            new(0, -46.6f, -21f), new(2, -41.4f, -21f), new(6, -32.4f, -21f), new(4, -24.4f, -21f), new(8, -15.6f, -21f),
        };

        public static readonly Vector2 HomeFoot = new(3.7f, 2.4f);

        public static readonly Vector2 PondMiddle = new(20f, -21f);
        public static readonly Vector2 PondSize = new(13f, 4f);

        private static readonly WorldTerraces Hill = new(Rims, Flights, Lanes, LaneHalfWidth);

        /// <summary>World y of the top of a wall at x.</summary>
        public static float RimAt(int wall, float x) => Hill.RimAt(wall, x);

        /// <summary>True on the steps, where the wall lets people through.</summary>
        public static bool OnFlight(Vector2 point, float margin = 0f) => Hill.OnFlight(point, margin);

        /// <summary>True on the face of a terrace wall.</summary>
        public static bool OnWall(Vector2 point, float margin = 0f) => Hill.OnWall(point, margin);

        internal static void Build(Transform root) => Hill.Build(root);

        /// <summary>True on anything people walk on, on a wall, in the pond, on the lots or among the shops.</summary>
        public static bool KeepClear(Vector2 point, float margin = 0f)
        {
            if (Paved(point, margin) || OnWall(point, margin + .2f) || OnFlight(point, margin + .5f) || Shops.Contains(point) || Lots.Contains(point)) return true;
            Vector2 gate = CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal;
            if (ZoneGate.Covers("gate_home", gate, point, .2f) || GateWalk.Beside(gate, HomeWay, point)) return true;
            return WorldTerraces.InPond(point, PondMiddle, PondSize, .4f + margin);
        }

        /// <summary>True on a lane, a street or the garden path of a house.</summary>
        public static bool Paved(Vector2 point, float margin = 0f)
        {
            if (Hill.OnLane(point, margin)) return true;
            float street = CityIndoorSidewalkPathLayoutRules.PavementWidth * .5f + margin;
            foreach (Vector3[] row in CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths())
                if (Mathf.Abs(point.y - row[0].y) < street && point.x < row[1].x && point.x > WestEnd - margin) return true;
            if (Mathf.Abs(point.x - AvenueX) < street && point.y < 19f + margin && point.y > -24.4f - margin) return true;
            for (int i = 0; i < Homes.Length; i++)
                if (Mathf.Abs(point.x - Homes[i].Door.x) < .6f + margin && point.y < Homes[i].Door.y + .2f && point.y > Gates[i].y) return true;
            return false;
        }

        /// <summary>The gate of every home, in the order of <see cref="Homes"/>.</summary>
        public static Vector2[] Gates => gates ??= System.Array.ConvertAll(Homes, Gate);

        private static Vector2[] gates;

        private const float WestEnd = -49.6f;
        private const float AvenueX = -1.3f;

        /// <summary>The rows of shops with the gaps between them; <see cref="MarketGardens"/> plants those.</summary>
        private static readonly Rect Shops = Rect.MinMaxRect(-34.6f, -15f, -.6f, 12.6f);

        private static Rect Lots
        {
            get
            {
                Vector2 size = CityIndoorCommercialZoneLayoutRules.BuildingPadScale, middle = CityIndoorCommercialZoneLayoutRules.ZoneCenter + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
                return new Rect(middle - size * .5f - Vector2.one * .8f, size + Vector2.one * 1.6f);
            }
        }

        /// <summary>Where the garden path of a house meets the lane or street in front of it.</summary>
        public static Vector2 Gate(Home home)
        {
            Vector2 best = home.Door + Vector2.down * 2.2f;
            float near = float.PositiveInfinity;
            foreach (WorldPath lane in Lanes)
                foreach (Vector2 p in lane.Line)
                {
                    float down = home.Door.y - p.y;
                    if (down < .5f || down > 4f || Mathf.Abs(p.x - home.Door.x) > .3f || down >= near) continue;
                    near = down;
                    best = new Vector2(home.Door.x, p.y);
                }
            return best;
        }

        /// <summary>The streets that were here before the hill, as lines to walk along: three past the shops, and the avenue.</summary>
        public static IEnumerable<WorldPath> Streets()
        {
            foreach (Vector3[] row in CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths())
                yield return new WorldPath(true, new Vector2(-49f, row[0].y), new Vector2(AvenueX, row[1].y));
            yield return new WorldPath(true, new Vector2(AvenueX, 19f), new Vector2(AvenueX, -23.6f));
        }
    }
}
