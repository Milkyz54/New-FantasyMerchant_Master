using System.Collections.Generic;

namespace FantasyMerchant.Core
{
    /// <summary>EditMode / diagnostics: ordered milestones for sleep → main save (see <see cref="SleepSequence"/>).</summary>
    public static class SleepSaveOrdering
    {
        public const string MilestoneAfterAdvanceDay = nameof(MilestoneAfterAdvanceDay);
        public const string MilestoneBeforeMainSaveGame = nameof(MilestoneBeforeMainSaveGame);
        public const string MilestoneAfterMainSaveGame = nameof(MilestoneAfterMainSaveGame);
        public const string MilestoneBeforeWakeFadeOut = nameof(MilestoneBeforeWakeFadeOut);
        public const string MilestoneAfterWakeFadeOut = nameof(MilestoneAfterWakeFadeOut);

        public const string PanelMilestoneAfterAdvanceDay = nameof(PanelMilestoneAfterAdvanceDay);
        public const string PanelMilestoneAfterMainSaveGame = nameof(PanelMilestoneAfterMainSaveGame);
        public const string PanelMilestoneAfterPanelClosed = nameof(PanelMilestoneAfterPanelClosed);

        public static readonly List<string> Steps = new List<string>(24);

        public static void Reset()
        {
            Steps.Clear();
        }

        public static void Mark(string label)
        {
            Steps.Add(label);
        }
    }
}
