using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public enum EquipmentSlot
    {
        Weapon,
        Armor
    }

    /// <summary>
    /// Runtime equipment system. Reads <c>attackBonus</c> / <c>defenseBonus</c> / <c>category</c>
    /// from <c>Resources/Data/ItemDB</c> for items with category "weapon" or "armor".
    /// Equipping removes the item from <see cref="InventorySystem"/> and applies a stat bonus
    /// via <see cref="PlayerStats.ApplyEquipmentBonus"/>; unequipping restores it.
    /// </summary>
    public sealed class EquipmentSystem : MonoBehaviour
    {
        public static EquipmentSystem Instance { get; private set; }
        public static event Action OnEquipmentChanged;

        [Serializable]
        private sealed class EquipItemJson
        {
            public string id;
            public string category;
            public int attackBonus;
            public int defenseBonus;
        }

        [Serializable]
        private sealed class EquipRootJson
        {
            public EquipItemJson[] items;
        }

        private const string ResourcePath = "Data/ItemDB";

        private readonly Dictionary<string, EquipItemJson> equipDataById =
            new Dictionary<string, EquipItemJson>(StringComparer.OrdinalIgnoreCase);
        private bool dataLoaded;

        public string EquippedWeaponId { get; private set; }
        public string EquippedArmorId { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject go = new GameObject("__EquipmentSystem");
            DontDestroyOnLoad(go);
            go.AddComponent<EquipmentSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadEquipDataIfNeeded();
        }

        /// <summary>EditMode tests (Awake may not run).</summary>
        public void RegisterInstanceForEditModeTests()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
            LoadEquipDataIfNeeded();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void LoadEquipDataIfNeeded()
        {
            if (dataLoaded)
            {
                return;
            }

            dataLoaded = true;

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                return;
            }

            try
            {
                EquipRootJson root = JsonUtility.FromJson<EquipRootJson>(ta.text);
                if (root?.items == null)
                {
                    return;
                }

                for (int i = 0; i < root.items.Length; i++)
                {
                    EquipItemJson e = root.items[i];
                    if (e == null || string.IsNullOrWhiteSpace(e.id))
                    {
                        continue;
                    }

                    if (!IsEquippableCategory(e.category))
                    {
                        continue;
                    }

                    equipDataById[e.id.Trim()] = e;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[EquipmentSystem] Failed to parse ItemDB.json: " + ex.Message);
            }
        }

        public void EnsureEquipDataLoaded()
        {
            LoadEquipDataIfNeeded();
        }

        public bool IsEquippable(string itemId)
        {
            LoadEquipDataIfNeeded();
            return !string.IsNullOrWhiteSpace(itemId) &&
                equipDataById.ContainsKey(itemId.Trim());
        }

        public bool TryGetBonuses(string itemId, out int attackBonus, out int defenseBonus)
        {
            attackBonus = 0;
            defenseBonus = 0;
            LoadEquipDataIfNeeded();
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!equipDataById.TryGetValue(itemId.Trim(), out EquipItemJson e) || e == null)
            {
                return false;
            }

            attackBonus = Mathf.Max(0, e.attackBonus);
            defenseBonus = Mathf.Max(0, e.defenseBonus);
            return true;
        }

        public bool TryGetSlotForItem(string itemId, out EquipmentSlot slot)
        {
            slot = EquipmentSlot.Weapon;
            LoadEquipDataIfNeeded();
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!equipDataById.TryGetValue(itemId.Trim(), out EquipItemJson e) || e == null)
            {
                return false;
            }

            return TryCategoryToSlot(e.category, out slot);
        }

        public string GetEquippedItemId(EquipmentSlot slot)
        {
            return slot == EquipmentSlot.Weapon ? EquippedWeaponId : EquippedArmorId;
        }

        /// <summary>Save-load only — sets equipped ids and base stat bonuses (no inventory mutation).</summary>
        public void ApplyPersistenceEquippedState(string weaponId, string armorId)
        {
            EquippedWeaponId = string.IsNullOrWhiteSpace(weaponId) ? null : weaponId.Trim();
            EquippedArmorId = string.IsNullOrWhiteSpace(armorId) ? null : armorId.Trim();

            PlayerStats ps = PlayerStats.Instance;
            if (ps == null)
            {
                OnEquipmentChanged?.Invoke();
                return;
            }

            ApplyBaseBonusForItem(EquippedWeaponId, ps);
            ApplyBaseBonusForItem(EquippedArmorId, ps);
            OnEquipmentChanged?.Invoke();
        }

        private void ApplyBaseBonusForItem(string itemId, PlayerStats ps)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !TryGetBonuses(itemId, out int atk, out int def))
            {
                return;
            }

            ps.ApplyEquipmentBonus(atk, def);
        }

        public bool Equip(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();
            if (!TryGetSlotForItem(trimmed, out EquipmentSlot slot))
            {
                return false;
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null || inv.GetCount(trimmed) <= 0)
            {
                return false;
            }

            // Return any item currently in this slot to inventory first.
            Unequip(slot);

            if (!inv.RemoveItem(trimmed, 1))
            {
                return false;
            }

            TryGetBonuses(trimmed, out int atk, out int def);
            PlayerStats ps = PlayerStats.Instance;
            ps?.ApplyEquipmentBonus(atk, def);

            if (slot == EquipmentSlot.Weapon)
            {
                EquippedWeaponId = trimmed;
            }
            else
            {
                EquippedArmorId = trimmed;
            }

            OnEquipmentChanged?.Invoke();
            return true;
        }

        /// <summary>Hero-bag equip path — clears slot stats without merchant inventory mutation.</summary>
        public bool ReleaseEquippedSlot(EquipmentSlot slot)
        {
            string equipped = slot == EquipmentSlot.Weapon ? EquippedWeaponId : EquippedArmorId;
            if (string.IsNullOrWhiteSpace(equipped))
            {
                return false;
            }

            TryGetBonuses(equipped, out int atk, out int def);
            PlayerStats ps = PlayerStats.Instance;
            ps?.RemoveEquipmentBonus(atk, def);

            if (slot == EquipmentSlot.Weapon)
            {
                EquippedWeaponId = null;
            }
            else
            {
                EquippedArmorId = null;
            }

            OnEquipmentChanged?.Invoke();
            return true;
        }

        public bool Unequip(EquipmentSlot slot)
        {
            string equipped = slot == EquipmentSlot.Weapon ? EquippedWeaponId : EquippedArmorId;
            if (string.IsNullOrWhiteSpace(equipped))
            {
                return false;
            }

            TryGetBonuses(equipped, out int atk, out int def);
            PlayerStats ps = PlayerStats.Instance;
            ps?.RemoveEquipmentBonus(atk, def);

            InventorySystem.Instance?.AddItem(equipped, 1);

            if (slot == EquipmentSlot.Weapon)
            {
                EquippedWeaponId = null;
            }
            else
            {
                EquippedArmorId = null;
            }

            OnEquipmentChanged?.Invoke();
            return true;
        }

        private static bool IsEquippableCategory(string category)
        {
            return TryCategoryToSlot(category, out _);
        }

        private static bool TryCategoryToSlot(string category, out EquipmentSlot slot)
        {
            slot = EquipmentSlot.Weapon;
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            if (string.Equals(c, "weapon", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentSlot.Weapon;
                return true;
            }

            if (string.Equals(c, "armor", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentSlot.Armor;
                return true;
            }

            return false;
        }
    }
}
