#if UNITY_EDITOR
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>§P3-A manual — lean craft mats into hero bag [I] (Editor Play only).</summary>
    public static class EditorPlayCraftTestKitGrant
    {
        /// <summary>Food (FD001–FD008), weapon (W01/W02), farm equip (FE) common inputs.</summary>
        private static readonly (string itemId, int qty)[] LeanKitGrants =
        {
            ("ChickenEgg", 8),
            ("Milk", 8),
            ("Salt", 8),
            ("ChickenMeat", 8),
            ("Pork", 8),
            ("Tomato", 8),
            ("Cucumber", 8),
            ("RedBean", 8),
            ("Chili", 8),
            ("BellPepper", 8),
            ("Grape", 8),
            ("Lettuce", 8),
            ("Apple", 8),
            ("SteelBar", 8),
            ("WoodLog", 8),
            ("SilverOre", 8),
            ("Crystal", 5),
            ("IronOre", 8),
            ("Coal", 5),
            ("BrassGear", 5),
            ("GatherStone", 8),
            ("Clay", 8),
            ("WildGrass", 5),
            ("SpecialFiber", 3),
        };

        public static bool WasGrantHotkeyPressedThisFrame() =>
            EditorPlayShiftHotkeyRules.WasShiftComboPressedThisFrame(KeyCode.C);

        public static bool TryGrant()
        {
            int lines = 0;
            for (int i = 0; i < LeanKitGrants.Length; i++)
            {
                (string itemId, int qty) = LeanKitGrants[i];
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
                Debug.LogWarning(
                    "[EditorPlayCraftTestKitGrant] Grant failed — hero bag [I] full or HeroInventory missing. " +
                    "Sell/discard items first, then Shift+C again.");
                ToastQueueManager.Enqueue(
                    ToastQueuePriority.P3_Normal,
                    "Bag full — sell or discard items, then press Shift+C again.",
                    ToastQueuePlacement.TopCenter,
                    ToastQueueStyle.Failure,
                    2.5f);
                return false;
            }

            Debug.Log(
                "[EditorPlayCraftTestKitGrant] Granted lean craft kit to hero bag [I] (Shift+C). " +
                "Craft at H → Food / Weapons / Farm Equipment tabs.");
            ToastQueueManager.Enqueue(
                ToastQueuePriority.P3_Normal,
                "Craft test kit added to bag [I] (Shift+C).",
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Success,
                2f);
            return true;
        }
    }
}
#endif
