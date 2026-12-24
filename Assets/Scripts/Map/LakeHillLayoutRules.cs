using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The wider lake shore, as large as the market: two terraces above the palm grove with a stream that falls from a spring to a
    /// lagoon, a cove on the south side, and the sea to the east and south. The ground painter (Doc/Dev/PixelArt/grounds.py) reads
    /// the numbers in this file.
    /// </summary>
    public static class LakeHillLayoutRules
    {
        public static readonly Vector2 ZoneCenter = new(0f, 9.5f);
        public static readonly Vector2 ZoneScale = new(108f, 71f);
        public static Rect Area => new(ZoneCenter - ZoneScale * .5f, ZoneScale);

        public const float LaneHalfWidth = 1.05f;

        /// <summary>The upper edge of each terrace wall, the lower one first. Level where a flight of steps goes through.</summary>
        public static readonly WorldPath[] Rims =
        {
            new(true, new(-72f, 19f), new(-48f, 19.8f), new(-36f, 20.2f), new(-27f, 20.4f), new(-21f, 20.4f), new(-10f, 19.8f), new(0f, 19.7f), new(7f, 20.1f), new(13f, 20.1f), new(20f, 20.3f), new(27f, 20.2f), new(33f, 20.5f), new(39f, 20.5f), new(50f, 19.8f), new(72f, 19.1f)),
            new(true, new(-72f, 30.8f), new(-48f, 31.5f), new(-39f, 32f), new(-33f, 32f), new(-20f, 31.2f), new(-9f, 31.7f), new(-3f, 31.7f), new(8f, 31.3f), new(20f, 31.6f), new(29f, 31.8f), new(35f, 31.8f), new(48f, 31.2f), new(72f, 30.6f)),
        };

        /// <summary>Steps through the walls: x of the middle, which wall, and how wide.</summary>
        public static readonly Vector3[] Flights = { new(-24f, 0f, 3f), new(10f, 0f, 3f), new(36f, 0f, 2.8f), new(-36f, 1f, 2.6f), new(-6f, 1f, 2.8f), new(32f, 1f, 2.6f) };

        /// <summary>Lanes of pale stone: at the foot of the hill, over both terraces, and down to the beach.</summary>
        public static readonly WorldPath[] Lanes =
        {
            new(true, new(-50f, 14.2f), new(-42f, 14.8f), new(-33f, 15.3f), new(-24f, 15.4f), new(-12f, 14.8f), new(0f, 14.9f), new(10f, 15.4f), new(20.2f, 15.4f), new(28f, 15.1f), new(36f, 15.5f), new(50f, 14.6f)),
            new(true, new(-50f, 22f), new(-36f, 22.8f), new(-24f, 23.1f), new(-14f, 22.4f), new(-6f, 22.6f), new(10f, 23f), new(20f, 22.9f), new(32f, 23.1f), new(36f, 23.3f), new(50f, 22.4f)),
            new(true, new(-49f, 34.4f), new(-36f, 34.9f), new(-24f, 34.1f), new(-6f, 35f), new(8f, 34.6f), new(20f, 35.2f), new(32f, 35.1f), new(49f, 34.4f)),
            new(true, new(-24f, 23.1f), new(-24f, 20.4f)), new(true, new(-24f, 18f), new(-24f, 15.4f)),
            new(true, new(10f, 23f), new(10f, 20.1f)), new(true, new(10f, 17.7f), new(10f, 15.4f)),
            new(true, new(36f, 23.3f), new(36f, 20.5f)), new(true, new(36f, 18.1f), new(36f, 15.5f)),
            new(true, new(-36f, 34.9f), new(-36f, 32f)), new(true, new(-36f, 29.6f), new(-36f, 22.8f)),
            new(true, new(-6f, 35f), new(-6f, 31.7f)), new(true, new(-6f, 29.3f), new(-6f, 22.6f)),
            new(true, new(32f, 35.1f), new(32f, 31.8f)), new(true, new(32f, 29.4f), new(32f, 23.1f)),
        };

        /// <summary>From the spring to the upper wall, across the lower terrace, and from the foot of the hill to the lagoon.</summary>
        public static readonly WorldPath[] Streams =
        {
            new(false, new(19.6f, 39f), new(20f, 35.2f), new(20f, 31.6f)),
            new(false, new(20f, 29.2f), new(20f, 27.4f), new(20.2f, 22.9f), new(20f, 20.3f)),
            new(false, new(20f, 17.9f), new(20.2f, 15.4f), new(20.4f, 12f)),
        };

        /// <summary>Where the stream drops over a wall: x, and which wall.</summary>
        public static readonly Vector2[] Falls = { new(20f, 1f), new(20f, 0f) };
        public static readonly Vector2[] Bridges = { new(20f, 35.2f), new(20.2f, 22.9f), new(20.2f, 15.4f) };

        /// <summary>Middle and size of the spring, the pool under the first fall, the lagoon in the grove and the hot spring.</summary>
        public static readonly Rect[] Pools = { Pool(20f, 40.4f, 11f, 4.2f), Pool(20f, 27.2f, 11f, 2.8f), Pool(20.6f, 11.2f, 10.4f, 3.4f), Pool(-24f, 39.6f, 12f, 4.4f) };
        public const int HotSpring = 3;

        private static Rect Pool(float x, float y, float width, float height) => new(x - width * .5f, y - height * .5f, width, height);

        /// <summary>The water's edge along the cove, from the pier's beach to the west; the sea lies below it.</summary>
        public static readonly WorldPath Coast = new(true, new(7.2f, -11.4f), new(5.8f, -13.6f), new(1f, -15.9f), new(-8f, -17.6f), new(-20f, -19.2f), new(-34f, -20.5f), new(-46f, -21.8f), new(-60f, -22.6f), new(-74f, -23.4f));

        /// <summary>The lane over the upper terrace, where the gate to the forest stands, and the steps down from it.</summary>
        public static readonly WorldPath[] ForestWay = { Lanes[2], Lanes[11] };

        public static readonly WorldTerraces Land = new(Rims, Flights, Lanes, LaneHalfWidth);

        /// <summary>Where the palms' green floor lies; the rest of the shore is sand.</summary>
        public static bool Grassy(Vector2 point) => point.y > 8.4f || point.x < -36f && point.y > -12.6f || point.x < .6f && point.y < -9.9f && point.y > -12.8f;

        /// <summary>True on the lanes, walls, steps and water of the wider shore.</summary>
        public static bool KeepClear(Vector2 point, float margin = 0f)
        {
            if (Land.OnLane(point, Mathf.Min(1f, margin)) || Land.OnWall(point, margin + .2f) || Land.OnFlight(point, margin + .5f)) return true;
            foreach (WorldPath stream in Streams) if (stream.Near(point, margin + .4f)) return true;
            if (WorldStream.OnDeck(point, .8f + margin, Bridges)) return true;
            foreach (Rect pool in Pools) if (WorldTerraces.InPond(point, pool.center, pool.size, .5f + margin)) return true;
            Vector2 gate = LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition;
            if (ZoneGate.Covers("gate_forest", gate, point) || GateWalk.Beside(gate, ForestWay, point)) return true;
            return point.y < -10f && point.y < CoastAt(point.x) + 1.2f + margin;
        }

        /// <summary>The height of the cove's water edge at x.</summary>
        public static float CoastAt(float x)
        {
            var line = Coast.Line;
            for (int i = 1; i < line.Count; i++)
                if (x <= line[i - 1].x && x >= line[i].x)
                    return Mathf.Lerp(line[i].y, line[i - 1].y, Mathf.InverseLerp(line[i].x, line[i - 1].x, x));
            return x > line[0].x ? line[0].y : line[line.Count - 1].y;
        }
    }
}
