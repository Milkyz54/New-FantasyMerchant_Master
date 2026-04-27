namespace FantasyMerchant.Economy
{
    public interface IInventorySystem
    {
        void Initialize();
        int GetCount(string itemId);
        int GetQuantity(string itemId);
        void AddItem(string itemId, int amount);
        bool RemoveItem(string itemId, int amount);
    }
}
