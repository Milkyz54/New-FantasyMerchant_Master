using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The wider forest around the trail of <see cref="ForestScenery"/>, as large as the market: two terraces above it, where the
    /// river comes down to a tarn and over the great falls, and a glade below, where the brook ends in a lake. The ground painter
    /// (Doc/Dev/PixelArt/grounds.py) reads the numbers in this file.
    /// </summary>
    public static class ForestHillLayoutRules
    {
        public static readonly Vector2 ZoneCenter = new(0f, 4.5f);
        public static readonly Vector2 ZoneScale = new(108f, 71f);
        public static Rect Area => new(ZoneCenter - ZoneScale * .5f, ZoneScale);

        public const float LaneHalfWidth = 1.05f;

        /// <summary>The upper edge of each wall: below the trail, west and east of the great falls, and the upper terrace.</summary>
        public static readonly WorldPath[] Rims =
        {
            new(true, new(-62f, -13.4f), new(-48f, -12.8f), new(-36f, -12.3f), new(-23f, -12.6f), new(-17f, -12.6f), new(-8f, -12.9f), new(0f, -12.8f), new(10f, -12.4f), new(15.2f, -12.4f), new(21f, -12.6f), new(27f, -12.6f), new(36f, -12.2f), new(48f, -12.8f), new(62f, -13.2f)),
            new(true, new(-62f, 11.6f), new(-48f, 12f), new(-36f, 11.4f), new(-30f, 11.6f), new(-24f, 11.6f), new(-18f, 12.2f), new(-13.4f, 11.8f), new(-10.2f, 10.9f)),
            new(true, new(10.2f, 10.9f), new(13.6f, 11.9f), new(18f, 12.3f), new(24f, 11.7f), new(30f, 11.7f), new(38f, 11.3f), new(48f, 12f), new(62f, 11.5f)),
            new(true, new(-62f, 25.4f), new(-48f, 26.2f), new(-36f, 25.9f), new(-21f, 26.3f), new(-15f, 26.3f), new(-6f, 26.9f), new(0f, 27f), new(6f, 26.9f), new(17f, 26.4f), new(23f, 26.4f), new(36f, 25.9f), new(48f, 26.5f), new(62f, 25.7f)),
        };

        /// <summary>Steps through the walls: x of the middle, which wall, and how wide.</summary>
        public static readonly Vector3[] Flights = { new(-20f, 0f, 2.8f), new(24f, 0f, 2.8f), new(-27f, 1f, 2.8f), new(27f, 2f, 2.8f), new(-18f, 3f, 2.6f), new(20f, 3f, 2.6f) };

        /// <summary>Mossy lanes: over both terraces and round the tarn, down to the trail, and through the glade below it.</summary>
        public static readonly WorldPath[] Lanes =
        {
            new(true, new(-50f, 16.2f), new(-40f, 15.4f), new(-27f, 15.2f), new(-18f, 16.6f), new(-12.4f, 19.8f), new(-7f, 22.7f), new(0f, 22.9f), new(7f, 22.7f), new(12.4f, 19.8f), new(20f, 16.6f), new(27f, 15.2f), new(40f, 15.6f), new(50f, 16.6f)),
            new(true, new(-50f, 31.4f), new(-38f, 30.1f), new(-28f, 30.6f), new(-18f, 29.6f), new(-8f, 31f), new(0f, 31.4f), new(8f, 31f), new(20f, 29.7f), new(30f, 30.8f), new(40f, 30f), new(50f, 31.2f)),
            new(true, new(-27f, 15.2f), new(-27f, 11.6f)), new(true, new(-27f, 9.2f), new(-26.4f, 6.4f), new(-27f, 3.2f)),
            new(true, new(27f, 15.2f), new(27f, 11.7f)), new(true, new(27f, 9.3f), new(27.4f, 5.6f), new(25.5f, 2f)),
            new(true, new(-18f, 29.6f), new(-18f, 26.3f)), new(true, new(-18f, 23.9f), new(-18f, 16.6f)),
            new(true, new(20f, 29.7f), new(20f, 26.4f)), new(true, new(20f, 24f), new(20f, 16.6f)),
            new(true, new(-20f, -6.3f), new(-20.6f, -9.4f), new(-20f, -12.6f)), new(true, new(-20f, -15f), new(-20f, -18.2f)),
            new(true, new(24f, -6f), new(23.4f, -9.4f), new(24f, -12.6f)), new(true, new(24f, -15f), new(24f, -18f)),
            new(true, new(-50f, -20.4f), new(-38f, -18.4f), new(-28f, -19.6f), new(-20f, -18.2f), new(-9f, -18.1f), new(2f, -17.8f), new(9f, -17.5f), new(14.9f, -17.6f), new(24f, -18f), new(33f, -19.6f), new(42f, -18f), new(50f, -19.4f)),
            new(true, new(-20f, -18.2f), new(-19.4f, -22.4f), new(-16.4f, -26.6f), new(-11f, -28.3f), new(-6f, -28.4f), new(0f, -28.2f), new(7f, -28.5f), new(14f, -28.3f), new(27f, -27f), new(32.6f, -23.6f), new(33f, -19.6f)),
            new(true, new(-32f, 30.4f), new(-32.4f, 32.4f), new(-32f, 34.6f)), new(true, new(33.4f, 30.6f), new(33.4f, 32.4f)),
            new(true, new(-41f, 15.5f), new(-41f, 17.6f)),
        };

        /// <summary>The river from the north edge to the upper wall, from its foot to the tarn, and the brook from the lower wall to the lake.</summary>
        public static readonly WorldPath[] Streams =
        {
            new(false, new(.8f, 42f), new(-.6f, 36.5f), new(0f, 31.4f), new(0f, 27f)),
            new(false, new(0f, 24.6f), new(0f, 22.9f), new(0f, 20.8f)),
            new(false, new(15.2f, -14.8f), new(14.9f, -17.6f), new(14.4f, -20.8f)),
        };

        /// <summary>Where those streams drop over a wall: x, and which wall.</summary>
        public static readonly Vector2[] Falls = { new(0f, 3f), new(15.2f, 0f) };

        /// <summary>Bridges over the river above the falls, below the upper wall, and over the brook in the glade.</summary>
        public static readonly Vector2[] Bridges = { new(0f, 31.4f), new(0f, 22.9f), new(14.9f, -17.6f) };

        public static readonly Vector2 TarnMiddle = new(0f, 19f);
        public static readonly Vector2 TarnSize = new(13.4f, 5.4f);
        public static readonly Vector2 LakeMiddle = new(14f, -23f);
        public static readonly Vector2 LakeSize = new(20f, 6f);

        public static readonly Vector2 Elder = new(-36.4f, -28f);
        public static readonly Vector2 Shrine = new(-32f, 35f);
        public static readonly Vector2 Lookout = new(33.4f, 34f);
        public static readonly Vector2 Cabin = new(-41f, 18.9f);
        public static readonly Vector2 Camp = new(39.6f, 19.4f);

        /// <summary>The lane round the glade, which passes the temple at the forest's southern edge.</summary>
        public static readonly WorldPath[] LakeWay = { System.Array.Find(Lanes, lane => lane.Near(new Vector2(-6f, -28.4f), 0f)) };

        public static readonly WorldTerraces Land = new(Rims, Flights, Lanes, LaneHalfWidth);

        /// <summary>True on a lane or on the steps: what must stay in view.</summary>
        public static bool OnWay(Vector2 point) => Land.OnLane(point) || Land.OnFlight(point);

        /// <summary>True on the lanes, walls, steps and water of the wider forest.</summary>
        public static bool KeepClear(Vector2 point, float margin = 0f)
        {
            if (Land.OnLane(point, Mathf.Min(1f, margin)) || Land.OnWall(point, margin + .2f) || Land.OnFlight(point, margin + .5f)) return true;
            foreach (WorldPath stream in Streams) if (stream.Near(point, margin + .4f)) return true;
            if (WorldStream.OnDeck(point, .8f + margin, Bridges)) return true;
            return WorldTerraces.InPond(point, TarnMiddle, TarnSize, .6f + margin) || WorldTerraces.InPond(point, LakeMiddle, LakeSize, .5f + margin);
        }
    }
}
