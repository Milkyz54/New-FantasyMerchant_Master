using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-C §OB3 — phase unlock popup copy (EN).</summary>
    public static class PhaseUnlockPopupCopyRules
    {
        public static string GetTitle(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.Phase2:
                    return "Phase 2 unlocked!";
                case GamePhase.Phase3:
                    return "Phase 3 — city growth!";
                default:
                    return "Phase unlocked";
            }
        }

        public static string GetBody(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.Phase2:
                    return
                        "New features:\n" +
                        "• Place city buildings\n" +
                        "• More NPC shops in the city\n" +
                        "• NPC relationships begin\n" +
                        "• Economy Dashboard ready when day curve allows";
                case GamePhase.Phase3:
                    return
                        "New features:\n" +
                        "• Production and R&D buildings\n" +
                        "• Waste management utilities\n" +
                        "• Amusement buildings (AM001+)\n" +
                        "• Expanded city finance dashboard";
                default:
                    return string.Empty;
            }
        }
    }
}
