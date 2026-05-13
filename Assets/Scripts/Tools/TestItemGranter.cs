#if UNITY_EDITOR
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor-only: F8 in Play Mode adds crafting test ingredients via <see cref="InventorySystem.AddItem"/>. Not included in player builds.
    /// </summary>
    internal sealed class TestItemGranter : MonoBehaviour
    {
        private static readonly (string itemId, int qty)[] Grants =
        {
            ("ChickenEgg", 5),
            ("Milk", 5),
            ("Bread", 5),
            ("Fish", 3),
            ("Salt", 3),
            ("ChiliPepper", 5),
            ("Tomato", 5),
            ("Apple", 5),
            ("Cucumber", 3),
            // W01_SteelSword / W02_MagicShield (FoodCraftRecipes.json)
            ("SteelBar", 5),
            ("WoodLog", 5),
            ("SilverOre", 10),
            ("Crystal", 3),
        };

        [SerializeField] private KeyCode hotKey = KeyCode.F8;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<TestItemGranter>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(TestItemGranter));
            DontDestroyOnLoad(go);
            go.AddComponent<TestItemGranter>();
        }

        private void Update()
        {
            if (!Input.GetKeyDown(hotKey))
            {
                return;
            }

            InventorySystem inv = InventorySystem.Instance ??
                FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            if (inv == null)
            {
                Debug.LogWarning("[TestItemGranter] No InventorySystem — cannot add items.");
                return;
            }

            for (int i = 0; i < Grants.Length; i++)
            {
                (string itemId, int qty) = Grants[i];
                if (string.IsNullOrWhiteSpace(itemId) || qty <= 0)
                {
                    continue;
                }

                inv.AddItem(itemId.Trim(), qty);
            }

            Debug.Log($"[TestItemGranter] Added editor test ingredients ({hotKey}).");
        }
    }
}
#endif
