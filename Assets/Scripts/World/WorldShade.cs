using System;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The long shadow a standing picture throws to the right. It is the picture's own outline laid over on the ground,
    /// so it needs no drawing of its own and always fits.
    /// </summary>
    public static class WorldShade
    {
        public const string ChildName = "Shade";
        public const int Order = WorldArt.Standing - 2; // the hero's back hair lies between the figure and its shadow
        private const float Lean = .5f;
        private const float Flatten = .4f;
        private static readonly Color Dark = new(.02f, .05f, .09f, .54f);

        // Water, walls, wall hangings, flying things and what already lies flat.
        private static readonly string[] None =
        {
            "falls", "cliff", "roller", "gull-", "d_wall", "d_boss", "d_stairs", "d_portal", "d_lava", "d_spikes", "searock", "lighthouse", "sailboat", "buoy", "kerb",
            "wall_", "deco_", "furn_WALL", "furn_WIN", "furn_FLOOR", "furn_TIDE_03", "furn_PAW_04", "bridge", "plot_", "soil_", "crop_", "i_", "leapfish", "wild_bird", "butterfly", "animal_bee", "rug", "exit_mat", "p_", "surf", "splash",
            "room_", "r_", "part_", "mist", "wisp", "corgi_b", "corgi_z", "fx_", "steam", "cascade", "tallgrass", "dunegrass", "flowers", "fern", "bed", "toadstools", "islet", "perch", "tidepool",
        };

        private static Material material;

        public static bool Casts(string id) => !string.IsNullOrEmpty(id) && id.IndexOf('^') < 0 && !Array.Exists(None, start => id.StartsWith(start, StringComparison.Ordinal));

        /// <summary>Adds, renews or removes the shadow under a picture.</summary>
        public static SpriteRenderer Under(SpriteRenderer picture, string id)
        {
            Transform known = picture.transform.Find(ChildName);
            bool wanted = Application.isPlaying && picture.sortingOrder == WorldArt.Standing && picture.sprite && Casts(id) && Ink();
            if (!wanted)
            {
                if (known) known.gameObject.SetActive(false);
                return null;
            }
            SpriteRenderer shade = known ? known.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (!shade)
            {
                known = new GameObject(ChildName).transform;
                known.SetParent(picture.transform, false);
                shade = new GameObject("Outline").AddComponent<SpriteRenderer>();
                shade.transform.SetParent(known, false);
                shade.sharedMaterial = material;
                LayDown(known, shade.transform);
            }
            known.gameObject.SetActive(true);
            shade.sprite = picture.sprite;
            shade.color = Dark;
            shade.sortingLayerID = picture.sortingLayerID;
            shade.sortingOrder = Order;
            return shade;
        }

        private static bool Ink()
        {
            if (material) return true;
            var shader = Resources.Load<Shader>("PixelArt/WorldShadow");
            if (shader && shader.isSupported) material = new Material(shader) { name = "WorldShadow" };
            return material;
        }

        // Lying down is a lean and a squash. A pair of turned and stretched parents gives exactly that, with no mesh of its own.
        private static void LayDown(Transform outer, Transform inner)
        {
            float a = Lean, d = Flatten;                                  // the map (x, y) -> (x + a y, d y)
            float turnIn = .5f * Mathf.Atan2(2f * a, 1f - a * a - d * d);
            float turnOut = .5f * Mathf.Atan2(2f * a * d, 1f + a * a - d * d);
            float sum = 1f + a * a + d * d, gap = Mathf.Sqrt(Mathf.Max(0f, sum * sum - 4f * d * d));
            outer.localRotation = Quaternion.Euler(0f, 0f, turnOut * Mathf.Rad2Deg);
            outer.localScale = new Vector3(Mathf.Sqrt((sum + gap) * .5f), Mathf.Sqrt(Mathf.Max(0f, (sum - gap) * .5f)), 1f);
            inner.localRotation = Quaternion.Euler(0f, 0f, -turnIn * Mathf.Rad2Deg);
        }
    }
}
