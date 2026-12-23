using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Where things stand in the home zone. The house has the middle of a wide lawn; one long road runs from the forest
    /// gate (far left) to the market gate (far right) and lanes lead off it to everything the hero uses. Two signed
    /// clearings on the right show where farm plots and animal pens fit; buildings can still be placed anywhere.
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

        /// <summary>How far the two gates stand from the house, which is about six seconds on foot.</summary>
        public const float GateDistance = 25f;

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
            ["ForestZoneGate"] = new(new(-GateDistance, 0f), new(-GateDistance, -1f), Vector2.zero, "gate_forest"),
            ["CommerceHubGate"] = new(new(GateDistance, 0f), new(GateDistance, -1f), Vector2.zero, "gate_market"),
        };

        /// <summary>The four starting beds in front of the store shed, with a path up the middle.</summary>
        public static readonly Vector2[] GardenBeds = { new(7.1f, 5f), new(10.9f, 5f), new(7.1f, 3.9f), new(10.9f, 3.9f) };

        /// <summary>Room for twelve farm plots of two by two, and for two pens of three and a half.</summary>
        public static readonly Rect PlotClearing = Rect.MinMaxRect(13f, -11.8f, 21f, -5.4f);
        public static readonly Rect AnimalClearing = Rect.MinMaxRect(14f, 3.8f, 22f, 9.2f);

        /// <summary>Lower edge and size of the garden pond's solid part.</summary>
        public static readonly Vector2 PondFoot = new(5.4f, -9.6f);
        public static readonly Vector2 PondSize = new(4.6f, 2.3f);

        /// <summary>The road first, then the lanes to the door, well, bins, garden beds, workshop, pond and clearings.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(-GateDistance - 8f, .6f), new(-GateDistance, 0f), new(-GateDistance + 2f, 0f), new(-19f, .8f), new(-13f, -.7f), new(-6.5f, -.5f),
                new(0f, 0f), new(6.5f, .4f), new(12.5f, -.5f), new(19f, .7f), new(GateDistance - 2f, 0f), new(GateDistance, 0f), new(GateDistance + 8f, -.6f)),
            new(true, new(0f, 0f), new(0f, 2.4f), new(0f, 4.5f)),
            new(false, new(-3.4f, -.2f), new(-5.2f, 1.6f), new(-7f, 3.2f)),
            new(false, new(-7f, 3.2f), new(-10f, 2.5f), new(-13f, 2.7f)),
            new(false, new(9f, 0f), new(9f, 3f), new(9f, 5.4f)),
            new(false, new(-3.2f, -.3f), new(-4.4f, -3.6f), new(-5.6f, -6.4f), new(-7.4f, -8.4f), new(-10.6f, -8.6f)),
            new(false, new(-6.6f, -7.8f), new(-3f, -8.6f), new(.6f, -9.6f), new(3.4f, -10.9f), new(7.4f, -10.9f), new(9.6f, -9f), new(9.2f, -5.8f), new(10.6f, -3f), new(12.6f, -.5f)),
            new(true, new(17f, .4f), new(17.5f, -2.4f), new(17f, -5.4f)),
            new(true, new(18.6f, .7f), new(18.3f, 2.2f), new(18f, 3.8f)),
        };

        /// <summary>True where trees and stones, wild or planted, must not grow.</summary>
        public static bool KeepClear(Vector2 point)
        {
            foreach (WorldPath path in Paths) if (path.Near(point, .4f)) return true;
            if (PlotClearing.Contains(point) || AnimalClearing.Contains(point)) return true;
            foreach (Spot spot in Spots.Values)
            {
                Rect front = spot.Solid == Vector2.zero
                    ? Rect.MinMaxRect(spot.Foot.x - 2.4f, spot.Foot.y - 1f, spot.Foot.x + 2.4f, spot.Foot.y + 3f)
                    : Rect.MinMaxRect(spot.Foot.x - spot.Solid.x * .5f - .8f, spot.Foot.y - 1.2f, spot.Foot.x + spot.Solid.x * .5f + .8f, spot.Foot.y + spot.Solid.y + .4f);
                if (front.Contains(point)) return true;
            }
            foreach (Vector2 bed in GardenBeds) if (Mathf.Abs(bed.x - point.x) < 1.3f && Mathf.Abs(bed.y - point.y) < 1f) return true;
            Vector2 pond = point - PondFoot;
            return Mathf.Abs(pond.x) < PondSize.x * .5f + .8f && pond.y > -.6f && pond.y < PondSize.y + 1.1f;
        }

        /// <summary>True when a tree of this height, rooted here, would stand on or hang over something that must stay in view.</summary>
        public static bool Hides(Vector2 foot, float height)
        {
            for (float y = 0f; y <= height; y += .7f) if (KeepClear(foot + Vector2.up * y)) return true;
            return false;
        }
    }
}
