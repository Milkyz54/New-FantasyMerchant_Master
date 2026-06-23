namespace FantasyMerchant.NPC
{
    /// <summary>§P5-A — NPC ids that must resolve non-null dialogue from DialogueCatalog.</summary>
    public static class DialogueDataCoverageRules
    {
        public const int OriginalRomanceNpcCount = 10;
        public const int ExtendedNpcCount = 16;

        public static readonly string[] OriginalRomanceNpcIds =
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie"
        };

        public static readonly string[] ExtendedNpcIds =
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie",
            "ape", "kappa", "zincrae", "townsfolk", "marketvendor", "townchild"
        };

        public static readonly DialogueCatalog.Stage[] AllStages =
        {
            DialogueCatalog.Stage.Stranger,
            DialogueCatalog.Stage.Friend,
            DialogueCatalog.Stage.CloseFriend,
            DialogueCatalog.Stage.Romantic,
            DialogueCatalog.Stage.Married
        };
    }
}
