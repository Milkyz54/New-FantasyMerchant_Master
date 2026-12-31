using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>The harbor's own sheets: its cats and their faces, the houses that look back, and what stands about between them.</summary>
    public static class PawArt
    {
        public static readonly TownArt Sheets = new(() => PawHarbor.Beat, null,
            ("pc_", "PixelArt/PawCats"), ("pf_", "PixelArt/PawFaces"), ("ph_", "PixelArt/PawTown"), ("pt_", "PixelArt/PawTown"), ("pu_", "PixelArt/PawPapers"), ("", "PixelArt/PawThings"));

        public static Sprite Get(string id) => Sheets.Get(id);
        public static Sprite[] Frames(string id) => Sheets.Frames(id);
        public static IReadOnlyList<WorldGlow.Lamp> Lamps(string id) => Sheets.Lamps(id);
        public static SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order) => Sheets.Put(parent, name, sprite, at, order);
        public static SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f) => Sheets.Stand(parent, id, at, order, speed);
        public static void Forget() => Sheets.Forget();
    }
}
