namespace FantasyMerchant.Economy
{
    /// <summary>Initial merchant EXP when none saved (MP1) — always Lv.1, not <see cref="Player.PlayerStats"/> inspector.</summary>
    public static class MerchantProgressionSeedBridge
    {
        public const int InitialTotalExp = 0;

        public static void ApplyIfUnset(MerchantProgressionSystem system)
        {
            if (system == null || system.GetTotalExp() > 0)
            {
                return;
            }

            system.SetTotalExp(InitialTotalExp, syncPlayerLevel: true);
        }
    }
}
