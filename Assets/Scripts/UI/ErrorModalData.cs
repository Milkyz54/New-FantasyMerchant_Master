using System;

namespace FantasyMerchant.UI
{
    /// <summary>Blocking error modal payload (Design §21).</summary>
    public readonly struct ErrorModalData
    {
        public readonly string Title;
        public readonly string Message;
        public readonly string Tip;
        public readonly string PrimaryLabel;
        public readonly string SecondaryLabel;
        public readonly bool ShowSecondary;
        public readonly Action PrimaryAction;
        public readonly Action SecondaryAction;

        public ErrorModalData(
            string title,
            string message,
            string tip,
            string primaryLabel,
            Action primaryAction,
            bool showSecondary = false,
            string secondaryLabel = null,
            Action secondaryAction = null)
        {
            Title = title ?? string.Empty;
            Message = message ?? string.Empty;
            Tip = tip ?? string.Empty;
            PrimaryLabel = string.IsNullOrWhiteSpace(primaryLabel) ? "OK" : primaryLabel.Trim();
            PrimaryAction = primaryAction;
            ShowSecondary = showSecondary;
            SecondaryLabel = secondaryLabel ?? string.Empty;
            SecondaryAction = secondaryAction;
        }
    }
}
