using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>An island of The Long Blue: its middle and half its size in units, measured at the waterline.</summary>
    public readonly struct SeaIsle
    {
        public readonly string Id, Name;
        public readonly Vector2 Middle, Half;

        public SeaIsle(string id, string name, float x, float y, float halfWidth, float halfDepth)
        {
            Id = id;
            Name = name;
            Middle = new Vector2(x, y);
            Half = new Vector2(halfWidth, halfDepth);
        }

        /// <summary>The Amberlake coast is land one comes from, not an island one sails around.</summary>
        public bool IsCoast => Name.Length == 0;
    }

    /// <summary>
    /// Where everything lies on the open sea. Units, the middle of the sea is zero. The painter (Doc/Dev/PixelArt/longblue_isles.py)
    /// reads the islands from this file, so what is painted and what the boat keeps clear of are the same.
    /// </summary>
    public static class SeaMap
    {
        /// <summary>The water that can be sailed, 160 by 96, and the wider water the camera may show around it.</summary>
        public static readonly Rect Waters = new(-80f, -48f, 160f, 96f);
        public static readonly Rect Painted = new(-88f, -56f, 176f, 112f);

        /// <summary>Where the boat's middle can be: a boat's length off the ends of the map.</summary>
        public static readonly Rect Sailed = Rect.MinMaxRect(-73f, -45f, 73f, 39f);

        public static readonly SeaIsle[] Isles =
        {
            new("lantern", "Lantern Rock", 20.5f, 26.5f, 11.5f, 5f),
            new("blossom", "Blossom Isle", -26.5f, 20f, 13.5f, 5.5f),
            new("teapot", "Teapot Isle", -5f, -5f, 10.5f, 4.6f),
            new("cat", "Cat’s Nap", 45f, 2.5f, 12f, 5f),
            new("coral", "Coral Crown", -34f, -18.5f, 11f, 5f),
            new("shoal", "Mermaid Shoal", 25f, -29f, 12.5f, 5f),
            new("ruin", "The Isle With No Name", 63f, 28f, 10f, 4.6f),
            new("pine", "Pine Rest", -57f, 34f, 11.5f, 5f),
            new("north", "", -86f, -3f, 16f, 11.5f),
            new("south", "", -86f, -43f, 15.5f, 17.5f),
        };

        public const string LanternRock = "lantern", NoName = "ruin", Shoal = "shoal", Blossom = "blossom";

        /// <summary>The Narrows, the strait to Amberlake. A boat that comes in from the sea past the door line is on its way home.</summary>
        public static readonly Vector2 Narrows = new(-70f, -20.2f);
        public static readonly Vector2 Start = new(-60f, -20.2f);
        public const float HomeLine = -68f;

        /// <summary>Level with The Narrows. North of that coast the line means nothing: there is only more sea.</summary>
        public static bool InTheStrait(Vector2 boat) => Mathf.Abs(boat.y - Narrows.y) < 8f;

        public static readonly Vector2 WhaleRoad = new(-10f, -39f), RedMargin = new(60f, -24f);
        public static readonly Vector2 RedMarginHalf = new(17f, 12f);

        /// <summary>How far the boat's middle stays off a beach: its own half length and a little water.</summary>
        private const float ClearX = 7f, ClearNorth = 6f, ClearSouth = 3.2f;

        /// <summary>
        /// 0 in open water, rising to 1 where the boat would touch the shallows, and which way the waves carry it from there.
        /// </summary>
        public static float Shallows(Vector2 boat, bool noNameThere, out Vector2 away, out SeaIsle isle)
        {
            float most = 0f;
            away = Vector2.zero;
            isle = default;
            foreach (var one in Isles)
            {
                if (one.Id == NoName && !noNameThere) continue;
                var off = boat - one.Middle;
                var reach = one.IsCoast ? new Vector2(one.Half.x + 5.5f, one.Half.y + (off.y > 0f ? 2.6f : 1.6f)) : new Vector2(one.Half.x + ClearX, one.Half.y + (off.y > 0f ? ClearNorth : ClearSouth));
                var scaled = new Vector2(off.x / reach.x, off.y / reach.y);
                float power = one.IsCoast ? 6f : 2.4f;
                float far = Mathf.Pow(Mathf.Pow(Mathf.Abs(scaled.x), power) + Mathf.Pow(Mathf.Abs(scaled.y), power), 1f / power);
                const float Edge = .16f;
                float near = Mathf.Clamp01((1f + Edge - far) / Edge);
                if (near <= most) continue;
                most = near;
                isle = one;
                away = new Vector2(scaled.x / reach.x, scaled.y / reach.y);
                away = away.sqrMagnitude > 1e-8f ? away.normalized : Vector2.down;
            }
            return most;
        }

        /// <summary>The nearest named island and how far its middle is, for the gulls.</summary>
        public static float NearestIsle(Vector2 boat, bool noNameThere)
        {
            float best = float.MaxValue;
            foreach (var one in Isles)
                if (one.Id != NoName || noNameThere)
                    best = Mathf.Min(best, Mathf.Max(0f, new Vector2(Mathf.Max(0f, Mathf.Abs(boat.x - one.Middle.x) - one.Half.x), Mathf.Max(0f, Mathf.Abs(boat.y - one.Middle.y) - one.Half.y)).magnitude));
            return best;
        }

        public readonly struct Tree
        {
            public readonly string Isle, Art;
            public readonly Vector2 At;
            public Tree(string isle, string art, Vector2 at) { Isle = isle; Art = art; At = at; }
        }

        /// <summary>What grows and stands on the islands, written by the painter: isle, picture, x and y from the isle's middle.</summary>
        public static List<Tree> Trees()
        {
            var trees = new List<Tree>();
            var list = Resources.Load<TextAsset>("PixelArt/LongBlueTrees");
            if (!list) return trees;
            foreach (var line in list.text.Split('\n'))
            {
                var part = line.Trim().Split(' ');
                if (part.Length != 4) continue;
                trees.Add(new Tree(part[0], part[1], new Vector2(Number(part[2]), Number(part[3]))));
            }
            return trees;
        }

        private static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }
}
