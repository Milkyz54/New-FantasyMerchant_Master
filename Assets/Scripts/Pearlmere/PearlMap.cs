using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>A house or a thing in the street, and where its foot is. Frames per second 0 stands still. Whether it is in the way, <see cref="PearlSolids"/> says.</summary>
    public readonly struct PearlThing
    {
        public readonly string Art;
        public readonly Vector2 At;
        public readonly float Speed;
        public PearlThing(string art, float x, float y, float speed = 0f) => (Art, At, Speed) = (art, new Vector2(x, y), speed);
    }

    /// <summary>
    /// Where everything stands in Pearlmere, the city on the back of a sleeping whale. Units; the middle of Lantern Square is (0, 2.5). The painter of
    /// the ground (Doc/Dev/PixelArt/pearl_ground.py) reads the houses, the streets and the places from this file, so what is painted and what stands on
    /// it are the same.
    /// </summary>
    public static class PearlMap
    {
        public static readonly Rect Painted = new(-48f, -30.5f, 96f, 61f);

        /// <summary>The whale's back: an oval that is a little squarer than an oval.</summary>
        public static readonly Vector2 Middle = new(0f, 6f), Half = new(44.5f, 23.8f);
        public const float Power = 2.3f;

        public static readonly Vector2 Square = new(0f, 2.5f), Air = new(36.5f, 4.6f), Pool = new(-36.5f, 4.2f), Gate = new(0f, -17f), PalaceDoor = new(0f, 12.4f), Stage = new(-10.5f, 6f),
            Shop = new(20.5f, 9.6f), Noodles = new(17.4f, -12.8f), Bell = new(-21.9f, -5.8f), Hall = new(-20f, 12.6f), OldStreet = new(-38f, -25.3f), Bakery = new(-12.5f, -22.4f), Board = new(-7.6f, -2.6f), Wash = new(28.6f, -7.4f);

        /// <summary>Inside the palace: a room of its own, far from the streets.</summary>
        public static readonly Vector2 Throne = new(0f, 70f), ThroneDoor = new(0f, 62.4f), Painting = new(-5f, 71.9f);
        /// <summary>What is painted of it, and where one can walk: up to the steps of the two chairs.</summary>
        public static readonly Rect ThroneHall = new(-13.33f, 61f, 26.66f, 18f), ThroneRoom = new(-12.6f, 61.4f, 25.2f, 7.8f);

        /// <summary>Where one stands after coming down by the stair: in the open before its water, and a step too far away to go up again by accident.</summary>
        public static readonly Vector2 Landing = new(36.8f, 1.1f);

        /// <summary>Where one comes in from outside: the drowned street, with an arm of the Stair of Air beside it.</summary>
        public static readonly Vector2 OldAir = new(-43.2f, -24.4f);

        public static bool InHall(Vector2 at) => at.y > 50f;

        /// <summary>Everything one can stand on, the streets and the throne hall, for the rule that fetches back whoever fell out of the world.</summary>
        public static Bounds PlayArea
        {
            get
            {
                var all = new Bounds(Painted.center, Painted.size);
                all.Encapsulate(ThroneHall.max);
                return all;
            }
        }

        public static readonly PearlThing[] Houses =
        {
            new("h_palace", 0f, 13.4f),
            new("h_hall", -20f, 13.4f),
            new("h_coral", -29.4f, 11.6f),
            new("h_scallop_teal", -36.6f, 11.4f),
            new("h_scallop", 14.1f, 13f),
            new("h_pot", 20.6f, 11.2f),
            new("h_urchin", 28.4f, 15f),
            new("h_conch", 34f, 12.6f),
            new("h_conch_rose", 39f, 11.4f),
            new("h_scallop", -36.6f, -4f),
            new("h_urchin_teal", -27.4f, -4.6f),
            new("h_conch_bell", -21.9f, -5.2f),
            new("h_scallop_coral", -15.4f, -5.4f),
            new("h_kelp", -13.6f, -14.1f),
            new("h_conch_violet", 15.6f, -5.6f),
            new("h_scallop_teal", 21.2f, -5.8f),
            new("h_nautilus", 31.4f, -2.8f),
        };

        /// <summary>Where the oyster with the crown sits, once the Queen has him: on the steps, beside the chair nobody sits on.</summary>
        public static readonly Vector2 King = new(3.9f, 69.7f);

        /// <summary>What the people of this house sit in the dark for while it is missing. The palace, the hall and the three houses of the trades keep their light.</summary>
        public static PearlDebt? Owes(PearlThing house) => (house.Art, house.At.y > 0f) switch
        {
            ("h_urchin_teal", _) or ("h_scallop", true) or ("h_conch_rose", _) or ("h_scallop_teal", false) => PearlDebt.Laughter,
            ("h_coral", _) or ("h_conch_violet", _) or ("h_urchin", _) or ("h_scallop", false) => PearlDebt.Blue,
            ("h_scallop_teal", true) or ("h_kelp", _) or ("h_conch", _) or ("h_nautilus", _) => PearlDebt.Name,
            _ => null,
        };

        /// <summary>The drowned street of the old town: the first street of the sea. The same shops as in every town, and nobody in them.</summary>
        public static readonly PearlThing[] OldHouses =
        {
            new("o_seed", -41f, -22.6f),
            new("o_fish", -34.4f, -22.4f),
            new("o_house", -27f, -22.6f),
            new("o_drop", -19.6f, -22.5f),
            new("o_bakery", -12.5f, -22.4f),
            new("o_cup", 12.6f, -22.5f),
            new("o_stone", 19.6f, -22.4f),
            new("o_claw", 27f, -22.6f),
            new("o_horse", 34.4f, -22.4f),
            new("o_orange", 41.4f, -22.5f),
        };

        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>
        public static readonly float[][] Streets =
        {
            new[] { 0f, -17f, 0f, 1f, 2.3f },
            new[] { 0f, 4f, 0f, 12f, 3.6f },
            new[] { -6f, 2.6f, -20f, 3.2f, 1.7f },
            new[] { -20f, 3.2f, -36.5f, 4.2f, 1.5f },
            new[] { 6f, 2.6f, 20f, 4.2f, 1.7f },
            new[] { 20f, 4.2f, 36.5f, 4.6f, 1.7f },
            new[] { -20f, 3.2f, -20f, 11.4f, 1.6f },
            new[] { -29f, 3.7f, -29.4f, 9.8f, 1.2f },
            new[] { 20.5f, 4.2f, 20.5f, 9.4f, 1.8f },
            new[] { 28.4f, 4.4f, 28.4f, 13f, 1.2f },
            new[] { 28.4f, 10.4f, 39f, 9.8f, 1.1f },
            new[] { -20f, 11.2f, -36.6f, 9.6f, 1.1f },
            new[] { -20f, 11.4f, 0f, 11.8f, 1.2f },
            new[] { 0f, 11.8f, 14.1f, 11.7f, 1.2f },
            new[] { 14.1f, 11.7f, 20.5f, 9.4f, 1.1f },
            new[] { 0f, -8f, -15.4f, -7.2f, 1.5f },
            new[] { -15.4f, -7.2f, -36.6f, -5.6f, 1.4f },
            new[] { -32.4f, -5.8f, -31.4f, 3.7f, 1.1f },
            new[] { -7.8f, -8f, -8f, -14.8f, 1f },
            new[] { -8f, -14.8f, -13.6f, -15.1f, .9f },
            new[] { 0f, -8f, 15f, -7.8f, 1.5f },
            new[] { 15f, -7.8f, 25.4f, -8.4f, 1.4f },
            new[] { 25.4f, -8.4f, 31.4f, -9f, 1.3f },
            new[] { 25.4f, -8.4f, 25.6f, 4.2f, 1.2f },
            new[] { 25.6f, -4.1f, 33.4f, -4.1f, 1.1f },
            new[] { 15.2f, -8f, 15.2f, -13.8f, 1.2f },
            new[] { 15.2f, -13.8f, 21.6f, -13.8f, 1.2f },
        };

        public const float OldRoad = -25.3f, OldRoadHalf = 1.9f;

        /// <summary>The kelp fields: rows of soil between low walls.</summary>
        public static readonly Rect Terraces = new(6.4f, -15.9f, 7.6f, 6f);

        /// <summary>Everything in the streets and between them. Made when it is first asked for: it reads what is in the way.</summary>
        public static PearlThing[] Things => things ??= Lay();
        private static PearlThing[] things;

        private static PearlThing[] Lay()
        {
            var all = new List<PearlThing>
            {
                new("p_fountain", 0f, 2.4f, 5f),
                new("p_airbase", Air.x, Air.y),
                new("p_stage", Stage.x, Stage.y),
                new("p_board", Board.x, Board.y),
                new("p_stall_coral", 14.6f, 6.6f), new("p_stall_teal", 24.9f, 6.8f), new("p_stall_gold", 10.8f, -5.8f),
                new("p_pot", Noodles.x, Noodles.y + .6f, 5f), new("p_table", 20.4f, -11.4f), new("p_table", 22.9f, -12.4f),
                new("p_wash", Wash.x, Wash.y, 4f), new("p_jar0", 24.8f, 11.7f), new("p_jar1", 18.2f, 7.4f),
                new("p_clam", -6.4f, 8.8f), new("p_clam", 6.4f, 8.8f),
                new("p_lamp2", -5.2f, 7.4f), new("p_lamp2", 5.2f, 7.4f), new("p_lamp2", -9.8f, -.2f), new("p_lamp2", 9.8f, -.2f),
                new("p_string", 0f, 8f), new("p_string", -8.4f, 1.2f), new("p_string", 8.4f, 1.2f), new("p_string", 0f, -9.6f),
                new("p_bench", 6.6f, -2.8f), new("p_bench", -15.2f, 5.2f), new("p_bench", -33.4f, 7.4f), new("p_bench", 32f, 7f),
                new("p_rock1", -41.4f, 7f), new("p_rock0", -40.6f, 1f), new("p_rock1", 40.6f, 7.4f), new("p_rock0", 39.6f, .4f),
            };
            foreach (var at in new Vector2[] { new(-2.9f, -5.4f), new(2.9f, -5.4f), new(-13f, .6f), new(-17.4f, 5.4f), new(-25.4f, 1.7f), new(-32.6f, 6.2f), new(-17.6f, 9.6f), new(-31.4f, 8.2f), new(12f, 5.2f), new(17.6f, 1.9f), new(23.7f, 1.9f), new(30.4f, 8.8f),
                new(-11f, -5.4f), new(-18.9f, -5.2f), new(-29f, -7.8f), new(6.6f, -6.2f), new(18.8f, -9.9f), new(23.7f, -10.4f), new(-24.4f, 9.2f), new(-34f, -7.6f), new(34.6f, -5.6f), new(10.6f, 10f), new(-15f, 9.9f) }) all.Add(new("p_lamp", at.x, at.y));
            // Corals, weeds and anemones, by a rule that puts them along the edge and between the houses and always in the same place.
            var dice = new System.Random(59);
            float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            for (int i = 0; i < 74; i++)
            {
                float turn = i / 74f * Mathf.PI * 2f, deep = Between(.86f, .945f);
                var at = Middle + new Vector2(Mathf.Sign(Mathf.Cos(turn)) * Mathf.Pow(Mathf.Abs(Mathf.Cos(turn)), 2f / Power) * Half.x, Mathf.Sign(Mathf.Sin(turn)) * Mathf.Pow(Mathf.Abs(Mathf.Sin(turn)), 2f / Power) * Half.y) * deep;
                string art = i % 3 == 0 ? "p_weed" + dice.Next(3) : i % 3 == 1 ? "p_coral" + dice.Next(6) : "p_anem" + dice.Next(3);
                if (Clear(art, at, 1.1f, all)) all.Add(new(art, at.x, at.y, i % 3 == 1 ? 0f : 5f));
            }
            for (int tries = 0, laid = 0; tries < 1400 && laid < 104; tries++)
            {
                var at = new Vector2(Between(-41f, 41f), Between(-14f, 26f));
                string art = (laid % 9) switch
                {
                    0 or 8 => "p_coral" + dice.Next(6),
                    1 or 5 => "p_weed" + (1 + dice.Next(2)),
                    2 or 6 => "p_anem" + dice.Next(3),
                    3 => "p_star" + dice.Next(3),
                    4 => "p_shell" + dice.Next(3),
                    _ => "p_rock" + dice.Next(3),
                };
                if (Inside(at) < .10f || !Clear(art, at, .8f, all)) continue;
                laid++;
                all.Add(new(art, at.x, at.y, art[2] is 'w' or 'a' ? 5f : 0f));
            }
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 6; i++)
                {
                    var at = new Vector2(Terraces.xMin + .9f + i * 1.32f, Terraces.yMin + .7f + row * 1.5f);
                    if (Inside(at) > .05f && StreetAt(at) > .5f) all.Add(new("p_weed" + (row % 2 == 0 ? 1 : 2), at.x, at.y, 5f));
                }
            foreach (float x in new[] { -44f, -37.6f, -30.6f, -23f, -16f, -8.6f, 8.8f, 16f, 23.2f, 30.8f, 38f, 44.6f }) all.Add(new("p_weed" + (Mathf.Abs((int)x) % 2), x, -22.2f, 4f));
            foreach (float x in new[] { -45f, -31f, -14f, 9f, 25f, 43f }) all.Add(new("p_rock" + (Mathf.Abs((int)x) % 3), x, -28.4f));
            return all.ToArray();
        }

        /// <summary>Above 0 on the whale's back, 1 at its middle.</summary>
        public static float Inside(Vector2 at)
        {
            var u = at - Middle;
            return 1f - Mathf.Pow(Mathf.Abs(u.x) / Half.x, Power) - Mathf.Pow(Mathf.Abs(u.y) / Half.y, Power);
        }

        /// <summary>How far a point lies from the edge of the nearest street; below 0 on it.</summary>
        public static float StreetAt(Vector2 at)
        {
            float best = Mathf.Min(99f, new Vector2((at.x - Square.x) / 1.25f, at.y - Square.y).magnitude - 6.6f);
            foreach (var one in Streets)
            {
                Vector2 a = new(one[0], one[1]), b = new(one[2], one[3]), way = b - a;
                float k = Mathf.Clamp01(Vector2.Dot(at - a, way) / way.sqrMagnitude);
                best = Mathf.Min(best, (at - a - way * k).magnitude - one[4]);
            }
            return best;
        }

        /// <summary>Whether feet stand on stone: a street, the hall, the old road outside the gate or the steps between them.</summary>
        public static bool Paved(Vector2 at) =>
            InHall(at) || StreetAt(at) < 0f || Mathf.Abs(at.y - OldRoad) < OldRoadHalf || Mathf.Abs(at.x) < GateWay && at.y > OldRoad && at.y < Gate.y;

        /// <summary>Whether there is room for one more thing: beside the streets and the places, not behind a house and not in front of a door.</summary>
        private static bool Clear(string art, Vector2 at, float margin, List<PearlThing> all)
        {
            if (StreetAt(at) < margin || (at - Air).magnitude < 5f || new Vector2((at.x - Pool.x) / 1.6f, at.y - Pool.y).magnitude < 4.2f || Terraces.Contains(at)) return false;
            // What is tall must not reach into the street behind it either.
            var own = PearlSolids.Of(art);
            if (own != null && (StreetAt(at + new Vector2(own.Room.xMin, own.Room.yMax)) < .3f || StreetAt(at + new Vector2(own.Room.xMax, own.Room.yMax)) < .3f)) return false;
            foreach (var house in Houses)
                if (PearlSolids.Of(house.Art) is { } edge && (edge.Near(at - house.At, 1f) || edge.Near(at + Vector2.up * 1.2f - house.At, .9f) || Mathf.Abs(at.x - house.At.x) < 1.6f && at.y < house.At.y && at.y > house.At.y - 2.4f)) return false;
            if (Mathf.Abs(at.x) < 7.4f && at.y < Gate.y + 9.6f) return false;
            foreach (var one in all)
                if ((one.At - at).sqrMagnitude < 2.6f || PearlSolids.Of(one.Art) is { } edge && (edge.Near(at - one.At, .7f) || edge.Near(at + Vector2.up - one.At, .6f))) return false;
            return true;
        }

        /// <summary>Half as wide as the way through the gate.</summary>
        private const float GateWay = 2.4f;

        /// <summary>Where feet may not go: outside the whale, off the old road, into the pool.</summary>
        public static List<Vector2[]> Walls()
        {
            var walls = new List<Vector2[]>();
            const int Parts = 48;
            var rim = new List<Vector2>();
            for (int i = 0; i <= Parts; i++)
            {
                float turn = -Mathf.PI * .5f + (i + .0f) / Parts * Mathf.PI * 2f, c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                rim.Add(Middle + new Vector2(Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 2f / Power) * Half.x, Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 2f / Power) * Half.y) * .965f);
            }
            // One slab for each piece of the rim. The two that meet in the gate begin beside the way through it.
            for (int i = 0; i < Parts; i++)
            {
                Vector2 a = rim[i], b = rim[i + 1], outward = ((a + b) * .5f - Middle).normalized * 1.6f;
                if (a.y < Middle.y && Mathf.Min(Mathf.Abs(a.x), Mathf.Abs(b.x)) < GateWay)
                {
                    if (Mathf.Abs(a.x) < Mathf.Abs(b.x)) a = Vector2.Lerp(b, a, (Mathf.Abs(b.x) - GateWay) / (Mathf.Abs(b.x) - Mathf.Abs(a.x)));
                    else b = Vector2.Lerp(a, b, (Mathf.Abs(a.x) - GateWay) / (Mathf.Abs(a.x) - Mathf.Abs(b.x)));
                }
                walls.Add(new[] { a, b, b + outward, a + outward });
            }
            // The old road: a strip along the foot of the whale with one way up, to the gate.
            walls.Add(Box(-47f, -28.6f, 47f, -27.4f));
            walls.Add(Box(-47f, -22.9f, -2.6f, -18.4f));
            walls.Add(Box(2.6f, -22.9f, 47f, -18.4f));
            walls.Add(Box(-48f, -29f, -45.6f, -20f));
            walls.Add(Box(45.6f, -29f, 48f, -20f));
            var pool = new Vector2[14];
            for (int i = 0; i < pool.Length; i++) pool[i] = Pool + new Vector2(Mathf.Cos(i / 14f * Mathf.PI * 2f) * 4.6f, Mathf.Sin(i / 14f * Mathf.PI * 2f) * 2.5f);
            walls.Add(pool);
            return walls;
        }

        /// <summary>Everything that cannot be walked through: every house, the pillars of the gate and what is hard in the streets.</summary>
        public static IReadOnlyList<(string Art, Vector2 At, SolidEdge Edge)> InTheWay
        {
            get
            {
                if (inTheWay != null) return inTheWay;
                var all = new List<(string, Vector2, SolidEdge)>();
                void Add(string art, Vector2 at)
                {
                    if (PearlSolids.Of(art) is { } edge) all.Add((art, at, edge));
                }
                foreach (var house in Houses) Add(house.Art, house.At);
                foreach (var house in OldHouses) Add(house.Art, house.At);
                foreach (var thing in Things) Add(thing.Art, thing.At);
                Add("h_gate", Gate);
                if (PearlSolids.Of("h_gate") is { } pillar) all.Add(("h_gate", Gate, pillar.Turned()));
                return inTheWay = all;
            }
        }

        private static List<(string, Vector2, SolidEdge)> inTheWay;

        /// <summary>Whether somebody can stand here: on the whale or on the old road, and not in a house, a coral or anything else that is hard.</summary>
        public static bool Open(Vector2 at, float margin = .35f)
        {
            if (InHall(at)) return at.x > ThroneRoom.xMin + margin && at.x < ThroneRoom.xMax - margin && at.y > ThroneRoom.yMin + margin && at.y < ThroneRoom.yMax - margin;
            bool road = at.y > OldRoad - 2.1f + margin && at.y < OldRoad + 2.4f - margin && Mathf.Abs(at.x) < 45.6f - margin, steps = Mathf.Abs(at.x) < GateWay - margin && at.y > OldRoad && at.y < Gate.y + 3f;
            if (!road && !steps)
            {
                if (Inside(at) < .085f + margin * .05f) return false;
                Vector2 pool = at - Pool;
                if (pool.x * pool.x / (4.6f + margin) / (4.6f + margin) + pool.y * pool.y / (2.5f + margin) / (2.5f + margin) < 1f) return false;
            }
            foreach (var one in InTheWay) if (one.Edge.Near(at - one.At, margin)) return false;
            return true;
        }

        /// <summary>Whether the way between two places is free.</summary>
        public static bool Way(Vector2 from, Vector2 to)
        {
            int n = Mathf.CeilToInt((to - from).magnitude / .4f);
            for (int i = 1; i <= n; i++) if (!Open(Vector2.Lerp(from, to, i / (float)n))) return false;
            return true;
        }

        /// <summary>Room for one more beside somebody who stands here: on their left if there is any.</summary>
        public static Vector2 Beside(Vector2 at)
        {
            foreach (var step in new Vector2[] { new(-1.5f, -.2f), new(1.5f, -.2f), new(-1.1f, 1.1f), new(1.1f, 1.1f), new(-1.1f, -1.1f), new(1.1f, -1.1f), new(0f, 1.6f), new(0f, -1.6f) })
                if (Open(at + step, .3f)) return at + step;
            return at + new Vector2(-1.5f, -.2f);
        }

        private static Vector2[] Box(float x0, float y0, float x1, float y1) => new Vector2[] { new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1) };
    }
}
