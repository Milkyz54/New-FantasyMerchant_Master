using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>Shared equipment wardrobe (50 slots). HS5.</summary>
    public sealed class WardrobeSystem : MonoBehaviour
    {
        public static WardrobeSystem Instance { get; private set; }
        public static event Action OnWardrobeChanged;

        private readonly HeroItemSlot[] _slots = new HeroItemSlot[WardrobeRules.SlotCount];

        private void Awake()
        {
            RegisterInstance();
            ClearSlots();
        }

        private void OnEnable()
        {
            RegisterInstance();
        }

        private void RegisterInstance()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }

        /// <summary>EditMode tests (Awake may not run).</summary>
        public void RegisterInstanceForEditModeTests()
        {
            RegisterInstance();
            if (_slots[0].IsEmpty && _slots[_slots.Length - 1].IsEmpty)
            {
                ClearSlots();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        public IReadOnlyList<HeroItemSlot> GetSlotsReadOnly()
        {
            return _slots;
        }

        public bool TryDeposit(string itemId, int quantity = 1, int upgradeTier = 0)
        {
            if (quantity <= 0 || !WardrobeRules.CanAccept(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier);
            int remaining = quantity;

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (HeroInventoryGearTierStackRules.SlotsMatchForStack(_slots[i], id, tier))
                {
                    if (_slots[i].quantity > int.MaxValue - remaining) return false;
                    _slots[i].quantity += remaining;
                    remaining = 0;
                    break;
                }
            }

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (!_slots[i].IsEmpty)
                {
                    continue;
                }

                _slots[i] = new HeroItemSlot { itemId = id, quantity = remaining, upgradeTier = tier };
                remaining = 0;
            }

            if (remaining > 0)
            {
                return false;
            }

            NotifyChanged();
            return true;
        }

        public bool TryWithdraw(string itemId, int quantity = 1, int upgradeTier = -1)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int remaining = quantity;

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (_slots[i].IsEmpty || !string.Equals(_slots[i].itemId, id, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (upgradeTier >= 0 &&
                    HeroInventoryGearTierStackRules.GetSlotTier(_slots[i]) !=
                    HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier))
                {
                    continue;
                }

                int take = Mathf.Min(remaining, _slots[i].quantity);
                _slots[i].quantity -= take;
                remaining -= take;
                if (_slots[i].quantity <= 0)
                {
                    _slots[i] = HeroItemSlot.Empty;
                }
            }

            if (remaining > 0)
            {
                return false;
            }

            NotifyChanged();
            return true;
        }

        public void ApplySnapshot(HeroItemSlot[] slots)
        {
            ClearSlots();
            if (slots == null)
            {
                return;
            }

            int copy = Mathf.Min(slots.Length, _slots.Length);
            for (int i = 0; i < copy; i++)
            {
                _slots[i] = slots[i];
            }

            NotifyChanged();
        }

        public HeroItemSlot[] CaptureSnapshot()
        {
            var copy = new HeroItemSlot[_slots.Length];
            Array.Copy(_slots, copy, _slots.Length);
            return copy;
        }

        private void ClearSlots()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i] = HeroItemSlot.Empty;
            }
        }

        private static void NotifyChanged()
        {
            OnWardrobeChanged?.Invoke();
            HeroInventorySaveBridge.CaptureAndSave();
        }
    }
}
