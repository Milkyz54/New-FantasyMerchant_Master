#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+D wears first weapon/armor in hero bag for §HS9b repair tests.</summary>
    public static class EditorPlayEquipmentWearGrant
    {
        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.D)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryApplyWear()
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq != null)
            {
                if (TryWearItem(eq.EquippedWeaponId))
                {
                    return true;
                }

                if (TryWearItem(eq.EquippedArmorId))
                {
                    return true;
                }
            }

            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                Debug.LogWarning("[EditorPlayEquipmentWearGrant] Hero bag unavailable.");
                return false;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            var bag = hero.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEmpty || !WardrobeRules.CanAccept(bag[i].itemId))
                {
                    continue;
                }

                if (TryWearItem(bag[i].itemId))
                {
                    return true;
                }
            }

            Debug.LogWarning("[EditorPlayEquipmentWearGrant] No weapon/armor equipped or in hero bag (I).");
            return false;
        }

        private static bool TryWearItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !WardrobeRules.CanAccept(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int max = EquipmentDurabilityRules.GetMaxDurability(id);
            int wear = Mathf.Max(1, Mathf.RoundToInt(max * 0.45f));
            EquipmentDurabilityStore.ApplyWear(id, wear);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
            Debug.Log($"[EditorPlayEquipmentWearGrant] {id} durability → {EquipmentDurabilityStore.GetCurrent(id)}/{max} (Shift+D).");
            return true;
        }
    }
}
#endif
