using FantasyMerchant.Core;

namespace FantasyMerchant.Utilities
{
    /// <summary>When §U-A (UT001+UT002) is built, sync <see cref="GamePhaseManager"/> to Phase 2 so tier-2 upgrades unlock.</summary>
    public static class UtilityUaPhaseSyncBridge
    {
        public static void SyncFromBuiltRegistry()
        {
            if (!UtilityBlueprintRegistry.IsUaPhaseComplete())
            {
                return;
            }

            if (GamePhaseManager.Current >= GamePhase.Phase2)
            {
                City.CityPhaseProgress.Check();
                return;
            }

            if (GamePhaseManager.Instance != null)
            {
                GamePhaseManager.Instance.TryAdvance(GamePhase.Phase2);
            }
            else
            {
                GamePhaseManager.SetPhase(GamePhase.Phase2);
            }
            City.CityPhaseProgress.Check();
        }
    }
}
