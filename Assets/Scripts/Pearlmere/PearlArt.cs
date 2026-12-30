using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>The city's own sheets: its people, houses, things and painted scenes. Everything in it is under water, so light runs over it.</summary>
    public static class PearlArt
    {
        public static readonly TownArt Sheets = new(() => PearlCity.Beat, (picture, _) => { if (Water) picture.sharedMaterial = Water; },
            ("mer_", "PixelArt/Merfolk"), ("h_", "PixelArt/PearlTown"), ("o_", "PixelArt/PearlTown"), ("pv_", "PixelArt/PearlScenes"), ("", "PixelArt/PearlThings"));
        private static Material water;

        /// <summary>The material of everything in the water: light runs over it, and it can lose its colours (PixelArt/PearlCity.shader).</summary>
        public static Material Water
        {
            get
            {
                if (water) return water;
                var shader = Resources.Load<Shader>("PixelArt/PearlCity");
                return shader && shader.isSupported ? water = new Material(shader) { name = "PearlCity" } : null;
            }
        }

        public static Sprite Get(string id) => Sheets.Get(id);
        public static Sprite[] Frames(string id) => Sheets.Frames(id);
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) => Sheets.Lamps(id);
        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order) => Sheets.Put(parent, name, sprite, at, order);
        public static SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f) => Sheets.Stand(parent, id, at, order, speed);
        public static void Forget() => Sheets.Forget();
    }
}
