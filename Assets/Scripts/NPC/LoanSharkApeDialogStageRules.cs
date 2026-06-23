namespace FantasyMerchant.NPC
{
    /// <summary>§P5-A — maps Ape loan debt state to DialogueCatalog stage buckets.</summary>
    public static class LoanSharkApeDialogStageRules
    {
        public enum DebtState
        {
            NoDebt = 0,
            ActiveDebt = 1,
            OverdueDebt = 2
        }

        public static DialogueCatalog.Stage StageFromDebtState(DebtState state)
        {
            switch (state)
            {
                case DebtState.ActiveDebt:
                    return DialogueCatalog.Stage.Friend;
                case DebtState.OverdueDebt:
                    return DialogueCatalog.Stage.CloseFriend;
                default:
                    return DialogueCatalog.Stage.Stranger;
            }
        }

        public static string GetLine(DebtState state)
        {
            DialogueCatalog.Stage stage = StageFromDebtState(state);
            return DialogueCatalog.Instance.GetLine("ape", stage);
        }

        public static string GetLineWithRng(DebtState state, System.Random rng)
        {
            DialogueCatalog.Stage stage = StageFromDebtState(state);
            return DialogueCatalog.Instance.GetLineWithRng("ape", stage, rng);
        }
    }
}
