using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// Where everything stands in Plumhollow, the town at the foot of five stone governors. Units; Farlight Square is (0, -9). A river runs in a ring round
    /// the market and never leaves, and the road in the east leads back into the west. The painter of the ground (Doc/Dev/PixelArt/hollow_ground.py) reads
    /// the houses, the streets, the water and the places from this file, so what is painted and what stands on it are the same.
    /// </summary>
    public static class PlumMap
    {
        public static readonly Rect Painted = new(-48f, -36f, 96f, 67f);
        /// <summary>East of the town the ground goes on for so many units, and there is nothing on it but mist, and the lanterns that were added to the road,
        /// one every night. Once the road is open its own piece of ground lies over the mist.</summary>
        public const float Beyond = 16f;
        public static readonly Vector2[] Lost =
        {
            new(48.5f, -6.1f), new(51f, -5.95f), new(53.3f, -5.8f), new(55.4f, -5.6f), new(57.3f, -5.4f), new(59f, -5.15f), new(60.5f, -4.9f), new(61.8f, -4.6f), new(62.9f, -4.3f),
        };
        public static readonly Rect Road = new(44f, -20f, 20f, 26f);

        /// <summary>What the small map shows, a scroll with silk at both ends: a little more than the ground, and the feet of the governors above it.</summary>
        public static readonly Rect Drawn = new(-57f, -36f, 114f, 72.5f);

        /// <summary>The streets and, far above them, the rooms behind the doors.</summary>
        public static Bounds PlayArea
        {
            get
            {
                var all = new Bounds();
                all.SetMinMax(new Vector3(-64f, Painted.yMin, -1f), new Vector3(64f, 200f, 1f));
                return all;
            }
        }

        /// <summary>The river: the middle of its ring, half its size, how round its corners are, and half its breadth.</summary>
        public static readonly Vector2 River = new(0f, -7.625f), RiverHalf = new(33f, 18.625f);
        public const float RiverCorner = 9f, RiverBreadth = 2.25f;
        /// <summary>The lake with the teahouse: a wide corner of the river.</summary>
        public static readonly Vector2 Lake = new(25.2f, -19.8f), LakeHalf = new(8.2f, 6f);
        public const float LakeCorner = 4.4f;

        public static readonly Vector2 Square = new(0f, -9f), SquareHalf = new(8.4f, 5.2f), Landing = new(0f, -32.4f), SouthBridge = new(0f, -26.25f), GrandBridge = new(0f, 11f), Last = new(44.4f, -6.2f), LookOut = new(0f, 14.6f),
            Garden = new(-18.8f, 27f), Pagoda = new(-42.2f, 17.4f), WestGate = new(-46.4f, -8f), Court = new(0f, 16f), CourtHalf = new(13.2f, 3f);
        /// <summary>Where Nightpaw sits and waits; the wagon stands behind the cat.</summary>
        public static readonly Vector2 Wagon = new(5f, -31.1f);
        public static readonly PearlThing[] Waiting = { new("n_cat", 5f, -31.1f), new("n_wagon", 8.9f, -30.9f) };
        /// <summary>Boats that lie where they are: the governor's barge, and the one that brings Madam Cha her water.</summary>
        public static readonly PearlThing[] Moored = { new("b_barge", -9.6f, 11.7f), new("b_tea_long", 18.5f, -16.6f) };

        /// <summary>Half as wide as the ways over the two bridges on the axis.</summary>
        public const float SouthWay = 2.5f, GrandWay = 2.9f;

        /// <summary>Where the cliff begins, and the red gallery under the faces of the governors.</summary>
        public const float CliffFoot = 30f;
        public static readonly Rect Gallery = new(-39f, 31.5f, 78f, 1.7f);
        /// <summary>The stairs up to the gallery: x of their middles, half their width.</summary>
        public const float StairX = 13.1f, StairHalf = .8f;
        /// <summary>The middle of each of the five faces, from the first governor to the present one.</summary>
        public static readonly float[] Faces = { -32.5f, -16.25f, 0f, 16.25f, 32.5f };
        public const float FaceY = 44.6f;

        public static readonly PearlThing[] Houses =
        {
            new("h_paifang", 0f, -23.6f),
            new("h_theatre", -21.6f, -20.6f),
            new("h_river1", -11.2f, -25.1f),
            new("h_river2", 11.6f, -25.1f),
            new("h_cha", 25.4f, -21.4f),
            new("h_yushan", -42f, -22.6f),
            new("h_dou", -43.3f, -5.2f),
            new("h_bao", -20.4f, -4.5f),
            new("h_hua", -9.8f, -4.5f),
            new("h_lian", 9.8f, -4.5f),
            new("h_gu", 20f, -4.5f),
            new("h_bridge2", -33f, -6.8f),
            new("h_bridge", 33f, -6.8f),
            new("h_mansion", 0f, 18.6f),
            new("h_river6", -18.4f, 12.2f),
            new("h_river3", 18.4f, 12.2f),
            new("h_river4", 30.4f, 10.4f),
            new("h_river5", -30.4f, 10.4f),
            new("h_records", 18.8f, 24.2f),
            new("h_moonwall", -18.8f, 24.2f),
            new("h_pagoda", -42.2f, 18.4f),
            new("h_home1", 31.6f, 25.2f),
            new("h_home2", 39.6f, 20.4f),
            new("h_home4", 44.6f, 25.6f),
            new("h_home3", -32.4f, 25.2f),
            new("h_fruit", -9.4f, -31.4f),
            new("h_dumpling", -15f, -31.4f),
            new("h_kite", 14.8f, -31.4f),
            new("h_mask", 20.3f, -31.4f),
        };

        /// <summary>What stands in the streets and beside them. Written by Doc/Dev/PixelArt/hollow_lay.py.</summary>
        public static readonly PearlThing[] Laid =
        {
            new("p_farlight", 0f, -9.6f), new("p_drum", -9.9f, -12.6f), new("p_bell", 10f, -12.6f), new("p_notice", -7.8f, -15f), new("p_lion0", -3.5f, -3.2f), new("p_lion1", 3.5f, -3.2f),
            new("p_chess", 9.6f, -15.2f), new("p_table", -12.6f, -13.7f), new("p_parasols", -13.6f, -11.6f), new("p_silks", 12.6f, -13.6f), new("p_jars", 24.6f, -11.8f), new("p_trays", 20.6f, -11.8f),
            new("p_rock1", 29f, -12.6f), new("p_sacks", -18.4f, -11.5f), new("p_crates", -24.2f, -11.8f), new("p_rock3", 17.8f, -15.4f), new("p_stove", -15f, -14.4f), new("p_jars", -5.2f, 5.6f),
            new("p_bench", -9.4f, 6.2f), new("p_bench", 9.4f, 6.2f), new("p_bench", -20f, 6.2f), new("p_bench", 20f, 6.2f), new("p_crates", -19f, -31.3f), new("p_sacks", 17.4f, -31.2f),
            new("p_mooring", -3.9f, -29.2f), new("p_mooring", 3.9f, -29.2f), new("p_mooring", -20.6f, -29.4f), new("p_mooring", 20.6f, -29.4f), new("p_bench", -22.6f, -31f), new("p_bench", 22.6f, -31f),
            new("p_carp", -7f, -29.6f, 5f), new("p_carp", 12.4f, -29.7f, 5f), new("p_lion0", -3.8f, 8.35f), new("p_lion1", 3.8f, 8.35f), new("p_brazier", -6.6f, 14.6f, 7f), new("p_brazier", 6.6f, 14.6f, 7f),
            new("p_plum1", -10.2f, 15f), new("p_plum1", 10.2f, 15f), new("p_plum0", -16.6f, 26.4f), new("p_rock0", -21.4f, 27.6f), new("p_rock2", -18.6f, 28.8f), new("p_bench", -20.4f, 25.4f),
            new("p_stonelamp", -15.2f, 25.2f), new("p_bamboo0", -23.4f, 26.2f), new("p_bamboo0", -14.6f, 29.2f), new("p_pine1", -23f, 29.4f), new("p_bamboo0", 14.9f, 26.6f), new("p_bamboo1", 23.2f, 26.2f),
            new("p_table", 21.4f, 21.2f), new("p_rock1", 15.4f, 20.8f), new("p_pine0", 19.6f, 29.2f), new("p_lamp", 39.4f, -6.1f), new("p_lamp", 41.9f, -6.1f), new("p_last", 44.4f, -6.2f),
            new("p_stonelamp", 39.4f, -10.2f), new("p_stonelamp", 42.8f, -10.2f), new("p_trays", -39.6f, -16f), new("p_jars", -39.6f, -24.6f), new("p_mooring", -35.9f, -18.4f), new("p_rock1", 31.2f, -15f),
            new("p_pine1", 31.4f, -12.7f), new("p_willow", 40.6f, 3.4f, 2f), new("p_willow", 40.6f, -15.4f, 2f), new("p_willow", -26.4f, -29.6f, 2f), new("p_willow", 27.2f, -29.6f, 2f), new("p_willow", -40.4f, 12.6f, 2f),
            new("p_willow", 29.2f, 5.6f, 2f), new("p_plum1", 23.6f, -33.9f), new("p_plum1", -23.4f, -33.9f), new("p_plum1", -10f, -16.2f), new("p_plum1", 14.4f, -16.4f), new("p_plum0", 42.6f, 8.4f),
            new("p_plum1", -46f, -26.4f), new("p_carp", -47f, -2.2f, 5f), new("p_lamp2", -4.4f, -30.6f), new("p_lamp2", 12.1f, -30.9f), new("p_teafront0", 16.9f, -20.7f), new("p_teafront1", 18.8f, -23.5f),
            new("p_ting", -20.4f, 18.4f), new("p_ting", 42.2f, 13.4f), new("p_pine1", -15.4f, 18.9f), new("p_rock1", -23.6f, 18.8f), new("p_stonelamp", -16.6f, 17.9f), new("p_pine0", -9.4f, 25.2f),
            new("p_pine0", 9.6f, 25.5f), new("p_pine1", -6f, 27.9f), new("p_pine1", 6.4f, 28.1f), new("p_bamboo0", -11.6f, 26.8f), new("p_bamboo0", 11.6f, 27.1f), new("p_rock2", -8.4f, 28.9f),
            new("p_rock0", 9.2f, 28.8f), new("p_bamboo1", -3.6f, 28.9f), new("p_bamboo1", 3.8f, 28.9f), new("p_pine1", 22.4f, 18.5f), new("p_stonelamp", 14.8f, 18.2f), new("p_bamboo0", 23.4f, 20.6f),
            new("p_trays", 18.4f, 20.3f), new("p_pine1", -29.4f, 19.4f), new("p_rock3", -27.6f, 18.8f), new("p_bamboo0", -32f, 18.6f), new("p_stonelamp", -27f, 14.2f), new("p_pine1", 28.4f, 19.7f),
            new("p_bamboo0", 26.8f, 18.3f), new("p_rock2", 32.2f, 19.1f), new("p_pine0", -46.2f, 23.4f), new("p_pine1", -37.4f, 26.8f), new("p_rock0", -46.8f, 13.2f), new("p_pine0", 45.6f, 18.4f),
            new("p_stonelamp", 39.8f, 11.4f), new("p_rock1", 46.4f, 13.6f), new("p_plum2", -4.4f, -1.2f), new("p_plum2", -4.4f, 2.8f), new("p_plum2", 4.4f, -1.2f), new("p_plum2", 4.4f, 2.8f),
            new("p_stonelamp", -3.4f, 0.8f), new("p_stonelamp", -3.4f, 4.8f), new("p_stonelamp", 3.4f, 0.8f), new("p_stonelamp", 3.4f, 4.8f), new("p_lamp2", -7.6f, -12.4f), new("p_lamp2", -25.2f, -10.8f),
            new("p_lamp2", -11.9f, 13.9f), new("p_lamp2", -8.6f, 13.9f), new("p_lamp2", 7.6f, -12.4f), new("p_lamp2", 25.2f, -10.8f), new("p_lamp2", 11.9f, 13.9f), new("p_lamp2", 8.6f, 13.9f),
            new("p_lamp", -6.4f, 8.3f), new("p_lamp", -12f, 8.3f), new("p_lamp", -18f, 8.3f), new("p_lamp", -24f, 8.3f), new("p_lamp", 6.4f, 8.3f), new("p_lamp", 12f, 8.3f),
            new("p_lamp", 18f, 8.3f), new("p_lamp", 24f, 8.3f), new("p_string236", -16f, -10.7f), new("p_string236", 16f, -10.7f), new("p_lamp", -34.9f, 15.4f), new("p_lamp", 33.8f, 16f),
            new("p_lamp", -16f, 21.2f), new("p_lamp", 16.4f, 21.2f), new("p_lamp", -28f, 21.2f), new("p_lamp", 28f, 21.2f), new("p_lamp", -39.4f, -10.2f), new("p_lamp", -42.6f, -10.2f),
            new("p_lamp", -24.8f, -30.8f), new("p_lamp", 24.8f, -30.8f), new("p_lamp", -33.4f, -29.6f), new("p_lamp", 33.4f, -29.6f), new("p_lamp", 38.9f, -20.4f), new("p_lamp", 38.9f, 8.6f),
            new("p_lamp", -29.6f, -14f), new("p_lamp", -29.6f, -19f), new("p_lamp", 17.3f, -12.2f), new("p_lamp", 17.3f, -17.6f), new("p_rail", -6.5f, 8.66f), new("p_rail", -10.7f, 8.66f),
            new("p_rail", -14.9f, 8.66f), new("p_rail", -19.1f, 8.66f), new("p_rail", -23.3f, 8.66f), new("p_rail", 6.5f, 8.66f), new("p_rail", 10.7f, 8.66f), new("p_rail", 14.9f, 8.66f),
            new("p_rail", 19.1f, 8.66f), new("p_rail", 23.3f, 8.66f), new("p_rail", -5.4f, 13.35f), new("p_rail", -9.6f, 13.35f), new("p_rail", 5.4f, 13.35f), new("p_rail", 9.6f, 13.35f),
            new("p_rail", -17.1f, -24.05f), new("p_rail", -21.3f, -24.05f), new("p_rail", -25.5f, -24.05f), new("p_railred", -1.96f, 31.5f), new("p_railred", -5.88f, 31.5f), new("p_railred", -9.8f, 31.5f),
            new("p_railred", -16.4f, 31.5f), new("p_railred", -20.5f, 31.5f), new("p_railred", -24.6f, 31.5f), new("p_railred", -28.7f, 31.5f), new("p_railred", -32.8f, 31.5f), new("p_railred", -36.9f, 31.5f),
            new("p_railred", 1.96f, 31.5f), new("p_railred", 5.88f, 31.5f), new("p_railred", 9.8f, 31.5f), new("p_railred", 16.4f, 31.5f), new("p_railred", 20.5f, 31.5f), new("p_railred", 24.6f, 31.5f),
            new("p_railred", 28.7f, 31.5f), new("p_railred", 32.8f, 31.5f), new("p_railred", 36.9f, 31.5f), new("p_brazier", -37.2f, 33f, 7f), new("p_brazier", -27.8f, 33f, 7f), new("p_brazier", -20.95f, 33f, 7f),
            new("p_brazier", -11.55f, 33f, 7f), new("p_brazier", -4.7f, 33f, 7f), new("p_brazier", 4.7f, 33f, 7f), new("p_brazier", 11.55f, 33f, 7f), new("p_brazier", 20.95f, 33f, 7f), new("p_brazier", 27.8f, 33f, 7f),
            new("p_brazier", 37.2f, 33f, 7f), new("p_pine0", 39.7f, 28.4f), new("p_bamboo1", 46.5f, -12f), new("p_bamboo0", 44.5f, -32.9f), new("p_bamboo0", -26.4f, 26.2f), new("p_bamboo1", 47f, 11f),
            new("p_bamboo1", -37.4f, -27.9f), new("p_bamboo0", 46.6f, -22.3f), new("p_bamboo1", -37.5f, 20.1f), new("p_bamboo0", 45.7f, -19.7f), new("p_bamboo0", 39.1f, -32.7f), new("p_bamboo0", 45.7f, -15.8f),
            new("p_bamboo0", 35.3f, 8.6f), new("p_bamboo0", -33.9f, -34.2f), new("p_bamboo0", -39.1f, -35.1f), new("p_bamboo0", 23.2f, 15.3f), new("p_bamboo0", -46.4f, -30.4f), new("p_bamboo1", 43f, 5.7f),
            new("p_bamboo1", 31f, -28.2f), new("p_bamboo1", -33.1f, -31.8f), new("p_bamboo0", -42.4f, -28.4f), new("p_bamboo0", 40.2f, -2.2f), new("p_bamboo1", 41.6f, -24f), new("p_bamboo0", -46.7f, -33.2f),
            new("p_pine1", 35f, -35.2f), new("p_pine1", 43.8f, -28.4f), new("p_pine1", -34.8f, 9.4f), new("p_pine1", 45.1f, 0.2f), new("p_pine0", 38.7f, -28f), new("p_pine1", 34.1f, -24.8f),
            new("p_rock1", -30.6f, -28f), new("p_rock2", -40.3f, -31.5f), new("p_rock3", 45.3f, -26.1f), new("p_rock2", 33.1f, -32.9f), new("p_rock1", 36.4f, 27.5f), new("p_rock2", -42f, -25.9f),
            new("p_rock1", 26.8f, 25f), new("p_rock2", 46f, -30.1f), new("p_rock1", 43.9f, 16.5f), new("p_rock1", -11f, -35.5f), new("p_rock1", -43.1f, -32.4f), new("p_rock3", -46.9f, -18f),
            new("p_bush2", -41.9f, -29.9f), new("p_bush2", 46.9f, 1.2f), new("p_bush2", 46.9f, 6.3f), new("p_bush0", 45.1f, -12.8f), new("p_bush0", -40.3f, -33.3f), new("p_bush0", -35.3f, 6.1f),
            new("p_bush2", -32.5f, -26f), new("p_bush2", -26.8f, -34.9f), new("p_bush0", -45.1f, 15.1f), new("p_bush2", 36.8f, -32f), new("p_bush2", 45.1f, 9.1f), new("p_bush1", 43.5f, 7f),
            new("p_bush0", -24.7f, -34.9f), new("p_bush1", 39.7f, 5.4f), new("p_bush2", 32.7f, -35.3f), new("p_bush2", -41.2f, 0.9f), new("p_bush1", 37.7f, -29.9f), new("p_bush1", -38.8f, 15.4f),
            new("p_bush0", -38.6f, -32.9f), new("p_bush1", -18.3f, -35.4f), new("p_bush0", -35.3f, 23.7f), new("p_bush1", 43.8f, -16.5f), new("p_bush0", -43.9f, -34.6f), new("p_bush2", 40.7f, -0.6f),
            new("p_bush1", 47.1f, 0.1f), new("p_bush0", 43.7f, -24.9f), new("p_bush1", -33.2f, 10.1f), new("p_bush0", 42.6f, 2.9f), new("p_bush2", -24f, -29.6f), new("p_bush1", 35.8f, -33.2f),
            new("p_bush2", 39.4f, -23.4f), new("p_bush1", -19.6f, -34.8f), new("p_bush0", -0.6f, 28.8f), new("p_bush0", 35.9f, -11.7f), new("p_bush1", 45.2f, 21.2f), new("p_bush0", 1.4f, 29.3f),
            new("p_bush2", 39.2f, -21.9f), new("p_bush1", 40.7f, 10.2f), new("p_bush1", 41.4f, 1.6f), new("p_bush1", -38.6f, -26.7f), new("p_bush1", 30.2f, -29.7f), new("p_bush0", -22.8f, 14f),
            new("p_bush0", 35.3f, 19.9f), new("p_bush0", 40.1f, -18.8f), new("p_bush2", -35f, 21f), new("p_bush0", 42.5f, -1.3f), new("p_bush0", -42.7f, 1.8f), new("p_bush2", 37.6f, -33.6f),
            new("p_bush0", -35.8f, 11.7f), new("p_bush1", -39.2f, 0.7f), new("p_bush2", 46.8f, 3.8f), new("p_bush1", 44.1f, -23.6f), new("p_bush2", 23.8f, -29.6f), new("p_bush0", 40.3f, 17.1f),
            new("p_bush2", 35.5f, 5.6f), new("p_bush1", 43f, -20.4f), new("p_bush2", 40.2f, -17.3f), new("p_bush0", 45.4f, -24.7f), new("p_bush0", -15.6f, 2.1f), new("p_bush0", 14.1f, 1.5f),
            new("p_bush0", -9f, 0.8f), new("p_bush0", 8.8f, 4.2f), new("p_bush2", 29.7f, 0.1f), new("p_bush0", 6.4f, -23.3f), new("p_bush0", -6.9f, -23.2f), new("p_bush2", -25.1f, -15.3f),
            new("p_bush2", 7.1f, 2.5f), new("p_bush2", 20.5f, 3.9f), new("p_bush0", 15.7f, 2.7f), new("p_bush0", 5.3f, -15.1f), new("p_bush2", -23f, 1.6f), new("p_bush0", 19.7f, 1.6f),
            new("p_bush0", -4.8f, -17.9f), new("p_bush0", -25.2f, 4f), new("p_bush0", 13.4f, 0.5f), new("p_bush2", 17.4f, 3f), new("p_bush2", 6.3f, -16.8f), new("p_bush0", 15.8f, 0.8f),
        };

        /// <summary>What lies on the water: leaves without a flower, and flowers of paper with a light in them. Written by hollow_lay.py too.</summary>
        public static readonly PearlThing[] Afloat =
        {
            new("w_pads0", 20.6f, -17.4f), new("w_pads2", 29.6f, -17.8f), new("w_pads1", 22.8f, -15.4f), new("w_pads3", 19.4f, -24.6f), new("w_pads0", 31.4f, -20.6f), new("w_pads2", 27.4f, -15f),
            new("w_pads1", -31.4f, 4.2f), new("w_pads3", -32.6f, -20.6f), new("w_pads1", 31.4f, 1.6f), new("w_pads3", -27.6f, 11.2f), new("w_pads1", 22.4f, 11.4f), new("w_lotus0", 21.4f, -16.2f),
            new("w_lotus1", 28.6f, -16.6f), new("w_lotus2", 30.4f, -18.8f), new("w_lotus0", 25f, -14.6f), new("w_lotus1", 18.6f, -18.6f), new("w_lotus1", -31.8f, 5.2f), new("w_lotus0", 31.9f, 2.8f),
            new("w_lotus2", -12f, 11.8f), new("w_lotus1", 12.6f, 10.2f), new("w_lotus0", -22.6f, -26f), new("w_lotus2", 5.4f, -27.8f),
        };

        /// <summary>Where the sky shows over the rock: here the stars stand at night. Found by Doc/Dev/PixelArt/hollow_pack.py.</summary>
        public static readonly Vector2[] Stars =
        {
            new(33.29f, 62.33f), new(42.62f, 58.08f), new(12.00f, 63.67f), new(17.46f, 65.08f), new(15.04f, 63.46f), new(-11.79f, 64.54f), new(-13.62f, 64.38f), new(39.96f, 57.88f),
            new(-32.79f, 65.00f), new(39.17f, 62.79f), new(28.04f, 64.00f), new(24.54f, 63.75f), new(44.38f, 61.83f), new(47.58f, 63.46f), new(-38.92f, 59.25f), new(-18.46f, 59.79f),
            new(-33.42f, 60.92f), new(23.79f, 58.04f), new(17.96f, 59.42f), new(-33.58f, 63.12f), new(-3.04f, 61.38f), new(5.21f, 63.96f), new(-4.62f, 62.67f), new(9.54f, 61.29f),
            new(37.67f, 63.29f), new(-42.88f, 61.12f), new(25.71f, 64.83f), new(40.88f, 64.92f), new(18.58f, 63.00f), new(46.17f, 62.83f), new(-17.29f, 64.38f), new(-0.96f, 64.79f),
            new(26.29f, 62.25f), new(37.38f, 61.50f), new(-12.04f, 61.58f), new(34.42f, 62.62f), new(-19.08f, 60.25f), new(46.00f, 61.29f), new(-16.62f, 63.17f), new(10.62f, 63.29f),
            new(-46.21f, 59.83f), new(-40.88f, 62.54f), new(-27.88f, 61.33f), new(45.58f, 59.83f), new(-21.25f, 64.92f), new(-27.54f, 62.75f), new(42.29f, 59.83f), new(12.67f, 62.38f),
            new(-20.00f, 60.42f), new(-39.83f, 62.21f), new(-4.17f, 64.88f), new(-43.04f, 63.79f), new(-2.33f, 60.71f), new(-24.08f, 62.62f), new(-13.50f, 60.54f), new(32.83f, 64.54f),
            new(-41.00f, 60.75f), new(-13.71f, 59.00f), new(47.38f, 61.50f), new(-20.21f, 65.00f), new(23.21f, 59.50f), new(5.58f, 62.29f), new(-26.42f, 62.92f), new(43.50f, 58.79f),
            new(19.58f, 59.00f), new(-5.75f, 64.42f), new(21.75f, 61.38f), new(7.54f, 64.29f), new(9.04f, 63.67f), new(26.71f, 61.29f), new(28.04f, 60.00f), new(-9.42f, 65.12f),
            new(13.79f, 61.29f), new(-10.08f, 59.67f), new(37.75f, 60.25f), new(-8.88f, 60.83f), new(-38.75f, 64.04f), new(46.83f, 59.08f), new(-44.79f, 61.75f), new(13.92f, 58.46f),
            new(45.21f, 63.75f), new(-39.83f, 60.62f), new(14.58f, 62.12f), new(7.08f, 63.62f), new(24.67f, 58.58f), new(13.54f, 57.33f), new(-18.50f, 63.08f), new(-19.83f, 63.08f),
            new(-15.25f, 63.21f), new(-30.21f, 61.29f),
        };

        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>
        public static readonly float[][] Streets =
        {
            new[] { 0f, -24.2f, 0f, -13f, 2.7f },
            new[] { 0f, -5f, 0f, 8.7f, 2.7f },
            new[] { -7f, -8f, -31f, -8f, 2.2f },
            new[] { 7f, -8f, 31f, -8f, 2.2f },
            new[] { -28.4f, 7.3f, 28.4f, 7.3f, 1.25f },
            new[] { -27.4f, -8f, -27.4f, 7.3f, 1.1f },
            new[] { 27.4f, -8f, 27.4f, 7.3f, 1.1f },
            new[] { -28.4f, -8f, -28.4f, -22.2f, 1f },
            new[] { -28.4f, -22.3f, -15.9f, -22.3f, 1.4f },
            new[] { -15.9f, -9f, -15.9f, -22.3f, .8f },
            new[] { 16.1f, -9f, 16.1f, -20.6f, .85f },
            new[] { -30f, -32.6f, 30f, -32.6f, 1.5f },
            new[] { 0f, -32.4f, 0f, -28.4f, 3.4f },
            new[] { -35.4f, -8f, -47.4f, -8f, 1.7f },
            new[] { 35.4f, -8f, 66f, -8f, 1.7f },
            new[] { -37.4f, -8f, -37.4f, 12.4f, .75f },
            new[] { -37.4f, -8f, -36.3f, -13f, .75f },
            new[] { -36.3f, -13f, -36.3f, -24.4f, .75f },
            new[] { -36.3f, -24.4f, -30f, -32.6f, .9f },
            new[] { 37.4f, -8f, 37.4f, 12.4f, .8f },
            new[] { 37.4f, -8f, 37.4f, -24.4f, .75f },
            new[] { 37.4f, -24.4f, 30f, -32.6f, .9f },
            new[] { -37.4f, 12.4f, -42.2f, 16.2f, .8f },
            new[] { -37.4f, 12.4f, -32.4f, 22.6f, .8f },
            new[] { 37.4f, 12.4f, 31.6f, 22.8f, .8f },
            new[] { 35f, 16.4f, 39.6f, 18.8f, .8f },
            new[] { 39.6f, 18.8f, 44.6f, 24f, .7f },
            new[] { -13.1f, 14f, -13.1f, 29.8f, .85f },
            new[] { 13.1f, 14f, 13.1f, 29.8f, .85f },
            new[] { 13.1f, 22.4f, 31.6f, 22.8f, .85f },
            new[] { -13.1f, 22.4f, -32.4f, 22.8f, .85f },
        };

        /// <summary>The brooks that come down from the waterfalls: x and y of both ends and half the width.</summary>
        public static readonly float[][] Brooks =
        {
            new[] { -24.4f, 30f, -25.3f, 12.6f, .85f },
            new[] { 24.4f, 30f, 25.3f, 12.6f, .85f },
        };
        /// <summary>Under each fall a pool: its middle and half its size.</summary>
        public static readonly float[][] Pools =
        {
            new[] { -24.4f, 28.9f, 2.7f, 1.6f },
            new[] { 24.4f, 28.9f, 2.7f, 1.6f },
            new[] { -46f, 28.9f, 3f, 1.7f },
            new[] { 46f, 28.9f, 3f, 1.7f },
        };
        /// <summary>Planks and slabs over the water where one can walk: from x, y to x, y.</summary>
        public static readonly float[][] Decks =
        {
            new[] { 16.9f, -20.7f, 20.3f, -19.3f },
            new[] { 18.8f, -23.5f, 20.3f, -19.3f },
            new[] { 18.8f, -23.5f, 31.4f, -21.5f },
            new[] { -36.2f, -9.1f, -29.8f, -6.8f },
            new[] { 29.8f, -9.1f, 36.2f, -6.8f },
            new[] { -27f, 21.5f, -23.4f, 23.7f },
            new[] { 23.4f, 21.5f, 27f, 23.7f },
        };
        /// <summary>Beds of Grandpa Dou: rows and rows of green, and not one flower.</summary>
        public static readonly float[][] Beds =
        {
            new[] { -47.4f, -14.6f, -37.6f, -10.6f },
            new[] { -47.4f, 3.2f, -37.8f, 11f },
        };

        /// <summary>How far a point lies from the river's edge; below 0 in the water, whatever goes over it.</summary>
        public static float River_(Vector2 at) => Mathf.Abs(Rounded(at - River, RiverHalf, RiverCorner)) - RiverBreadth;

        private static float Rounded(Vector2 at, Vector2 half, float corner)
        {
            Vector2 q = new Vector2(Mathf.Abs(at.x), Mathf.Abs(at.y)) - half + Vector2.one * corner;
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - corner;
        }

        private static float Along(Vector2 at, float[] one)
        {
            Vector2 a = new(one[0], one[1]), way = new Vector2(one[2], one[3]) - a;
            return (at - a - way * Mathf.Clamp01(Vector2.Dot(at - a, way) / way.sqrMagnitude)).magnitude - one[4];
        }

        /// <summary>How far a point lies from the nearest water; below 0 in it.</summary>
        public static float WaterAt(Vector2 at)
        {
            float best = Mathf.Min(River_(at), Rounded(at - Lake, LakeHalf, LakeCorner));
            foreach (var one in Brooks) best = Mathf.Min(best, Along(at, one));
            foreach (var one in Pools) best = Mathf.Min(best, (new Vector2((at.x - one[0]) / one[2], (at.y - one[1]) / one[3]).magnitude - 1f) * one[3]);
            return best;
        }

        /// <summary>How deep a point lies within a bridge or a deck; below 0 beside them.</summary>
        public static float DeckAt(Vector2 at)
        {
            float best = Mathf.Max(Within(at, SouthBridge.x - SouthWay, SouthBridge.y - 3.2f, SouthBridge.x + SouthWay, SouthBridge.y + 3.2f), Within(at, GrandBridge.x - GrandWay, GrandBridge.y - 3.2f, GrandBridge.x + GrandWay, GrandBridge.y + 3.2f));
            foreach (var one in Decks) best = Mathf.Max(best, Within(at, one[0], one[1], one[2], one[3]));
            return best;
        }

        /// <summary>How deep a point lies within a box; below 0 outside it.</summary>
        public static float Within(Vector2 at, float x0, float y0, float x1, float y1) => Mathf.Min(Mathf.Min(at.x - x0, x1 - at.x), Mathf.Min(at.y - y0, y1 - at.y));

        /// <summary>How far a point lies from the edge of the nearest street; below 0 on it.</summary>
        public static float StreetAt(Vector2 at)
        {
            float best = Mathf.Min(((at - Square) / SquareHalf).magnitude - 1f, Mathf.Max(Mathf.Abs(at.x - Court.x) - CourtHalf.x, Mathf.Abs(at.y - Court.y) - CourtHalf.y));
            best *= best < 0f ? 1f : 3f;
            foreach (var one in Streets) best = Mathf.Min(best, Along(at, one));
            return best;
        }
    }
}
