namespace FantasyMerchant.Farm
{
    /// <summary>Feed success copy for bond streak reset visibility.</summary>
    public static class AnimalAffectionFeedNotifyRules
    {
        public static string BuildFedPrompt(bool hadUnfedStreak)
        {
            return hadUnfedStreak ? "Fed. Unfed streak reset." : "Fed.";
        }
    }
}
