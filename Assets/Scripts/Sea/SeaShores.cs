using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The shores and rocks of The Long Blue as they are painted, and the boat's hull in the water. The waves of an island carry the boat off before it gets
    /// there (<see cref="SeaMap.Shallows"/>). This is the rule behind it, and it holds whatever the wind, a great wave or a save does: the hull never
    /// touches land.
    /// </summary>
    public static class SeaShores
    {
        public const string File = "PixelArt/LongBlueShores";

        /// <summary>The keel, from the boat's own point, the same for either side; half the breadth of the hull, and the strip of water that stays round it.</summary>
        public static readonly Vector2 Stern = new(-5.6f, -1.35f), Bow = new(5.6f, -1.35f);
        public const float Breadth = 1.2f, Water = .35f;

        private static List<(string Isle, Vector2 Middle, SolidEdge Edge)> all;

        /// <summary>Every shore and rock, written by the painter (Doc/Dev/PixelArt/longblue_isles.py) in units from the middle of its island.</summary>
        public static IReadOnlyList<(string Isle, Vector2 Middle, SolidEdge Edge)> All
        {
            get
            {
                if (all != null) return all;
                all = new();
                foreach (var (name, edge) in SolidEdge.List(File))
                    foreach (var isle in SeaMap.Isles)
                        if (isle.Id == name) all.Add((name, isle.Middle, edge));
                return all;
            }
        }

        /// <summary>Whether a stretch of water is open there: so far to both sides, and nowhere closer to a shore than this.</summary>
        public static bool Open(Vector2 at, float half, float margin, bool noNameThere)
        {
            foreach (var (isle, middle, edge) in All)
                if ((isle != SeaMap.NoName || noNameThere) && edge.Near(at + Vector2.left * half - middle, at + Vector2.right * half - middle, margin)) return false;
            return true;
        }

        /// <summary>Whether the hull would touch land here.</summary>
        public static bool Touches(Vector2 boat, bool noNameThere, float water = Water)
        {
            foreach (var (isle, middle, edge) in All)
                if ((isle != SeaMap.NoName || noNameThere) && edge.Near(boat + Stern - middle, boat + Bow - middle, Breadth + water)) return true;
            return false;
        }

        /// <summary>Where a boat that wants to go from here to there ends up: there, along the shore, or where it is.</summary>
        public static Vector2 Keep(Vector2 from, Vector2 to, bool noNameThere, out bool aground)
        {
            aground = Touches(to, noNameThere);
            if (!aground) return to;
            if (Touches(from, noNameThere)) return Afloat(from, noNameThere);
            Vector2 step = to - from;
            for (int turn = 1; turn <= 5; turn++)
                for (int side = -1; side <= 1; side += 2)
                {
                    float a = turn * side * 15f * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
                    Vector2 along = from + new Vector2(step.x * c - step.y * s, step.x * s + step.y * c) * c;
                    if (!Touches(along, noNameThere)) return along;
                }
            return from;
        }

        /// <summary>The nearest open water, for a boat that is found on land.</summary>
        public static Vector2 Afloat(Vector2 boat, bool noNameThere)
        {
            if (!Touches(boat, noNameThere)) return boat;
            for (float far = .5f; far < 60f; far += .5f)
                for (int i = 0; i < 32; i++)
                {
                    float turn = i * Mathf.PI / 16f;
                    Vector2 at = boat + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far;
                    if (SeaMap.Sailed.Contains(at) && !Touches(at, noNameThere)) return at;
                }
            return SeaMap.Start;
        }
    }
}
