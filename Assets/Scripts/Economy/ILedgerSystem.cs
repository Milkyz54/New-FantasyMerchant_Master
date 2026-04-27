namespace FantasyMerchant.Economy
{
    public interface ILedgerSystem
    {
        int Gold { get; }
        bool IsBalanceNegativeOrBlocked { get; }
        void Initialize();
        void RecordIncome(string source, int amount);
        bool TryRecordExpense(string source, int amount);
        bool RecordExpense(string source, int amount);
        int GetBalance();
    }
}
