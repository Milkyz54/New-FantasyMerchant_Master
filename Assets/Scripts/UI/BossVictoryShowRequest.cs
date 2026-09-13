namespace FantasyMerchant.UI
{
    /// <summary>Payload for §P3-B victory overlay.</summary>
    public sealed class BossVictoryShowRequest
    {
        public string BossId { get; set; } = string.Empty;
        public int Floor { get; set; } = 1;
        public bool HeartDropped { get; set; }
        public int GoldReward { get; set; }
    }
}
