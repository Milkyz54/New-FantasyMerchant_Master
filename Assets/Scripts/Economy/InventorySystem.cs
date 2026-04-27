using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class InventorySystem : MonoBehaviour, IInventorySystem
    {
        private readonly Dictionary<string, int> itemCounts = new Dictionary<string, int>();

        public void Initialize()
        {
            itemCounts.Clear();
        }

        public int GetCount(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            return itemCounts.TryGetValue(itemId, out int count) ? count : 0;
        }

        public int GetQuantity(string itemId)
        {
            return GetCount(itemId);
        }

        public void AddItem(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return;
            }

            itemCounts[itemId] = GetCount(itemId) + amount;
        }

        public bool RemoveItem(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return false;
            }

            int current = GetCount(itemId);
            if (current < amount)
            {
                return false;
            }

            int next = current - amount;
            if (next == 0)
            {
                itemCounts.Remove(itemId);
            }
            else
            {
                itemCounts[itemId] = next;
            }

            return true;
        }
    }
}
