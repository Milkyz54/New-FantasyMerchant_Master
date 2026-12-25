using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the hall of heroes: Resources/PixelArt/Muster, painted by Doc/Dev/PixelArt/muster.py.</summary>
    public static class MusterPictures
    {
        public const string SheetPath = "PixelArt/Muster";
        private static readonly PictureSheet sheet = new(SheetPath);

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);
    }
}
