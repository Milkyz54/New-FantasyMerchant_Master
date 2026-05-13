using System.Collections.Generic;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class InventorySystem : MonoBehaviour, IInventorySystem
    {
        [System.Serializable]
        private struct StartingItem
        {
            public string itemId;
            public int quantity;
        }

        public static InventorySystem Instance { get; private set; }

        [SerializeField] private StartingItem[] startingItems =
        {
            new StartingItem { itemId = "Bread", quantity = 3 }
        };
        private readonly Dictionary<string, int> itemCounts = new Dictionary<string, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            itemCounts.Clear();
            for (int i = 0; i < startingItems.Length; i++)
            {
                StartingItem entry = startingItems[i];
                if (string.IsNullOrWhiteSpace(entry.itemId) || entry.quantity <= 0)
                {
                    continue;
                }

                itemCounts[entry.itemId] = GetCount(entry.itemId) + entry.quantity;
            }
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

        public int GetTotalItemCount()
        {
            int total = 0;
            foreach (KeyValuePair<string, int> pair in itemCounts)
            {
                total += Mathf.Max(0, pair.Value);
            }

            return total;
        }

        public InventoryItemSnapshot[] CaptureInventoryForSave()
        {
            var list = new List<InventoryItemSnapshot>(itemCounts.Count);
            foreach (KeyValuePair<string, int> pair in itemCounts)
            {
                string id = pair.Key;
                int qty = pair.Value;
                if (string.IsNullOrWhiteSpace(id) || qty <= 0)
                {
                    continue;
                }

                list.Add(new InventoryItemSnapshot { itemId = id.Trim(), quantity = qty });
            }

            return list.ToArray();
        }

        /// <summary>Replace bag contents from save. Pass null to skip (keep current).</summary>
        public void RestoreInventoryFromSave(InventoryItemSnapshot[] snapshots)
        {
            if (snapshots == null)
            {
                return;
            }

            itemCounts.Clear();
            for (int i = 0; i < snapshots.Length; i++)
            {
                InventoryItemSnapshot s = snapshots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.itemId))
                {
                    continue;
                }

                int qty = Mathf.Max(0, s.quantity);
                if (qty <= 0)
                {
                    continue;
                }

                itemCounts[s.itemId.Trim()] = qty;
            }
        }

        // TEST-ONLY: quick inventory seed for Kappa interaction testing.
        [ContextMenu("Give Cucumber")]
        public void GiveCucumber()
        {
            AddItem("Cucumber", 1);
            Debug.Log("Added 1 Cucumber for testing");
        }

        [ContextMenu("Give Test Seeds")]
        public void GiveTestSeeds()
        {
            AddItem("VegetableSeed", 5);
            AddItem("HerbSeed", 5);
            AddItem("MushroomSeed", 5);
            Debug.Log("Added test seeds: VegetableSeed x5, HerbSeed x5, MushroomSeed x5");
        }
    }
}
