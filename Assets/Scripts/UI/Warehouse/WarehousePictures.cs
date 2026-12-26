using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the warehouse window: Resources/PixelArt/Warehouse, painted by Doc/Dev/PixelArt/store.py.</summary>
    public static class WarehousePictures
    {
        public const string SheetPath = "PixelArt/Warehouse";
        private static readonly PictureSheet sheet = new(SheetPath);

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);
    }
}
