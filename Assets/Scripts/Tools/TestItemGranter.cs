#if UNITY_EDITOR
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor-only: F8 in Play Mode adds crafting test ingredients into the active hero bag (I)
    /// via <see cref="HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero"/>. Not included in player builds.
    /// </summary>
    internal sealed class TestItemGranter : MonoBehaviour
    {
        private static readonly (string itemId, int qty)[] Grants =
        {
            ("ChickenEgg", 5),
            ("Milk", 5),
            ("ChickenMeat", 5),
            ("FishMeat", 3),
            ("Salt", 3),
            ("Chili", 5),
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

            if (HeroInventorySystem.Instance == null)
            {
                Debug.LogWarning("[TestItemGranter] No HeroInventorySystem — cannot add items to hero bag (I).");
                return;
            }

            int granted = 0;
            for (int i = 0; i < Grants.Length; i++)
            {
                (string itemId, int qty) = Grants[i];
                if (string.IsNullOrWhiteSpace(itemId) || qty <= 0)
                {
                    continue;
                }

                if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(itemId.Trim(), qty))
                {
                    granted++;
                }
            }

            if (granted <= 0)
            {
                Debug.LogWarning("[TestItemGranter] Grant failed — hero bag (I) full or items invalid.");
                return;
            }

            Debug.Log($"[TestItemGranter] Added {granted} editor test ingredient stacks to hero bag (I) ({hotKey}).");
        }
    }
}
#endif
