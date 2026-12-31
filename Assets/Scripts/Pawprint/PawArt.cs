using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>The harbor's own sheets: its cats and their faces, the houses that look back, and what stands about between them.</summary>
    public static class PawArt
    {
        public static readonly TownArt Sheets = new(() => PawHarbor.Beat, Dress,
            ("pc_", "PixelArt/PawCats"), ("pf_", "PixelArt/PawFaces"), ("ph_", "PixelArt/PawTown"), ("pt_", "PixelArt/PawTown"), ("pu_", "PixelArt/PawPapers"), ("pw_", "PixelArt/PawFair"), ("", "PixelArt/PawThings"));

        public static Sprite Get(string id) => Sheets.Get(id);
        public static Sprite[] Frames(string id) => Sheets.Frames(id);
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) => Sheets.Lamps(id);
        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order) => Sheets.Put(parent, name, sprite, at, order);
        public static SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f) => Sheets.Stand(parent, id, at, order, speed);
        public static void Forget() => Sheets.Forget();

        // What stands about out of doors, by how the weather knows it. The rest is left alone: cats, water, whatever floats, flies, turns or lies in a room.
        private static readonly (string Start, string Known)[] Weather =
        {
            ("pt_tree", "tree"), ("pt_fishtree", "tree"), ("pt_willow", "willow"), ("pt_birch", "birch"), ("pt_pine", "pine"), ("pt_bush", "bush"), ("pt_clip", "bush"), ("pt_top", "bush"), ("pp_hydra", "hydrangea"), ("pp_catnip", "flowers"), ("pp_tansy", "flowers"),
            ("pt_box", "flowers"), ("pt_flatbloom", "flowers"), ("pt_flatfern", "fern"), ("pt_flat", "t_lawn"), ("pw_picnic", "t_lawn"), ("pw_sandbox", "t_lawn"), ("pp_sand", "t_lawn"), ("pp_wisteria", "arbour"), ("ph_", "house"),
            ("pt_statue", "statue"), ("pt_lolly", "post"), ("pt_cane", "post"), ("pt_gate", "gate"), ("pt_signpost", "post"), ("pt_stall", "stall"), ("pt_donut", "stall"), ("pt_fence", "fence"), ("pt_rock", "stone"), ("pt_scratch", "post"), ("pt_washing", "post"), ("pt_rail", "post"),
            ("pp_bench", "bench"), ("pp_yarn", "post"), ("pp_post", "post"), ("pp_shed", "house"), ("pp_mill", "house"), ("pp_crates", "crate"), ("pp_barrel", "crate"), ("pp_rack", "bench"), ("pp_harborbell", "gate"), ("pp_height", "post"), ("pp_shop", "crate"),
            ("pw_stage", "stage"), ("pw_board", "post"), ("pw_slide", "post"), ("pw_swing", "post"), ("pw_seesaw", "post"), ("pw_yarn", "post"), ("pw_tunnel", "post"), ("pw_parasol", "post"), ("pw_legs", "stage"),
        };

        /// <summary>By what name the weather knows a thing of the harbor, or null for what it leaves alone.</summary>
        public static string Weathered(string id)
        {
            foreach (var (start, known) in Weather) if (id.StartsWith(start, System.StringComparison.Ordinal)) return known;
            return null;
        }

        /// <summary>What has leaves: it moves in the wind, and a bad air can be seen on it.</summary>
        public static bool Grows(string id) => Weathered(id) is { } known && WorldWeather.Sways(known) || id.StartsWith("pp_wisteria", System.StringComparison.Ordinal);

        private static void Dress(SpriteRenderer picture, string id)
        {
            if (Weathered(id) is not { } known) return;
            WorldWeather.Touch(picture, known);
            if (!known.StartsWith("t_", System.StringComparison.Ordinal) && !id.StartsWith("pt_flat", System.StringComparison.Ordinal)) WorldShade.Under(picture, known);
        }
    }
}
