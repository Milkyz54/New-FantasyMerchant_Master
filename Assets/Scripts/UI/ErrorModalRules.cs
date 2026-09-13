using System;

namespace FantasyMerchant.UI
{
    /// <summary>Factory for blocking error modals (§P1-C).</summary>
    public static class ErrorModalRules
    {
        public static ErrorModalData SaveFailed(Action retry)
        {
            return new ErrorModalData(
                "Save Failed",
                "Could not save your data — storage may be full.",
                "Try saving again, or restart the game.",
                "Retry",
                retry,
                showSecondary: true,
                secondaryLabel: "Cancel");
        }

        public static ErrorModalData LoadFailed(Action retry, Action startFresh)
        {
            return new ErrorModalData(
                "Load Failed",
                "Your save file may be corrupted — try loading again or start a new game.",
                "Starting fresh will delete your old save.",
                "Retry",
                retry,
                showSecondary: true,
                secondaryLabel: "Start New",
                secondaryAction: startFresh);
        }
    }
}
