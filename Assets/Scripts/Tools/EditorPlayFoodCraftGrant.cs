#if UNITY_EDITOR
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+F grants food-craft mats into hero bag (I) (§FC-A test).</summary>
    public static class EditorPlayFoodCraftGrant
    {
        private static readonly (string itemId, int qty)[] DefaultGrants =
        {
            ("Salt", 20),
            ("FishMeat", 10),
            ("SalmonMeat", 5),
            ("ChickenMeat", 10),
            ("Pork", 10),
            ("ChickenEgg", 10),
            ("Milk", 10),
            ("Honey", 10),
            ("MT009", 10),
            ("Water", 10),
            ("Tomato", 15),
            ("Cucumber", 15),
            ("RedBean", 15),
            ("Grape", 15),
            ("Lettuce", 10),
            ("Apple", 15),
            ("Chili", 15),
            ("BellPepper", 10),
            ("Catnip", 10),
            ("MagicFruit", 2),
            ("GrilledFish", 3),
            ("GrilledChicken", 3),
            ("GrilledPork", 3),
            ("GardenSalad", 2),
            ("ChiliSauce", 3),
            ("MixedFruitJuice", 2),
        };

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.F)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrant()
        {
            int lines = 0;
            for (int i = 0; i < DefaultGrants.Length; i++)
            {
                (string itemId, int qty) = DefaultGrants[i];
                if (string.IsNullOrWhiteSpace(itemId) || qty <= 0)
                {
                    continue;
                }

                if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(itemId.Trim(), qty))
                {
                    lines++;
                }
            }

            if (lines <= 0)
            {
                Debug.LogWarning("[EditorPlayFoodCraftGrant] Could not grant — hero bag (I) full or HeroInventory missing.");
                return false;
            }

            Debug.Log(
                "[EditorPlayFoodCraftGrant] Granted food craft mats to hero bag (I) (Shift+F). " +
                "Craft at H → Food tab · output → hero bag (I).");
            return true;
        }
    }
}
#endif
