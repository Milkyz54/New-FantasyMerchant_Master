#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>§P1-C manual test grants (Editor Play Mode only — via debug menu).</summary>
    public static class P1CManualTestGrantBridge
    {
        public const int DefaultGoldGrant = 10_000;
        public const int LowGoldForErrorTest = 10;

        private static readonly (string itemId, int qty)[] FoodGrants =
        {
            ("GrilledFish", 5),
            ("GrilledChicken", 5),
            ("GrilledPork", 5),
            ("GardenSalad", 5),
            ("ChiliSauce", 5),
            ("MixedFruitJuice", 5),
            ("Tomato", 10),
            ("Apple", 10),
            ("Honey", 5),
            ("Milk", 5),
        };

        private static readonly (string itemId, int qty)[] BagFillerGrants =
        {
            ("Tomato", 99),
            ("Cucumber", 99),
            ("RedBean", 99),
            ("Grape", 99),
            ("Lettuce", 99),
            ("Apple", 99),
            ("Chili", 99),
            ("BellPepper", 99),
            ("Catnip", 99),
            ("Salt", 99),
            ("FishMeat", 99),
            ("ChickenMeat", 99),
            ("Pork", 99),
            ("ChickenEgg", 99),
            ("Milk", 99),
            ("Honey", 99),
            ("MT009", 99),
            ("Water", 99),
            ("WoodLog", 99),
            ("IronOre", 99),
        };

        public static bool TryGrantGold(int amount = DefaultGoldGrant)
        {
            LedgerSystem ledger = ResolveLedger();
            if (ledger == null || amount <= 0)
            {
                return false;
            }

            ledger.RecordIncome("P1CManualTestGold", amount);
            return true;
        }

        public static bool TrySetLowGold(int target = LowGoldForErrorTest)
        {
            LedgerSystem ledger = ResolveLedger();
            if (ledger == null)
            {
                return false;
            }

            int clamped = Mathf.Max(0, target);
            int current = ledger.Gold;
            if (current > clamped)
            {
                ledger.TryRecordExpense("P1CManualTestGold", current - clamped);
            }
            else if (current < clamped)
            {
                ledger.RecordIncome("P1CManualTestGold", clamped - current);
            }

            return true;
        }

        public static bool TryGrantFoodToHeroBag()
        {
            return TryGrantList(FoodGrants) > 0;
        }

        public static bool TryDrainStaminaForErrorTest()
        {
            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return false;
            }

            stats.SpendStamina(stats.CurrentStamina);
            return true;
        }

        public static bool TryFillHeroBag()
        {
            return TryGrantList(BagFillerGrants) > 0;
        }

        private static int TryGrantList((string itemId, int qty)[] grants)
        {
            if (grants == null || grants.Length == 0)
            {
                return 0;
            }

            int lines = 0;
            for (int i = 0; i < grants.Length; i++)
            {
                string id = grants[i].itemId;
                int qty = grants[i].qty;
                if (string.IsNullOrWhiteSpace(id) || qty <= 0)
                {
                    continue;
                }

                if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id.Trim(), qty))
                {
                    lines++;
                }
            }

            return lines;
        }

        private static LedgerSystem ResolveLedger()
        {
            return LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
        }
    }
}
#endif
