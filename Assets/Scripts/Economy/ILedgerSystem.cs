namespace FantasyMerchant.Economy
{
    public interface ILedgerSystem
    {
        int Gold { get; }
        void Initialize();
        void RecordIncome(string source, int amount);
        bool TryRecordExpense(string source, int amount);
    }
}
