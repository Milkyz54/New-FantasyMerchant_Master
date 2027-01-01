using System;
using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Where feet and paws can go in the harbor. One measure for everybody: the walls that stop the hero are its edge (<see cref="Walls"/>), and the cats
    /// ask it before they take a step (<see cref="Open"/>).
    /// </summary>
    public static class PawGround
    {
        public const string File = "PixelArt/PawSolids";
        /// <summary>The hero's own place lies this much above their feet, and it is that place the walls stop: so everything hard stands that much higher.</summary>
        public const float Lift = .5f;
        private const float Hem = .35f;

        private static Dictionary<string, List<SolidEdge>> solids;
        private static List<(Vector2 At, SolidEdge Edge)> inTheWay;

        /// <summary>The edges of a picture. An arch has two, and what lies on the ground has none.</summary>
        public static IReadOnlyList<SolidEdge> Of(string art)
        {
            if (solids == null)
            {
                solids = new Dictionary<string, List<SolidEdge>>();
                foreach (var (name, edge) in SolidEdge.List(File))
                {
                    if (!solids.TryGetValue(name, out var list)) solids[name] = list = new List<SolidEdge>();
                    list.Add(edge);
                }
            }
            return solids.TryGetValue(art, out var known) ? known : (IReadOnlyList<SolidEdge>)Array.Empty<SolidEdge>();
        }

        /// <summary>Everything that cannot be walked through, and where it stands.</summary>
        public static IReadOnlyList<(Vector2 At, SolidEdge Edge)> InTheWay
        {
            get
            {
                if (inTheWay != null) return inTheWay;
                inTheWay = new List<(Vector2, SolidEdge)>();
                void Add(string art, Vector2 at)
                {
                    foreach (var edge in Of(art)) inTheWay.Add((at, edge));
                }
                foreach (var list in new[] { PawMap.Houses, PawMap.Laid }) foreach (var one in list) Add(one.Art, one.At);
                for (int i = 0; i < PawMap.Posts.Length; i++) Add(i == PawMap.Posts.Length - 1 ? "pp_post9" : "pp_post", PawMap.Posts[i]);
                Add("pp_shop", PawMap.ShopCrate);
                Add("pw_legs", PawMap.Wheel);
                Add("pw_floor", PawMap.Carousel);
                return inTheWay;
            }
        }

        public static float Free(Vector2 at) => Mathf.Min(PawMap.Room(at), PawMap.Wall(at)) - Hem;

        /// <summary>Whether somebody can stand here: on dry ground, not in the wall of the terrace, and not in anything that is hard.</summary>
        public static bool Open(Vector2 at, float margin = .35f)
        {
            if (Free(at) < margin) return false;
            foreach (var one in InTheWay)
            {
                var room = one.Edge.Room;
                Vector2 to = at - one.At;
                if (to.x < room.xMin - 1f || to.x > room.xMax + 1f || to.y < room.yMin - 1f || to.y > room.yMax + 1f) continue;
                if (one.Edge.Near(to, margin)) return false;
            }
            return true;
        }

        /// <summary>The edge of the land as closed lines, the first one round everything: between two lines it is, in turn, solid and free.</summary>
        public static List<Vector2[]> Walls() => TownShore.Lines(Free, PawMap.Painted);
    }

    /// <summary>The harbor as its own cats know it.</summary>
    public sealed class PawLand : TownLand
    {
        public static readonly PawLand Own = new();

        public override Rect Painted => PawMap.Painted;
        public override bool Open(Vector2 at, float margin = .35f) => PawRooms.Of(at) is { } room ? room.Floor(at, margin) : PawGround.Open(at, margin);
        public override bool Within(Vector2 at) => PawRooms.Of(at) != null;
        public override bool Together(Vector2 one, Vector2 other) => PawRooms.Of(one) == PawRooms.Of(other);
        public override TownArt Art => PawArt.Sheets;
        public override string Folk => "pc_";
        public override bool Walks => true;
        public override float Step => PawHarbor.Step;
    }
}
