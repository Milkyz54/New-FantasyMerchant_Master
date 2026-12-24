using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The wider home land around the yard of <see cref="HomeYardLayoutRules"/>: two terraces behind the house with a mill and its
    /// fields, an orchard in the east, a duck pond and a camp in the west. As large as the market. The ground painter
    /// (Doc/Dev/PixelArt/grounds.py) reads the numbers in this file, so walls, steps and lanes are painted where the hero meets them.
    /// </summary>
    public static class HomeHillLayoutRules
    {
        /// <summary>The land that is laid out; plain meadow goes on beyond it.</summary>
        public static readonly Vector2 ZoneCenter = new(0f, 5f);
        public static readonly Vector2 ZoneScale = new(108f, 71f);
        public static Rect Area => new(ZoneCenter - ZoneScale * .5f, ZoneScale);

        public const float LaneHalfWidth = 1.15f;

        /// <summary>The upper edge of each terrace wall, the lower one first. Level where a flight of steps goes through.</summary>
        public static readonly WorldPath[] Rims =
        {
            new(true, new(-57.6f, 15.5f), new(-50f, 15.8f), new(-39f, 16.2f), new(-33f, 16.2f), new(-27f, 16.5f), new(-20.5f, 16.8f), new(-14.5f, 16.8f), new(-4f, 17.4f), new(5f, 18.6f), new(11f, 21f), new(16f, 22.8f), new(20.5f, 23.3f), new(26.5f, 23.3f), new(36f, 23.4f), new(48f, 22.8f), new(57.6f, 22.6f)),
            new(true, new(-57.6f, 27.5f), new(-48f, 27.9f), new(-38f, 28.5f), new(-31f, 28.6f), new(-25f, 28.6f), new(-14f, 28.9f), new(-3f, 29.6f), new(3f, 30f), new(9f, 30f), new(18f, 31.8f), new(27f, 32.9f), new(33f, 33f), new(39f, 33f), new(48f, 32.6f), new(57.6f, 32.3f)),
        };

        /// <summary>Steps through the walls: x of the middle, which wall, and how wide.</summary>
        public static readonly Vector3[] Flights = { new(-36f, 0f, 2.6f), new(-17.5f, 0f, 3.4f), new(23.5f, 0f, 3f), new(-28f, 1f, 2.6f), new(6f, 1f, 2.8f), new(36f, 1f, 2.6f) };

        /// <summary>Cobbled lanes: along the foot of the hill, over both terraces, down both sides and along the south.</summary>
        public static readonly WorldPath[] Lanes =
        {
            new(true, new(-50f, 11.7f), new(-36f, 12.2f), new(-26f, 12.3f), new(-17.5f, 12.7f), new(-4f, 13.5f), new(5f, 14.6f), new(11f, 17f), new(16.5f, 19f), new(23.5f, 19.5f), new(37.6f, 19.4f), new(50f, 18.8f)),
            new(true, new(-49f, 18.6f), new(-36f, 19f), new(-28f, 19.4f), new(-17.5f, 19.6f), new(-4f, 20.4f), new(6f, 21.8f), new(13f, 24.5f), new(23.5f, 26.1f), new(36f, 26.2f), new(50f, 25.6f)),
            new(true, new(-49f, 31.3f), new(-38f, 31.7f), new(-28f, 31.5f), new(-14f, 31.9f), new(-4f, 32.6f), new(6f, 33f), new(15f, 34.4f), new(25f, 35.7f), new(36f, 35.8f), new(49f, 35.2f)),
            new(true, new(-36f, 19f), new(-36f, 16.2f)), new(true, new(-36f, 13.8f), new(-36.2f, 10f), new(-38.2f, 5.4f), new(-35.8f, .4f), new(-37.6f, -5.6f), new(-39.4f, -11.6f), new(-37.2f, -18.4f), new(-34f, -24.8f)),
            new(true, new(-17.5f, 19.6f), new(-17.5f, 16.8f)), new(true, new(-17.5f, 14.4f), new(-18.2f, 6.5f), new(-18f, .7f)),
            new(true, new(23.5f, 26.1f), new(23.5f, 23.3f)), new(true, new(23.5f, 20.9f), new(23.5f, 17.4f)),
            new(true, new(-28f, 31.5f), new(-28f, 28.6f)), new(true, new(-28f, 26.2f), new(-28f, 19.4f)),
            new(true, new(6f, 33f), new(6f, 30f)), new(true, new(6f, 27.6f), new(6f, 21.8f)),
            new(true, new(36f, 35.8f), new(36f, 33f)), new(true, new(36f, 30.6f), new(36f, 26.2f)),
            new(true, new(37.6f, 19.4f), new(39.4f, 14.6f), new(38.6f, 9f), new(37.2f, 4f), new(37.2f, -.4f), new(39.2f, -6f), new(38f, -13f), new(39.2f, -19f), new(35.6f, -25f)),
            new(true, new(-49f, -26.2f), new(-42f, -24.4f), new(-34f, -24.8f), new(-24f, -23.4f), new(-12f, -25.4f), new(-1f, -27f), new(11f, -25f), new(22.2f, -24.2f), new(35.6f, -25f), new(49f, -23.6f)),
            new(true, new(22.2f, -20.4f), new(22.2f, -24.2f)), new(true, new(31.6f, -13f), new(38f, -13f)), new(true, new(32.6f, 11f), new(39f, 10.8f)),
            new(true, new(-10.4f, -8.8f), new(-12.4f, -12.8f), new(-10.6f, -18.4f), new(-12f, -25.4f)),
            new(true, new(-38.4f, -8.4f), new(-41.6f, -8.9f), new(-45.4f, -7.4f)),
        };

        /// <summary>Wheat by the mill, lavender below it and sunflowers at the top of the east side.</summary>
        public static readonly Rect[] Fields = { Rect.MinMaxRect(-47f, 33.7f, -31f, 38.9f), Rect.MinMaxRect(-47f, 20.9f, -31f, 25.1f), Rect.MinMaxRect(13f, 37.2f, 32f, 39.8f) };

        public static readonly Vector2 PondMiddle = new(-24.6f, -17.2f);
        public static readonly Vector2 PondSize = new(15f, 6f);
        public static readonly Vector2 Mill = new(-14.5f, 34.9f);
        public static readonly Vector2 Arbour = new(-4f, 23.6f);
        public static readonly Vector2 Camp = new(-46f, -5.2f);

        /// <summary>Rows of apple and orange trees; the lowest row first.</summary>
        public static readonly Rect Orchard = Rect.MinMaxRect(41.2f, -21.4f, 53.8f, -5.6f);

        public static readonly WorldTerraces Land = new(Rims, Flights, Lanes, LaneHalfWidth);

        /// <summary>True on a lane, on the steps or on the pond: what must stay in view.</summary>
        /// <summary>True on the duck pond and on the little pond of the garden.</summary>
        public static bool InWater(Vector2 point) => WorldTerraces.InPond(point, PondMiddle, PondSize, 0f)
            || new Rect(HomeYardLayoutRules.PondFoot + new Vector2(-HomeYardLayoutRules.PondSize.x * .5f, .35f), HomeYardLayoutRules.PondSize).Contains(point);

        public static bool OnWay(Vector2 point) => Land.OnLane(point) || Land.OnFlight(point) || WorldTerraces.InPond(point, PondMiddle, PondSize, 0f);

        /// <summary>True on the lanes, walls, steps, fields and water of the wider land.</summary>
        public static bool KeepClear(Vector2 point, float margin = 0f)
        {
            if (Land.OnLane(point, margin) || Land.OnWall(point, margin + .2f) || Land.OnFlight(point, margin + .5f)) return true;
            foreach (Rect field in Fields)
                if (point.x > field.xMin - margin - .3f && point.x < field.xMax + margin + .3f && point.y > field.yMin - margin - .3f && point.y < field.yMax + margin) return true;
            return WorldTerraces.InPond(point, PondMiddle, PondSize, .4f + margin);
        }
    }
}
