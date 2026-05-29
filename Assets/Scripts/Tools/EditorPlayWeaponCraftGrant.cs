#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor Play Mode — Shift+W grants weapon/armor crafting mats into merchant inventory (§HS9 manual).
    /// Covers W01_SteelSword, W02_MagicShield, and spare ore for upgrade/repair checks.
    /// </summary>
    public static class EditorPlayWeaponCraftGrant
    {
        private static readonly (string itemId, int qty)[] DefaultGrants =
        {
            ("SteelBar", 20),
            ("WoodLog", 20),
            ("SilverOre", 25),
            ("Crystal", 10),
            ("IronOre", 20),
            ("StoneOre", 20),
            ("BrassGear", 10),
        };

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.W)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrant()
        {
            InventorySystem inv = InventorySystem.Instance ??
                Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            if (inv == null)
            {
                Debug.LogWarning("[EditorPlayWeaponCraftGrant] No InventorySystem — cannot grant materials.");
                return false;
            }

            int lines = 0;
            for (int i = 0; i < DefaultGrants.Length; i++)
            {
                (string itemId, int qty) = DefaultGrants[i];
                if (string.IsNullOrWhiteSpace(itemId) || qty <= 0)
                {
                    continue;
                }

                string id = itemId.Trim();
                inv.AddItem(id, qty);
                HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id, qty);
                lines++;
            }

            Debug.Log(
                "[EditorPlayWeaponCraftGrant] Granted craft mats to hero bag (I) + merchant (Shift+W). " +
                "Craft at H → Weapons tab · output → hero bag (I) · Upgrade tab.");
            return lines > 0;
        }
    }
}
#endif
