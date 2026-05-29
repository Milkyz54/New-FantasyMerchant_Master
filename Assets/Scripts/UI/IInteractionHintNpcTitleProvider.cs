namespace FantasyMerchant.UI
{
    /// <summary>Optional NPC title for world interaction hints (§P1-B).</summary>
    public interface IInteractionHintNpcTitleProvider
    {
        string HintNpcTitle { get; }
    }
}
