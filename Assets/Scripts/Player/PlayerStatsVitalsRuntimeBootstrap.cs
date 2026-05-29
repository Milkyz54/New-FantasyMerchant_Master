using UnityEngine;

namespace FantasyMerchant.Player
{
    /// <summary>Raises legacy 100/100 hero vitals to recommended values after scene load.</summary>
    public static class PlayerStatsVitalsRuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplyRecommendedVitalsOnce()
        {
            PlayerStatsVitalsBoostBridge.ApplyRecommendedToScenePlayerIfLegacy();
        }
    }
}
