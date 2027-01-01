using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What lies under a foot.</summary>
    public enum PawUnder { Grass, Stone, Sand, Wood }

    /// <summary>
    /// Where everything stands in Pawprint Harbor, an island in the shape of a crescent moon that lies round its own bay. Units. The painter of the ground
    /// (Doc/Dev/PixelArt/paw_isle.py) reads the shores, the streets, the terrace and the places from this file, so what is painted and what stands on it are
    /// the same.
    /// </summary>
    public static class PawMap
    {
        public static readonly Rect Painted = new(-46f, -45f, 92f, 90f);

        /// <summary>What the small map shows: the same with more of the sea on both sides, because a map is wider than high.</summary>
        public static readonly Rect Charted = new(-70.8f, -45f, 141.6f, 90f);

        /// <summary>The moon: a round island, out of which the bay takes a smaller round.</summary>
        public const float Outer = 37f, Inner = 26.7f;
        public static readonly Vector2 Bay = new(12.6f, -3.5f);
        /// <summary>This much of the shore is beach before the grass begins; on the small isles less.</summary>
        public const float Beach = 1.7f, Strand = .8f;

        /// <summary>
        /// In the arms of the moon lies what a moon would like for itself. First the print of a paw: rounds of land, x, y and half their breadth; three make the pad, four are toes, and on every
        /// toe stands a house. Under it swims a fish, with a wheel, a stage and a carousel on its back, and after the fish rolls a ball of wool, on which are a playground and a house of glass.
        /// </summary>
        public static readonly float[][] Isles =
        {
            new[] { 19f, -2.8f, 6.4f }, new[] { 14.7f, -6.2f, 4.7f }, new[] { 23.3f, -6.2f, 4.7f },
            new[] { 7.9f, 1.2f, 3.8f }, new[] { 13.8f, 8.2f, 3.8f }, new[] { 24.2f, 8.2f, 3.8f }, new[] { 30.1f, 1.2f, 3.8f },
            new[] { 6.4f, -21f, 4.4f }, new[] { 10.8f, -21f, 5.4f }, new[] { 15.2f, -21f, 5.5f }, new[] { 19.6f, -20.9f, 4.8f }, new[] { 2.8f, -20.9f, 2.6f }, new[] { 1.1f, -18.9f, 2.1f }, new[] { 1.1f, -22.9f, 2.1f },
            new[] { 33f, -17.4f, 6.3f },
        };

        /// <summary>The pool under the spout of the Pouring Pot, and the brook that leaves it for the bay: half the breadth, and then the points.</summary>
        public static readonly float[][] Brook =
        {
            new[] { 1.5f, 20.2f, -2.7f, 21.4f, -2.7f },
            new[] { .72f, 20.7f, -3.6f, 20.2f, -5.2f, 19.2f, -7.2f, 19f, -10.4f },
        };

        /// <summary>So many of the boards are piers, which reach beyond their ends and have no rail; those after them are bridges with a light at their corners. All are of wafer and icing.</summary>
        public const int Piers = 6;

        /// <summary>Boards on posts: from one point to another, x, y, x, y and half their breadth. The Fog Pier, the Nine Bell Walk, the Low Tide Steps, a small pier for whoever fishes.</summary>
        public static readonly float[][] Decks =
        {
            new[] { -15.2f, -6.2f, 1f, -6.2f, 1.6f },
            new[] { 1f, -8.4f, 1f, -4f, 1.6f },
            new[] { .4f, -31.9f, 9f, -33f, 1.2f },
            new[] { 9f, -33f, 17f, -31.4f, 1.2f },
            new[] { 17f, -31.4f, 20.4f, -29.6f, 1.6f },
            new[] { 28.1f, 20f, 27.3f, 16.9f, 1.3f },
            new[] { 3.4f, 24f, 3.4f, 17.6f, 1f },
            // to the print of the paw, from toe to toe, and over the brook
            new[] { 2f, -4.8f, 5.8f, -.6f, .9f }, new[] { 3.6f, 17.4f, 8.4f, 9.8f, .9f }, new[] { 8.4f, 9.8f, 11.4f, 6.9f, .9f },
            new[] { 10.7f, .5f, 12.2f, 5.6f, .85f }, new[] { 16.6f, 7.9f, 21.4f, 7.9f, .85f }, new[] { 26f, 5.7f, 27.3f, .3f, .85f },
            new[] { 9.9f, -1.6f, 12f, -3.8f, .85f }, new[] { 28.1f, -1.6f, 26f, -3.8f, .85f }, new[] { 17f, -7f, 20.6f, -7f, .85f },
            // to the fish, from it to the wool, and home along its tail
            new[] { 12.6f, -9.2f, 9.8f, -16.8f, .95f }, new[] { 22.9f, -21.8f, 28.3f, -19.6f, .95f }, new[] { 25.7f, -8.8f, 28.7f, -14.2f, .95f }, new[] { -.7f, -27.6f, 1.4f, -23.4f, .95f },
        };

        /// <summary>Streets of iced biscuit: half their breadth, and then the points they go through.</summary>
        public static readonly float[][] Streets =
        {
            new[] { 1.15f, -13.6f, -6.2f, -17f, -6f, -20f, -5f },
            new[] { 1.05f, -22.5f, -8f, -22.7f, -13.5f, -21.8f, -19.4f, -17.6f, -24.4f, -11f, -27.6f, -4.4f, -30.2f, .6f, -31.8f },
            new[] { 1f, -30.6f, -19.2f, -26f, -19.5f, -21.8f, -19.4f, -17f, -19.6f, -12.2f, -19.4f },
            new[] { .95f, -26f, -5f, -29.6f, -5.6f, -33f, -5.5f },
            new[] { .95f, -19f, -2.6f, -15.6f, .4f, -14.8f, 4.4f, -14.8f, 9.4f },
            new[] { .95f, -26f, -2.4f, -29.8f, .8f, -31.2f, 5f, -31.2f, 9.4f },
            new[] { .95f, -31.2f, 12.6f, -30.6f, 14.1f, -27f, 14.8f, -21f, 16.8f, -14.6f, 18.6f, -8f, 21.6f, -2f, 24.6f, 5f, 27f, 12f, 27.8f, 18.6f, 26f, 24.4f, 22.7f, 27.9f, 20.2f },
            new[] { .95f, -14.8f, 12.6f, -14.8f, 15.4f, -14.6f, 18.6f },
        };

        /// <summary>Lanes of pink sugar between gumdrops: half their breadth, and then the points they go through.</summary>
        public static readonly float[][] Lanes =
        {
            new[] { .42f, -17.4f, -24.8f, -20f, -27f, -22.6f, -28.6f },
            new[] { .42f, -10.6f, -28f, -13.2f, -30.8f, -13.4f, -33f },
            new[] { .42f, -26.6f, -19.8f, -27.4f, -21.4f, -28.2f, -22.8f },
            new[] { .42f, -14.4f, 14f, -12.4f, 13.6f, -10.2f, 14f },
            new[] { .42f, -9.05f, 21.2f, -9.05f, 25f, -8.4f, 28.8f, -3.6f, 31.6f, 2.4f, 33.2f },
            new[] { .42f, -21.6f, 16.8f, -22.6f, 19.6f, -23.4f, 23.2f, -20.4f, 24.6f, -17.6f, 25.4f },
            new[] { .42f, 3.4f, 26.4f, 3.4f, 23.6f },
            new[] { .42f, -8.4f, 28.8f, -11.4f, 29.3f, -14.6f, 29.5f },
            new[] { .42f, 18.9f, 26f, 19.3f, 28.1f },
            new[] { .5f, 12f, -3.8f, 13.6f, -6f, 17f, -7f }, new[] { .5f, 20.6f, -7f, 24.4f, -6f, 26f, -3.8f },
            new[] { .5f, 5.8f, -.6f, 7.9f, .1f, 9.9f, -1.6f }, new[] { .5f, 7.9f, .1f, 10.7f, .5f }, new[] { .5f, 11.4f, 6.9f, 13.4f, 6.9f, 16.6f, 7.9f }, new[] { .5f, 12.2f, 5.6f, 13.4f, 6.9f },
            new[] { .5f, 21.4f, 7.9f, 24.2f, 6.8f, 26f, 5.7f }, new[] { .5f, 27.3f, .3f, 30.1f, .1f, 28.1f, -1.6f },
            // over the fish and round the wool
            new[] { .55f, 13.6f, -6f, 12.6f, -9.2f }, new[] { .6f, 9.8f, -16.8f, 9.6f, -19f, 10.6f, -21.4f }, new[] { .6f, 1.4f, -23.4f, 3.4f, -22.4f, 7f, -22.2f, 10.4f, -22.2f }, new[] { .6f, 17.4f, -22.4f, 20.4f, -22.9f, 22.9f, -21.8f },
            new[] { .5f, -.7f, -27.6f, -1.7f, -28.7f, -1.6f, -30.8f }, new[] { .55f, 24.4f, -6f, 25.7f, -8.8f },
            new[] { .5f, 28.7f, -14.2f, 28.7f, -16.4f, 29.4f, -18.4f, 31.4f, -19.6f, 34f, -19.4f, 36.4f, -17.8f }, new[] { .5f, 28.3f, -19.6f, 30.2f, -19.4f }, new[] { .5f, 33.9f, -15.3f, 33.6f, -17.2f, 33.8f, -19.4f }, new[] { .5f, 31.4f, -19.6f, 32.2f, -21.4f, 34.4f, -22f },
        };

        /// <summary>The paved square, how far it reaches sideways and how far up and down.</summary>
        public static readonly Vector2 Square = new(-22.6f, -4.4f), SquareSize = new(6.1f, 5.1f);

        /// <summary>The plaza on the back of the fish, where something is on every evening: its middle, and how far it reaches.</summary>
        public static readonly Vector2 Plaza = new(13.9f, -21.9f), PlazaSize = new(4.1f, 2.5f);
        /// <summary>What turns, and the stage: where the middle of the foot of each of them is.</summary>
        public static readonly Vector2 Wheel = new(5f, -20.1f), Carousel = new(20.2f, -19.8f), Stage = new(13.9f, -18.7f);

        /// <summary>The wall between the lower and the upper town: its rim is at a + b sin(c x + d) + e sin(f x), and it is this high.</summary>
        public static readonly float[] Rim = { 12.3f, .34f, .33f, 1f, .16f, .9f };
        public const float WallHeight = 2.4f, WallEnds = -4f;
        /// <summary>The steps through the wall: where, and how wide.</summary>
        public static readonly float[][] Flights = { new[] { -31.2f, 3.5f }, new[] { -14.8f, 3.5f } };

        public static readonly Vector2 Arrival = new(-.8f, -6.2f), HarborBell = new(1f, -3.6f), Boat = new(5.2f, -6.6f), Oar = new(1.9f, -7.7f), Fountain = new(-22.6f, -5.2f),
            Exchange = new(-28.2f, -18.9f), Loft = new(-32.1f, -5.2f), Kitchen = new(-16.4f, -18.9f), Tally = new(-22.6f, 1.6f), Light = new(24f, 23.4f), Stairs = new(-13.1f, 13.7f), Yard = new(-17.3f, 5.8f),
            Steps = new(27.5f, 17.6f), Drowned = new(26.6f, 14.6f), NinthBell = new(20.1f, -29.6f), FishRack = new(-25.2f, -22.2f), LoftRoof = new(-31.6f, 1.7f), Teapot = new(15.4f, -1.9f), Pool = new(20.8f, -2.7f), StampedDoor = new(-13.8f, -23.5f), Bowl = new(-19f, -19.7f), ShopCrate = new(-17.6f, 14.1f), ShopByKitchen = new(-19.8f, -20.5f);

        /// <summary>The nine posts; the last one has no bell.</summary>
        public static readonly Vector2[] Posts =
        {
            new(1.4f, -30.5f), new(3.6f, -30.8f), new(5.8f, -31.1f), new(8f, -31.4f), new(10.2f, -31.3f), new(12.4f, -30.8f), new(14.6f, -30.4f), new(16.8f, -29.9f), new(21.2f, -28.8f),
        };

        public static readonly PearlThing[] Houses =
        {
            new("ph_tally", -22.6f, 2.6f), new("ph_exchange", -28.2f, -17.6f), new("ph_loft", -32.1f, -3.9f), new("ph_kitchen", -16.4f, -17.6f), new("ph_light", 24f, 24.6f),
            new("ph_face0", 13.2f, 29.6f), new("ph_loaf", -27.2f, 16.4f), new("ph_condo", -19.9f, 18.7f), new("ph_face1", -12.4f, 21f), new("ph_face2", -5.8f, 24.2f), new("ph_box", .4f, 27f), new("ph_face3", 6.9f, 29f),
            new("ph_boat0", -13.8f, -22.6f), new("ph_boat1", -9.2f, -24.8f), new("ph_boat2", -4.7f, -26.9f), new("ph_boat3", -17.6f, 26.6f),
            new("ph_boat2", -21.4f, -26.6f), new("ph_boat3", -17f, -29.8f), new("ph_boat0", -11.4f, -32.4f), new("ph_boat1", -6.4f, -33.8f),
            new("ph_cap0", 7.9f, 1.4f), new("ph_cap1", 13.4f, 8.4f), new("ph_cap2", 24.4f, 8.4f), new("ph_cap3", 30.1f, 1.4f), new("ph_cap4", -14.6f, 30.4f), new("ph_cap5", 19.3f, 28.9f),
            new("ph_glass", 33.9f, -14.8f),
        };

        /// <summary>A door one can go in at: the number of its house (-1 for the pavilion under the Pouring Pot), the room behind it, and what is told when one knocks.</summary>
        public readonly struct Door
        {
            public readonly int House;
            public readonly string Room, Told;
            public Door(int house, string room, string told = null) => (House, Room, Told) = (house, room, told);
            /// <summary>Where one stands before it.</summary>
            public Vector2 At => (House < 0 ? Teapot : Houses[House].At) + new Vector2(0f, -.5f);
        }

        public static readonly Door[] Doors =
        {
            new(0, "tally"), new(1, "exchange"), new(2, "loft"), new(3, "kitchen"), new(4, "light"),
            new(5, "sun", "house_0"), new(8, "moon", "house_0"), new(9, "pearls", "house_0"), new(11, "wool", "house_0"), new(6, "bread", "house_1"), new(7, "tower", "house_2"), new(10, "box", "house_3"),
            new(12, "hulla", "house_4"), new(13, "hullb", "house_5"), new(14, "hulla", "house_6"), new(15, "hullb", "house_7"), new(16, "hulla", "house_7"), new(17, "hullb", "house_4"), new(18, "hulla", "house_6"), new(19, "hullb", "house_5"),
            new(20, "cup", "cap_0"), new(21, "shells", "cap_1"), new(22, "ices", "cap_2"), new(23, "cake", "cap_3"), new(24, "cocoa", "cap_4"), new(25, "flan", "cap_5"), new(-1, "tea", "cap_6"), new(26, "garden", "glass_0"),
        };

        /// <summary>The three of the eight boats that grow faint when everybody has chosen for themselves.</summary>
        public static readonly int[] Faint = { 14, 17, 19 };

        /// <summary>What stands about: lamps, benches, stalls, trees, beds. What begins with pt_flat lies in the lawn, and one walks over it.</summary>
        public static readonly PearlThing[] Laid =
        {
            new("pp_fountain", -22.6f, -5.2f, 13f), new("pp_harborbell", 1f, -3.4f), new("pp_height", -11.4f, 13.9f), new("pp_shed", -32.6f, -8.6f), new("pp_mill", -24.6f, 24.2f, 6f), new("pt_gate", -22.6f, -14.2f), new("pt_statue0", -6.4f, 31.9f), new("pt_statue1", -15.9f, -8.8f), new("pt_statue2", 24.6f, -7.4f), new("pt_statue3", 16.8f, 24.5f), new("pt_statue4", -28.7f, 3f), new("pt_teapot", 15.4f, -1.9f), new("pt_signpost", -18.4f, 12.3f),
            new("pp_rack", -25.2f, -22f),
            // lamps
            new("pp_yarn0", -28.4f, 0.4f), new("pp_yarn0", -17f, -9.4f), new("pp_yarn0", -24.6f, 14.2f), new("pp_yarn0", -4.9f, 21.6f), new("pp_yarn0", 15f, 25.9f), new("pp_yarn0", -7.2f, -27.3f), new("pp_yarn0", -8.6f, -4.5f),
            new("pp_yarn1", -16.9f, 0.3f), new("pp_yarn1", -25.4f, -12.2f), new("pp_yarn1", -17.7f, 16.1f), new("pp_yarn1", 1.5f, 24.2f), new("pp_yarn1", 21f, 23.2f), new("pp_yarn1", -3f, -28.6f), new("pp_yarn1", -3.6f, -4.5f),
            new("pp_yarn2", -28.3f, -9.3f), new("pp_yarn2", -20.2f, -16.4f), new("pp_yarn2", -11f, 18.8f), new("pp_yarn2", 8.2f, 26f), new("pp_yarn2", -32.6f, 1.4f), new("pp_yarn2", -11.8f, -25.4f), new("pp_yarn2", -13.4f, -4.5f),
            // to sit, to sell, to play
            new("pp_bench", -26.8f, -8.3f), new("pp_bench", -18.4f, -8.3f), new("pp_bench", -7.4f, 19.2f), new("pp_bench", 6f, 24.8f), new("pp_bench", -10f, -21.8f), new("pt_stall1", 15.6f, 28.2f), new("pt_stall2", -27.6f, -9.6f), new("pt_stall0", 0.6f, -29.4f), new("pt_scratch", -29.6f, -7.6f), new("pt_scratch", -2.5f, 30.6f), new("pt_washing", -13.4f, 24.8f), new("pt_washing", -24.5f, -28.6f),
            new("pp_crates", -32.4f, -20.8f), new("pp_crates", -12.2f, -17.9f), new("pp_crates", 22f, 15.9f), new("pp_barrel", -32.5f, -19.4f), new("pp_barrel", -35f, -5f), new("pp_barrel", -11.1f, -18f), new("pp_wisteria", 12.4f, 24.2f),
            // trees
            new("pt_tree0", -29f, 5.4f), new("pt_tree0", -26.9f, 21f), new("pt_tree0", -1.4f, 33f), new("pt_tree0", 11.4f, 31.8f), new("pt_tree1", -12f, 34f), new("pt_tree1", 4.8f, 32.7f), new("pt_tree1", -19.6f, 29.2f), new("pt_tree1", -13f, -12.4f), new("pt_tree2", -33.4f, 8.2f), new("pt_tree2", 22.4f, 28.4f), new("pt_tree2", -14.6f, -14f), new("pt_tree3", -17.9f, 29.6f), new("pt_tree3", 8.4f, 32.6f), new("pt_tree4", -28.6f, 18.9f), new("pt_tree4", -20.2f, -22.7f),
            new("pt_willow", -6.7f, 17.4f), new("pt_willow", 9.6f, 24.6f), new("pt_willow", -13.8f, 8.2f), new("pt_birch", -2.8f, 28.8f), new("pt_birch", 3.6f, 30.6f), new("pt_birch", -31.6f, -12.6f), new("pt_pine0", -21.6f, 28.9f), new("pt_pine0", 13.9f, 31.2f), new("pt_pine0", -33.6f, -11.4f), new("pt_pine1", -19.4f, 30.6f), new("pt_pine1", 15.6f, 30.4f), new("pt_pine1", 22.6f, 27f), new("pt_fishtree", -20.6f, 27.3f), new("pt_fishtree", -33.6f, 4.3f), new("pt_fishtree", 10f, 29.6f),
            new("pt_clip0", -30.1f, 13.3f), new("pt_clip0", -15.8f, 20.4f), new("pt_clip0", -2.6f, 24f), new("pt_clip0", 10f, 28.2f), new("pt_clip0", -24.9f, -11f), new("pt_clip1", -9f, 25.8f), new("pt_clip1", 3.9f, 26.9f), new("pt_clip1", 21.6f, 22.4f), new("pt_clip1", -20f, -10.6f), new("pt_topcat", -33.6f, 0.6f), new("pt_topcat", -33.2f, 13.6f), new("pt_topcat", -17.1f, 2.3f), new("pt_topcat", 27.6f, 22.4f), new("pt_topfish", -12.2f, 16.4f), new("pt_topfish", -1.2f, 21.6f),
            // what grows low
            new("pp_catnip", -29.9f, -2.3f), new("pp_catnip", -24.6f, 21.2f), new("pp_catnip", -13.2f, -24.9f), new("pp_catnip", 8.8f, 28.8f), new("pp_catnip", 20.6f, 24.9f), new("pp_tansy", 20.8f, -28.4f), new("pp_tansy", -26.6f, 1.5f), new("pp_tansy", -18f, 1.2f), new("pt_box0", -27.4f, 1.8f), new("pt_box0", -12.2f, 19.6f), new("pt_box0", 2.2f, 26.6f), new("pt_box1", -17.6f, 2f), new("pt_box1", 8.7f, 28.8f), new("pt_box1", -32.4f, -2.8f), new("pt_box2", -22.6f, 17.4f), new("pt_box2", -3.6f, 24.8f), new("pt_box2", 26f, 23.9f),
            new("pp_hydra0", -26.6f, 9.1f), new("pp_hydra0", -31.8f, 14.9f), new("pp_hydra0", -7.8f, 23.9f), new("pp_hydra0", -9.8f, -23.6f), new("pp_hydra0", -20.2f, -21.9f), new("pp_hydra1", -18.8f, 9f), new("pp_hydra1", -16.2f, 17.3f), new("pp_hydra1", -1.6f, 26.4f), new("pp_hydra1", -5.4f, -25.4f), new("pp_hydra1", 11.4f, 28.4f), new("pp_hydra2", -33.8f, 7f), new("pp_hydra2", -18.4f, 18.2f), new("pp_hydra2", 4.9f, 28.4f), new("pp_hydra2", -14.8f, -20.9f), new("pp_hydra2", -26.4f, -20.9f),
            new("pt_bush0", -34.3f, -8.9f), new("pt_bush0", -27.6f, 9.1f), new("pt_bush0", -10.4f, 16.9f), new("pt_bush0", 24.8f, 20.4f), new("pt_bush0", -22.8f, -24.4f), new("pt_bush0", -13f, -28.2f), new("pt_bush1", -34.2f, 3f), new("pt_bush1", -20.7f, 14.6f), new("pt_bush1", -2.7f, 22.6f), new("pt_bush1", 12.9f, 26f), new("pt_bush1", -7.4f, -31.2f), new("pt_bush1", -24.4f, -20.6f), new("pt_rock0", -35.2f, -11.2f), new("pt_rock0", 32.6f, 14.8f), new("pt_rock0", -10.9f, 10.8f), new("pt_rock0", 12.2f, -29.4f), new("pt_rock0", -32f, -15.2f), new("pt_rock1", -36f, 3.4f), new("pt_rock1", 24.9f, 26.9f), new("pt_rock1", -4f, -35.6f), new("pt_rock1", 18.4f, 22.5f),
            new("pt_fence", -29.6f, 21.8f), new("pt_fence", -27.5f, 21.8f), new("pt_fence", -6.6f, -24f), new("pt_fence", -17f, 32.2f), new("pt_fence", 5.2f, 31.2f),
            // the print of the paw
            new("pt_willow", 26f, -6.4f), new("pt_tree1", 11.7f, -7.2f), new("pt_tree1", 24.3f, -2.6f), new("pt_tree3", 16.4f, -9f), new("pt_birch", 21.8f, -9.2f), new("pt_birch", 5.3f, 2.4f), new("pt_tree1", 23.2f, .8f), new("pt_fishtree", 11.4f, 10.4f), new("pt_tree1", 26.9f, 9.6f), new("pt_tree4", 32.8f, 1.8f), new("pt_birch", 21.7f, 9.8f), new("pt_tree3", 16.6f, 10.2f), new("pt_tree0", 19.4f, 2.6f),
            new("pt_lolly0", 12.4f, -5.4f), new("pt_lolly1", 23.9f, -4.6f), new("pt_lolly2", 16.6f, 6.8f), new("pt_lolly0", 21.7f, 6.7f), new("pt_lolly1", 6.7f, -1.7f), new("pt_lolly2", 32.4f, .2f), new("pt_lolly0", 17.4f, -9.2f), new("pt_donut", 14.4f, -7f), new("pt_gums", 13.6f, -9.6f), new("pt_gums", 23.6f, -9.7f), new("pt_gums", 24.6f, 5.2f),
            new("pt_cane", 5f, .7f), new("pt_cane", 16.2f, -7.8f), new("pt_cane", 22f, -7.9f), new("pt_cane", 13.6f, 5.4f), new("pt_cane", 26.4f, 7f), new("pt_cane", 28.2f, -.9f), new("pp_bench", 22.9f, -8.4f), new("pt_scratch", 24.2f, 5.6f),
            new("pp_hydra0", 13.2f, -3.4f), new("pp_hydra1", 24.6f, -4.8f), new("pp_hydra2", 5.8f, 3.2f), new("pp_hydra1", 16f, 9.4f), new("pp_hydra0", 32.6f, -.4f), new("pt_bush0", 10.9f, -5.8f), new("pt_bush1", 27.2f, 7.6f), new("pt_clip0", 29.4f, -1.8f), new("pt_clip1", 21.8f, 6.4f),
            // the fish
            new("pw_stage", 13.9f, -18.7f), new("pw_balloons", 9f, -23.3f, 2.4f), new("pw_balloons", 18.4f, -24.2f, 2.2f), new("pw_parasol0", 10.8f, -25.2f), new("pw_parasol1", 17.2f, -25.3f), new("pw_board", 10.6f, -18.9f), new("pw_tunnel", 5f, -24.2f), new("pt_lolly0", 3.2f, -23.9f), new("pt_lolly2", 23.3f, -18.8f), new("pt_lolly1", 18f, -17.3f), new("pt_cane", 8.6f, -18.4f), new("pt_cane", 17.2f, -18.9f), new("pt_cane", 21.6f, -24.4f), new("pt_gums", 7.6f, -25f), new("pt_gums", 19.8f, -25.1f),
            new("pt_tree1", 1.1f, -18.2f), new("pt_tree3", 23.2f, -19.8f), new("pt_birch", .3f, -22.6f), new("pt_tree1", 14f, -16.6f), new("pt_bush1", 12f, -16.6f), new("pt_bush0", 16.6f, -16.6f), new("pp_hydra0", 2.4f, -18.6f), new("pp_hydra1", 22f, -17.6f), new("pp_hydra2", 20f, -16.9f), new("pp_bench", 14f, -25.6f), new("pt_topfish", 7.6f, -23.9f),
            // the wool
            new("pw_slide", 30.6f, -17.4f), new("pw_swing", 35.6f, -18.4f, 6f), new("pw_seesaw", 31f, -22f, 3f), new("pw_yarn", 38.1f, -17f), new("pt_tree1", 29.2f, -13.2f), new("pt_fishtree", 38f, -19.8f), new("pt_tree0", 38.2f, -13.9f), new("pt_lolly0", 30.2f, -15.4f), new("pt_lolly1", 37.6f, -20.9f), new("pt_topcat", 27.7f, -17.9f), new("pp_bench", 33.3f, -22.9f), new("pp_hydra0", 27.7f, -16f), new("pt_bush1", 35.6f, -22.4f), new("pt_cane", 32.2f, -15.6f), new("pt_cane", 35.6f, -15.6f),
            // flat in the lawn
            new("pw_sandbox", 35.7f, -20.7f), new("pw_picnic", 6.9f, -17.9f), new("pt_flatbloom0", 2.6f, -23.2f), new("pt_flatbloom1", 19.2f, -17.6f), new("pt_flatbloom2", 9.8f, -25.2f), new("pt_flatbloom0", 30f, -23f), new("pt_flatbloom1", 28f, -18.8f), new("pt_flatbloom2", 32.4f, -18.4f), new("pt_flatfern", 38.2f, -18.4f), new("pt_flatpaw", 6.9f, -17.6f),
            new("pt_flatpaw", -14.9f, 27.9f), new("pt_flatpaw", 14.8f, -8.2f), new("pt_flatbloom0", 25.4f, -8.6f), new("pt_flatbloom1", 17.2f, -6f), new("pt_flatbloom2", 21.4f, -5.7f), new("pt_flatbloom0", 7.2f, -1.6f), new("pt_flatbloom1", 24.4f, 5.4f), new("pt_flatbloom2", 14f, 5.4f), new("pt_flatbloom1", 31.4f, -1.5f), new("pt_flatfern", 22f, -8f), new("pt_flatmoon", 27.6f, -5.2f), new("pt_flatmoon", -20.8f, 14.2f), new("pt_flatmoon", -7.4f, 33.6f), new("pt_flatbloom0", -30.2f, 8.2f), new("pt_flatbloom0", -24.4f, -9.9f), new("pt_flatbloom0", -1f, 29.6f), new("pt_flatbloom0", -9.4f, 17.2f), new("pt_flatbloom0", 13.4f, 33f), new("pt_flatbloom0", -16.2f, -9.6f), new("pt_flatbloom0", -19.4f, 20.9f), new("pt_flatbloom1", -33.8f, -1.4f), new("pt_flatbloom1", -28f, 13.6f), new("pt_flatbloom1", 1.8f, 31.8f), new("pt_flatbloom1", -4.2f, 20.3f), new("pt_flatbloom1", 19f, 24f), new("pt_flatbloom1", -12.6f, -15.9f), new("pt_flatbloom1", -2f, -26.8f), new("pt_flatbloom2", -27.8f, 7.6f), new("pt_flatbloom2", -19f, 12.9f), new("pt_flatbloom2", -4.6f, 33.6f), new("pt_flatbloom2", 6.2f, 31.6f), new("pt_flatbloom2", -31.8f, 10f), new("pt_flatbloom2", -15.6f, -31.8f), new("pt_flatbloom2", -9.4f, -29.6f), new("pt_flatfern", -33.4f, 5.6f), new("pt_flatfern", -25.8f, 19.8f), new("pt_flatfern", -9.8f, 30.6f), new("pt_flatfern", -3.8f, -31.9f), new("pt_flatfern", 16.6f, 30.8f), new("pt_flatfern", -34.4f, -6.4f),
        };

        /// <summary>What floats on the bay and on the sea round the island.</summary>
        public static readonly PearlThing[] Afloat =
        {
            new("pt_ship", -3.4f, 6.4f, .9f), new("pt_dinghy0", -5.8f, 13f, .8f), new("pt_dinghy1", 19.8f, -13.4f, .9f), new("pt_dinghy2", 22.4f, 14.6f, .8f), new("pt_dinghy1", -39.4f, 13.6f, .8f), new("pt_dinghy0", 5f, 40.4f, .9f),
            new("pt_buoy", 36.4f, -6.4f), new("pt_buoy", 41.4f, -11f), new("pt_buoy", -41.4f, -9f), new("pt_buoy", 12f, 40.6f),
            new("pt_float", -8f, -1.6f), new("pt_float", -6.6f, -11.4f), new("pt_float", -.4f, .4f), new("pt_float", 1.2f, 10.6f), new("pt_float", 6.6f, -13.4f), new("pt_float", -4.2f, -21.8f), new("pt_float", 14f, -28.2f), new("pt_float", 15.6f, -13.6f), new("pt_float", 31f, -9.4f), new("pt_float", 24.8f, -16f), new("pt_float", 6f, -27.4f), new("pt_float", 25f, -24.6f), new("pt_float", 34.8f, 6.8f), new("pt_float", 19f, 13.8f), new("pt_float", 9.6f, 17.4f), new("pt_float", -9.4f, 8.6f), new("pt_float", -10.6f, -14f), new("pt_float", 10.4f, 5f), new("pt_float", 8f, -6f),
        };

        /// <summary>The moon has its place in the bay, between the pier and the tail of the fish.</summary>
        public static readonly Vector2 MoonOnWater = new(-4.6f, -14.2f);

        /// <summary>Strings of fish lanterns: where the line begins, where it ends, and how many hang on it.</summary>
        public static readonly (Vector2 From, Vector2 To, int Fish)[] Strings =
        {
            (new(-27.9f, 3.4f), new(-25.6f, 6.6f), 2), (new(-19.6f, 6.6f), new(-17.3f, 3.4f), 2), (new(-13f, -1.4f), new(-8.2f, -1.4f), 4), (new(-8.2f, -1.4f), new(-3.2f, -1.4f), 4), (new(-3.2f, -1.4f), new(.4f, -.8f), 3),
            (new(-24.1f, 17.3f), new(-17.3f, 19.2f), 5), (new(-17.3f, 19.2f), new(-10.6f, 21.9f), 5), (new(-10.6f, 21.9f), new(-4.5f, 24.7f), 5), (new(-4.5f, 24.7f), new(1.9f, 27.3f), 5), (new(1.9f, 27.3f), new(8.6f, 29.1f), 5), (new(8.6f, 29.1f), new(15.4f, 29f), 5), (new(15.4f, 29f), new(21.4f, 26.3f), 5),
            (new(-11.4f, -22.3f), new(-6.8f, -24.2f), 4), (new(-6.8f, -24.2f), new(-1.6f, -26.1f), 4), (new(-24.4f, -10.5f), new(-20f, -13.3f), 3),
            (new(9.2f, -21.4f), new(13.9f, -19.6f), 4), (new(13.9f, -19.6f), new(18.6f, -21.4f), 4),
        };

        /// <summary>Stones in the shape of a paw, from the pier to the kitchen. Each lights up for whoever steps on it.</summary>
        public static readonly Vector2[] Paws = Path(1.25f, new(-3f, -6.2f), new(-15f, -6.2f), new(-19f, -6.6f), new(-22.4f, -9.4f), new(-22.7f, -13.5f), new(-21.8f, -18.6f), new(-19.4f, -19.5f));

        private static Vector2[] Path(float step, params Vector2[] through)
        {
            var all = new List<Vector2>();
            float left = 0f;
            for (int i = 1; i < through.Length; i++)
            {
                Vector2 way = through[i] - through[i - 1], side = new Vector2(-way.y, way.x).normalized * .28f;
                for (; left <= way.magnitude; left += step) all.Add(through[i - 1] + way.normalized * left + (all.Count % 2 == 0 ? side : -side));
                left -= way.magnitude;
            }
            return all.ToArray();
        }

        // ---- where feet can go --------------------------------------------------------------------------------------------------------

        private static float Tube(Vector2 at, Vector2 a, Vector2 b, float half)
        {
            Vector2 way = b - a;
            float t = way.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(at - a, way) / way.sqrMagnitude) : 0f;
            return half - (at - a - way * t).magnitude;
        }

        private static float Along(Vector2 at, float[][] ways)
        {
            float most = -99f;
            foreach (var way in ways) for (int i = 1; i + 3 < way.Length; i += 2) most = Mathf.Max(most, Tube(at, new Vector2(way[i], way[i + 1]), new Vector2(way[i + 2], way[i + 3]), way[0]));
            return most;
        }

        private static float Boards(Vector2 at, float give = 0f)
        {
            float most = -99f;
            for (int i = 0; i < Decks.Length; i++)
            {
                var one = Decks[i];
                most = Mathf.Max(most, Tube(at, new Vector2(one[0], one[1]), new Vector2(one[2], one[3]), one[4] + (i < Piers ? 0f : give)));
            }
            return most;
        }

        private static float Moon(Vector2 at) => Mathf.Min(Outer - at.magnitude, (at - Bay).magnitude - Inner);

        private static float Print(Vector2 at)
        {
            float most = -99f;
            foreach (var one in Isles) most = Mathf.Max(most, one[2] - (at - new Vector2(one[0], one[1])).magnitude);
            return most;
        }

        /// <summary>How far it is to the water over land alone; below 0 one stands in it.</summary>
        public static float Shore(Vector2 at) => Mathf.Min(Mathf.Max(Moon(at), Print(at)), -Along(at, Brook));

        /// <summary>How far it is to the water; below 0 one stands in it.</summary>
        public static float Dry(Vector2 at) => Mathf.Max(Shore(at), Boards(at));

        /// <summary>
        /// How far it is to where feet have to stop: the water, or the rail of a bridge. The bridges are no wider than they are painted, but whoever crosses
        /// them is half a unit round and walks in four directions only: so their rails give way a little.
        /// </summary>
        public static float Room(Vector2 at) => Mathf.Max(Shore(at), Boards(at, Give));
        private const float Give = .4f;

        public static float RimAt(float x) => Rim[0] + Rim[1] * Mathf.Sin(Rim[2] * x + Rim[3]) + Rim[4] * Mathf.Sin(Rim[5] * x);

        /// <summary>How far it is to the wall of the terrace; below 0 one stands in it. Its steps are free.</summary>
        public static float Wall(Vector2 at)
        {
            if (at.x > WallEnds) return 99f;
            float far = Mathf.Abs(at.y - RimAt(at.x) + WallHeight * .5f) - WallHeight * .5f;
            foreach (var one in Flights) far = Mathf.Max(far, one[1] * .5f - .25f - Mathf.Abs(at.x - one[0]));
            return far;
        }

        public static PawUnder Under(Vector2 at)
        {
            if (Boards(at) > 0f) return PawUnder.Wood;
            Vector2 from = (at - Square) / SquareSize;
            if (from.sqrMagnitude < 1f || ((at - Plaza) / PlazaSize).sqrMagnitude < 1f || Along(at, Streets) > 0f || Mathf.Abs(Wall(at)) < 2f && Mathf.Abs(at.y - RimAt(at.x) + WallHeight * .5f) < WallHeight * .6f) return PawUnder.Stone;
            return Shore(at) < (Moon(at) > 0f ? Beach : Strand) || Along(at, Lanes) > 0f ? PawUnder.Sand : PawUnder.Grass;
        }

        public static readonly (string Name, Vector2 At)[] Places =
        {
            ("Fog Pier", Arrival), ("Sprat Exchange", Exchange), ("Net Loft", Loft), ("Kettle’s Galley", Kitchen), ("Tally House", Tally), ("Nine Bell Walk", new Vector2(9f, -32.6f)),
            ("Dry Lighthouse", Light), ("Kitten Stairs", Stairs), ("Upturned Boats", new Vector2(-10.6f, -27.8f)), ("Low Tide Steps", Steps), ("The Toe Beans", new Vector2(19f, -5.8f)),
            ("Whisker Wheel", Wheel), ("Tail-Up Plaza", Plaza), ("Merry-Meow-Round", Carousel), ("Yarn Ball Park", new Vector2(33f, -20f)),
        };
    }
}
