using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Where things stand in the home zone. The house has the middle of a wide lawn; one long road runs from the forest
    /// gate at the western edge of the land to the market gate at the eastern edge and lanes lead off it to everything the hero uses. Four fields and
    /// four paddocks on the right show where farm plots and animal pens fit; buildings can still be placed anywhere.
    /// </summary>
    public static class HomeYardLayoutRules
    {
        public readonly struct Spot
        {
            /// <summary>The object's own position: where it is used from.</summary>
            public readonly Vector2 Use;

            /// <summary>Where its picture's lower edge stands.</summary>
            public readonly Vector2 Foot;

            /// <summary>Solid ground plan from the foot upward; zero for things the hero walks through.</summary>
            public readonly Vector2 Solid;
            public readonly string Art;

            public Spot(Vector2 use, Vector2 foot, Vector2 solid, string art)
            {
                Use = use;
                Foot = foot;
                Solid = solid;
                Art = art;
            }
        }

        /// <summary>The gates stand at the two ends of the land, twelve seconds on foot from the house either way.</summary>
        public const float ForestGateX = -47f, MarketGateX = 47f, GateY = 1f;

        /// <summary>
        /// The house object is its doorstep: leaving the house, waking up and being carried home all put the hero
        /// on that point, so it must stay in the open, in front of the wall.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, Spot> Spots = new Dictionary<string, Spot>
        {
            ["House"] = new(new(0f, 4.4f), new(0f, 5.2f), new(6f, 3.2f), "house"),
            ["Warehouse"] = new(new(9f, 6.1f), new(9f, 6f), new(3f, 1.8f), "warehouse"),
            ["Well"] = new(new(-7f, 4f), new(-7f, 4.1f), new(2f, .9f), "well"),
            ["TrashCan"] = new(new(-13f, 3.3f), new(-13f, 3.45f), new(2.6f, .7f), "trash"),
            ["CraftingStation"] = new(new(-9.5f, -7f), new(-9.5f, -7.2f), new(4.6f, 2.2f), "workshop"),
            ["ForestZoneGate"] = new(new(ForestGateX, GateY), new(ForestGateX, GateY + ZoneGate.StepUp), ZoneGate.Solid("gate_forest"), "gate_forest"),
            ["CommerceHubGate"] = new(new(MarketGateX, GateY), new(MarketGateX, GateY + ZoneGate.StepUp), ZoneGate.Solid("gate_market"), "gate_market"),
        };

        /// <summary>The four starting beds in front of the store shed, with a path up the middle.</summary>
        public static readonly Vector2[] GardenBeds = { new(7.1f, 5f), new(10.9f, 5f), new(7.1f, 3.9f), new(10.9f, 3.9f) };

        /// <summary>Four fields with room for twelve farm plots of two by two each. The first one is where it always was.</summary>
        public static readonly Rect[] PlotClearings =
        {
            Rect.MinMaxRect(13f, -11.8f, 21f, -5.4f), Rect.MinMaxRect(23.4f, -11.8f, 31.4f, -5.4f),
            Rect.MinMaxRect(13f, -20.6f, 21f, -14.2f), Rect.MinMaxRect(23.4f, -20.6f, 31.4f, -14.2f),
        };

        /// <summary>Four paddocks with room for two pens of three and a half each.</summary>
        public static readonly Rect[] AnimalClearings =
        {
            Rect.MinMaxRect(14f, 3.8f, 22f, 9.2f), Rect.MinMaxRect(25f, 3.8f, 33f, 9.2f),
            Rect.MinMaxRect(14f, 12.4f, 22f, 17.8f), Rect.MinMaxRect(25f, 12.4f, 33f, 17.8f),
        };

        /// <summary>Lower edge and size of the garden pond's solid part.</summary>
        public static readonly Vector2 PondFoot = new(5.4f, -9.6f);
        public static readonly Vector2 PondSize = new(4.6f, 2.3f);

        /// <summary>The road first, then the lanes to the door, well, bins, garden beds, workshop, pond and clearings.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(-51f, .2f), new(-47f, .2f), new(-43.4f, .8f), new(-39.6f, -.3f), new(-35.8f, .4f), new(-30f, .7f), new(-25f, 0f), new(-19f, .8f), new(-13f, -.7f), new(-6.5f, -.5f),
                new(0f, 0f), new(6.5f, .4f), new(12.5f, -.5f), new(19f, .7f), new(24f, 0f), new(30f, .2f), new(37.2f, -.4f), new(41f, .6f), new(44f, -.1f), new(47f, .2f), new(51f, .2f)),
            new(true, new(0f, 0f), new(0f, 2.4f), new(0f, 4.5f)),
            new(false, new(-3.4f, -.2f), new(-5.2f, 1.6f), new(-7f, 3.2f)),
            new(false, new(-7f, 3.2f), new(-10f, 2.5f), new(-13f, 2.7f)),
            new(false, new(9f, 0f), new(9f, 3f), new(9f, 5.4f)),
            new(false, new(-3.2f, -.3f), new(-4.4f, -3.6f), new(-5.6f, -6.4f), new(-7.4f, -8.4f), new(-10.6f, -8.6f)),
            new(false, new(-6.6f, -7.8f), new(-3f, -8.6f), new(.6f, -9.6f), new(3.4f, -10.9f), new(7.4f, -10.9f), new(9.6f, -9f), new(9.2f, -5.8f), new(10.6f, -3f), new(12.6f, -.5f)),
            new(true, new(17f, .4f), new(17.5f, -2.4f), new(17f, -5.4f)),
            new(true, new(18.6f, .7f), new(18.3f, 2.2f), new(18f, 3.8f)),
            new(false, new(22.2f, .3f), new(22.3f, -4f), new(22.2f, -9f), new(22.2f, -13f), new(22.2f, -20.4f)),
            new(false, new(12.4f, -13f), new(17f, -13.1f), new(22.2f, -13f), new(27f, -12.9f), new(31.6f, -13f)),
            new(false, new(22.4f, .2f), new(22.7f, 3.4f), new(22.7f, 8f), new(23.5f, 11.4f), new(23.5f, 17.6f)),
            new(false, new(14.4f, 11f), new(18f, 10.8f), new(23.5f, 11f), new(28f, 11.2f), new(32.6f, 11f)),
        };

        /// <summary>The road from gate to gate.</summary>
        public static readonly WorldPath[] Road = { Paths[0] };

        /// <summary>True where trees and stones, wild or planted, must not grow.</summary>
        public static bool KeepClear(Vector2 point) => InUse(point) || HomeHillLayoutRules.KeepClear(point, .2f);

        // The yard itself: what has to stay in view as well as free.
        private static bool InUse(Vector2 point)
        {
            foreach (WorldPath path in Paths) if (path.Near(point, .4f)) return true;
            foreach (Rect field in PlotClearings) if (field.Contains(point)) return true;
            foreach (Rect paddock in AnimalClearings) if (paddock.Contains(point)) return true;
            foreach (Spot spot in Spots.Values)
            {
                if (ZoneGate.Covers(spot.Art, spot.Use, point)) return true;
                if (spot.Art.StartsWith("gate_") && GateWalk.Beside(spot.Use, Road, point)) return true;
                Rect front = Rect.MinMaxRect(spot.Foot.x - spot.Solid.x * .5f - .8f, spot.Foot.y - 1.2f, spot.Foot.x + spot.Solid.x * .5f + .8f, spot.Foot.y + spot.Solid.y + .4f);
                if (front.Contains(point)) return true;
            }
            foreach (Vector2 bed in GardenBeds) if (Mathf.Abs(bed.x - point.x) < 1.3f && Mathf.Abs(bed.y - point.y) < 1f) return true;
            Vector2 pond = point - PondFoot;
            return Mathf.Abs(pond.x) < PondSize.x * .5f + .8f && pond.y > -.6f && pond.y < PondSize.y + 1.1f;
        }

        /// <summary>True when a tree of this height, rooted here, would stand on or hang over something that must stay in view.</summary>
        public static bool Hides(Vector2 foot, float height)
        {
            if (HomeHillLayoutRules.KeepClear(foot, .2f)) return true;
            for (float y = 0f; y <= height; y += .7f)
                if (InUse(foot + Vector2.up * y) || HomeHillLayoutRules.OnWay(foot + Vector2.up * y)) return true;
            return false;
        }
    }
}
