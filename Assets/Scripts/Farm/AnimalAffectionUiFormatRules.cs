namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 UI strings — ASCII-safe bond labels for LegacyRuntime font panels.</summary>
    public static class AnimalAffectionUiFormatRules
    {
        /// <summary>Warehouse Animals tab — no unicode hearts (font may drop them).</summary>
        public static string FormatWarehouseBond(int affection)
        {
            int a = AnimalAffectionRules.ClampAffection(affection);
            return $"Bond Lv.{AnimalAffectionRules.ResolveLevel(a)} ({a}/{AnimalAffectionRules.MaxAffection})";
        }

        /// <summary>Barn / TMP panels — may use unicode hearts.</summary>
        public static string FormatRichBond(int affection)
        {
            return AnimalAffectionRules.FormatBondLabel(affection);
        }
    }
}
