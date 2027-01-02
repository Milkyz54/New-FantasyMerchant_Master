using FantasyMerchant.Core;
using FantasyMerchant.Utilities;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D/OB-T13 — clear DDOL phase + utility registry when starting a fresh profile.</summary>
    public static class OnboardingNewGameSessionResetBridge
    {
        public static void ApplyForNewGame()
        {
            TrophyBook.Load(null);
            PhaseUnlockPopup.Hide();
            PhaseUnlockPopupRestoreSuppressBridge.ResetForTests();
            UtilityBlueprintRegistry.ResetForTests();
            GamePhaseManager.SetPhase(GamePhase.Phase1);
        }
    }
}
