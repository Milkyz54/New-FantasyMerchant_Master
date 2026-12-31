using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>The town's own sheets: its people, houses, boats and lanterns. It lies under the open sky, so snow and rain lie on its roofs and its trees sway.</summary>
    public static class PlumArt
    {
        public static readonly TownArt Sheets = new(() => PlumTown.Beat, Dress,
            ("hf_", "PixelArt/HollowFolk"), ("h_", "PixelArt/HollowTown"), ("c_glow", "PixelArt/HollowGlow"), ("c_", "PixelArt/HollowFalls"), ("g_", "PixelArt/HollowFalls"), ("m_", "PixelArt/HollowMeadow"), ("", "PixelArt/HollowThings"));

        public static Sprite Get(string id) => Sheets.Get(id);
        public static Sprite[] Frames(string id) => Sheets.Frames(id);
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) => Sheets.Lamps(id);
        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order) => Sheets.Put(parent, name, sprite, at, order);
        public static SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f) => Sheets.Stand(parent, id, at, order, speed);
        public static void Forget() => Sheets.Forget();

        /// <summary>By what name the weather knows a thing of this town, or null for what it leaves alone: people, water, boats and whatever flies.</summary>
        public static string Weathered(string id) => id.Length < 3 ? null : id[..2] switch
        {
            "h_" or "g_" => id,
            "p_" when id.StartsWith("p_willow", System.StringComparison.Ordinal) => "willow",
            "p_" when id.StartsWith("p_plum", System.StringComparison.Ordinal) => "tree",
            "p_" when id.StartsWith("p_bush", System.StringComparison.Ordinal) || id.StartsWith("p_bamboo", System.StringComparison.Ordinal) => "bush",
            "p_" when id.StartsWith("p_pine", System.StringComparison.Ordinal) => "pine",
            "p_" => id,
            "m_" => "tallgrass",
            _ => null,
        };

        private static void Dress(SpriteRenderer picture, string id)
        {
            if (Weathered(id) is { } known) WorldWeather.Touch(picture, known);
        }
    }
}
