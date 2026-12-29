using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>A building: its picture, the middle of its foot, how wide and deep its foot is.</summary>
    public readonly struct PearlHouse
    {
        public readonly string Art;
        public readonly Vector2 At, Foot;
        public PearlHouse(string art, float x, float y, float wide, float deep) => (Art, At, Foot) = (art, new Vector2(x, y), new Vector2(wide, deep));
    }

    /// <summary>A thing in the street. Frames per second 0 stands still; solid 0 is no obstacle, else how wide its foot is.</summary>
    public readonly struct PearlThing
    {
        public readonly string Art;
        public readonly Vector2 At;
        public readonly float Speed, Solid;
        public PearlThing(string art, float x, float y, float speed = 0f, float solid = 0f) => (Art, At, Speed, Solid) = (art, new Vector2(x, y), speed, solid);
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

        public static readonly Vector2 Square = new(0f, 2.5f), Air = new(36.5f, 4.6f), Pool = new(-36.5f, 4.2f), Gate = new(0f, -17f), PalaceDoor = new(0f, 12.4f), Stage = new(-10.5f, 6.8f), Bench = new(5.2f, -1.2f),
            Shop = new(20.5f, 9.6f), Noodles = new(17.4f, -10.6f), Bell = new(-22.5f, .2f), Hall = new(-20f, 12.6f), OldStreet = new(-38f, -25.3f), Bakery = new(-12.5f, -22.4f), Board = new(-5.6f, -1.4f), Wash = new(27.6f, -3.4f);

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

        public static readonly PearlHouse[] Houses =
        {
            new("h_palace", 0f, 13.4f, 19.6f, 3.4f),
            new("h_hall", -20f, 13.4f, 9.2f, 2.6f),
            new("h_coral", -29.4f, 11.6f, 3f, 1.8f),
            new("h_pot", 20.5f, 11.2f, 4.6f, 2f),
            new("h_urchin", 28f, 15f, 4.4f, 1.8f),
            new("h_conch", 34f, 12.6f, 3.4f, 1.8f),
            new("h_scallop", -31.6f, -1.4f, 4f, 1.8f),
            new("h_conch", -22.5f, 1.4f, 3.4f, 1.8f),
            new("h_scallop_coral", -15.4f, -3.6f, 4f, 1.8f),
            new("h_urchin", -25.6f, -7.6f, 4.4f, 1.8f),
            new("h_scallop_teal", -10.6f, -11.6f, 4f, 1.8f),
            new("h_kelp", 27.6f, -8.8f, 4f, 1.8f),
            new("h_hull", 30.2f, .4f, 6f, 1.9f),
            new("h_scallop", 22.4f, 1.2f, 4f, 1.8f),
            new("h_conch", 15f, -3.4f, 3.4f, 1.8f),
            new("h_scallop_teal", 21.8f, -5.2f, 4f, 1.8f),
            new("h_scallop_coral", -36.6f, 11.4f, 4f, 1.8f),
        };

        /// <summary>The drowned street of the old town. The same shops as at home, and nobody in them.</summary>
        public static readonly PearlHouse[] OldHouses =
        {
            new("shop_Seed", -41f, -22.6f, 5f, 1.6f),
            new("shop_Fishing", -34.4f, -22.4f, 5f, 1.6f),
            new("house", -27f, -22.6f, 6.2f, 1.8f),
            new("shop_Pharmacy", -19.6f, -22.5f, 5f, 1.6f),
            new("shop_Cake", -12.5f, -22.4f, 5f, 1.6f),
            new("shop_Brewery", 12.6f, -22.5f, 5f, 1.6f),
            new("shop_Material", 19.6f, -22.4f, 5f, 1.6f),
            new("shop_Building", 27f, -22.6f, 5f, 1.6f),
            new("shop_Livestock", 34.4f, -22.4f, 5f, 1.6f),
            new("shop_OrangeFarm", 41.4f, -22.5f, 5f, 1.6f),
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
            new[] { 27.6f, 4.4f, 28f, 13f, 1.2f },
            new[] { 28f, 10.4f, 34f, 10.6f, 1.1f },
            new[] { 0f, -7.4f, -15.4f, -6.2f, 1.5f },
            new[] { -15.4f, -6.2f, -31.6f, -4f, 1.4f },
            new[] { -31.6f, -4f, -29f, 3.7f, 1.2f },
            new[] { 0f, -7.4f, 15f, -6.4f, 1.5f },
            new[] { 15f, -6.4f, 24.6f, -7.2f, 1.3f },
            new[] { 24.6f, -7.2f, 26f, -1.6f, 1.2f },
            new[] { 26f, -1.6f, 27.6f, 4.4f, 1.2f },
            new[] { 14f, -6.6f, 16.6f, -11.6f, 1.2f },
            new[] { -20f, 11.2f, -36.6f, 9.6f, 1.1f },
        };

        public const float OldRoad = -25.3f, OldRoadHalf = 1.9f;

        /// <summary>The kelp fields: rows of soil between low walls.</summary>
        public static readonly Rect Terraces = new(5.4f, -15.6f, 8.4f, 6.4f);

        public static readonly PearlThing[] Things = Lay();

        private static PearlThing[] Lay()
        {
            var all = new List<PearlThing>
            {
                new("p_fountain", 0f, 2.4f, 5f, 7f),
                new("p_airbase", Air.x, Air.y),
                new("p_stage", Stage.x, Stage.y, 0f, 5.6f),
                new("p_board", Board.x, Board.y, 0f, 2f),
                new("p_stall_coral", 14.6f, 6.6f, 0f, 4.4f), new("p_stall_teal", 25.4f, 6.8f, 0f, 4.4f), new("p_stall_gold", 13.4f, .2f, 0f, 4.4f),
                new("p_pot", Noodles.x, Noodles.y + .6f, 5f, 2f), new("p_table", 14.2f, -9.4f, 0f, 1.6f), new("p_table", 20.6f, -11.4f, 0f, 1.6f),
                new("p_wash", Wash.x, Wash.y + 1.4f, 4f), new("p_jar0", 17.4f, 9.4f, 0f, 1f), new("p_jar1", 18.4f, 9.1f, 0f, 1f), new("p_jar0", 24f, 9.3f, 0f, 1f),
                new("p_clam", -7.6f, 9.6f, 0f, 1.6f), new("p_clam", 7.6f, 9.6f, 0f, 1.6f),
                new("p_lamp2", -5.2f, 7.4f, 0f, .6f), new("p_lamp2", 5.2f, 7.4f, 0f, .6f), new("p_lamp2", -8.2f, -2f, 0f, .6f), new("p_lamp2", 8.2f, -2f, 0f, .6f),
                new("p_string", 0f, 8f), new("p_string", -8.4f, 1.2f), new("p_string", 8.4f, 1.2f), new("p_string", 0f, -9.6f), new("p_string", 0f, -14f),
                new("p_bench", 5.2f, -1.8f, 0f, 2f), new("p_bench", -9.2f, 3.6f, 0f, 2f), new("p_bench", -33.4f, 8.2f, 0f, 2f), new("p_bench", 31.6f, 7f, 0f, 2f),
                new("p_rock1", -41.4f, 7f, 0f, 2.2f), new("p_rock0", -40.6f, 1f, 0f, 1.6f), new("p_rock2", -32f, 1f, 0f, 1f), new("p_rock1", 40.6f, 8f, 0f, 2.2f), new("p_rock0", 39.6f, .4f, 0f, 1.6f),
            };
            foreach (float y in new[] { -5.4f, -10f, -14.4f }) { all.Add(new("p_lamp", -3.2f, y, 0f, .4f)); all.Add(new("p_lamp", 2.6f, y, 0f, .4f)); }
            foreach (var at in new Vector2[] { new(-13f, .6f), new(-17.4f, 5.4f), new(-25.4f, 1.8f), new(-32.6f, 5.8f), new(-17.6f, 9.6f), new(-31.4f, 9.2f), new(12f, 5.2f), new(17.6f, 2.2f), new(25.6f, 2.5f), new(32.4f, 2.6f), new(30.4f, 9.2f),
                new(-8f, -5.4f), new(-19.4f, -4.4f), new(-28.6f, -6.2f), new(8f, -5.4f), new(18.6f, -8f), new(28.6f, -4.8f), new(-24.4f, 10f) }) all.Add(new("p_lamp", at.x, at.y, 0f, .4f));
            // Corals, weeds and anemones, by a rule that puts them along the edge and between the houses and always in the same place.
            var dice = new System.Random(59);
            float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            for (int i = 0; i < 74; i++)
            {
                float turn = i / 74f * Mathf.PI * 2f, deep = Between(.86f, .945f);
                var at = Middle + new Vector2(Mathf.Sign(Mathf.Cos(turn)) * Mathf.Pow(Mathf.Abs(Mathf.Cos(turn)), 2f / Power) * Half.x, Mathf.Sign(Mathf.Sin(turn)) * Mathf.Pow(Mathf.Abs(Mathf.Sin(turn)), 2f / Power) * Half.y) * deep;
                if (!Clear(at, 1.6f)) continue;
                all.Add(i % 3 == 0 ? new("p_weed" + dice.Next(3), at.x, at.y, 5f) : i % 3 == 1 ? new("p_coral" + dice.Next(6), at.x, at.y, 0f, 1.4f) : new("p_anem" + dice.Next(3), at.x, at.y, 5f));
            }
            for (int tries = 0, laid = 0; tries < 900 && laid < 96; tries++)
            {
                var at = new Vector2(Between(-41f, 41f), Between(-14f, 26f));
                if (!Clear(at, 1.1f) || Inside(at) < .10f) continue;
                bool alone = true;
                foreach (var one in all) if ((one.At - at).sqrMagnitude < 2.6f) { alone = false; break; }
                if (!alone) continue;
                laid++;
                all.Add((laid % 9) switch
                {
                    0 => new("p_coral" + dice.Next(6), at.x, at.y, 0f, 1.4f),
                    1 or 5 => new("p_weed" + (1 + dice.Next(2)), at.x, at.y, 5f),
                    2 or 6 => new("p_anem" + dice.Next(3), at.x, at.y, 5f),
                    3 => new("p_star" + dice.Next(3), at.x, at.y),
                    4 => new("p_shell" + dice.Next(3), at.x, at.y),
                    7 => new("p_rock" + dice.Next(3), at.x, at.y, 0f, 1.2f),
                    _ => new("p_weed2", at.x, at.y, 5f),
                });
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

        private static bool Clear(Vector2 at, float margin)
        {
            if (StreetAt(at) < margin * .7f) return false;
            if ((at - Air).magnitude < 5f || new Vector2((at.x - Pool.x) / 1.6f, at.y - Pool.y).magnitude < 4.2f || Terraces.Contains(at)) return false;
            foreach (var house in Houses)
                if (Mathf.Abs(at.x - house.At.x) < house.Foot.x * .5f + margin + .8f && at.y > house.At.y - margin - .3f && at.y < house.At.y + house.Foot.y + 3.4f + (house.Art == "h_palace" ? 12f : 0f)) return false;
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

        /// <summary>How wide and how deep the foot of a thing is.</summary>
        public static Vector2 Foot(PearlThing thing) => new(thing.Solid, thing.Art == "p_fountain" ? 2.6f : thing.Art == "p_stage" ? 1.6f : Mathf.Min(1.1f, thing.Solid * .6f));

        /// <summary>Whether somebody can stand here: on the whale or on the old road, and not in a house.</summary>
        public static bool Open(Vector2 at, float margin = .35f)
        {
            if (at.y > OldRoad - 2.1f + margin && at.y < OldRoad + 2.4f - margin && Mathf.Abs(at.x) < 45.6f - margin) return true;
            if (Mathf.Abs(at.x) < 2.6f - margin && at.y > OldRoad && at.y < Gate.y + 3f) return true;
            if (Inside(at) < .085f + margin * .05f) return false;
            Vector2 pool = at - Pool;
            if (pool.x * pool.x / (4.6f + margin) / (4.6f + margin) + pool.y * pool.y / (2.5f + margin) / (2.5f + margin) < 1f) return false;
            if (Mathf.Abs(at.x) is > 1.9f and < 6.4f && at.y > Gate.y - .2f && at.y < Gate.y + 1.6f + margin) return false;
            foreach (var house in Houses) if (On(at, house.At, house.Foot, margin)) return false;
            foreach (var thing in Things) if (thing.Solid > 0f && On(at, thing.At, Foot(thing), margin)) return false;
            return true;
        }

        private static bool On(Vector2 at, Vector2 foot, Vector2 size, float margin) => Mathf.Abs(at.x - foot.x) < size.x * .5f + margin && at.y > foot.y - margin && at.y < foot.y + size.y + margin;

        /// <summary>Whether the way between two places is free.</summary>
        public static bool Way(Vector2 from, Vector2 to)
        {
            int n = Mathf.CeilToInt((to - from).magnitude / .4f);
            for (int i = 1; i <= n; i++) if (!Open(Vector2.Lerp(from, to, i / (float)n))) return false;
            return true;
        }

        private static Vector2[] Box(float x0, float y0, float x1, float y1) => new Vector2[] { new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1) };
    }
}
