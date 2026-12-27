using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>Per-hero bag (20 slots). HS5 — separate from merchant <see cref="Economy.InventorySystem"/>.</summary>
    public sealed class HeroInventorySystem : MonoBehaviour
    {
        public static HeroInventorySystem Instance { get; private set; }
        public static event Action OnInventoryChanged;

        private readonly Dictionary<string, HeroItemSlot[]> _bags =
            new Dictionary<string, HeroItemSlot[]>(StringComparer.Ordinal);

        private void Awake()
        {
            RegisterInstance();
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

        /// <summary>
        /// Empties every hero's bag. New Game needs this: deleting the save key leaves this live
        /// instance holding the last run's slots, and the player opens the bag against the instance,
        /// not the key — a Flower Feed bought in the previous run was still sitting there.
        /// </summary>
        public void ClearAllBags()
        {
            _bags.Clear();
            NotifyChanged();
        }

        public IReadOnlyList<HeroItemSlot> GetBagReadOnly(string heroId)
        {
            return EnsureBag(heroId);
        }

        public int GetSlotCount(string heroId)
        {
            return EnsureBag(heroId).Length;
        }

        public bool TryAddItem(string heroId, string itemId, int quantity, int upgradeTier = 0)
        {
            if (string.IsNullOrWhiteSpace(heroId) || quantity <= 0 || !HeroInventoryRules.CanAcceptInHeroBag(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier);
            HeroItemSlot[] bag = EnsureBag(heroId);
            int remaining = quantity;

            for (int i = 0; i < bag.Length && remaining > 0; i++)
            {
                if (HeroInventoryGearTierStackRules.SlotsMatchForStack(bag[i], id, tier))
                {
                    if (bag[i].quantity > int.MaxValue - remaining) return false;
                    bag[i].quantity += remaining;
                    remaining = 0;
                    break;
                }
            }

            for (int i = 0; i < bag.Length && remaining > 0; i++)
            {
                if (!bag[i].IsEmpty)
                {
                    continue;
                }

                bag[i] = new HeroItemSlot { itemId = id, quantity = remaining, upgradeTier = tier };
                remaining = 0;
            }

            if (remaining > 0)
            {
                return false;
            }

            NotifyChanged();
            return true;
        }

        public bool TryRemoveItem(string heroId, string itemId, int quantity, int upgradeTier = -1)
        {
            if (string.IsNullOrWhiteSpace(heroId) || quantity <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            HeroItemSlot[] bag = EnsureBag(heroId);
            int remaining = quantity;

            for (int i = 0; i < bag.Length && remaining > 0; i++)
            {
                if (bag[i].IsEmpty || !string.Equals(bag[i].itemId, id, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (upgradeTier >= 0 &&
                    HeroInventoryGearTierStackRules.GetSlotTier(bag[i]) !=
                    HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier))
                {
                    continue;
                }

                int take = Mathf.Min(remaining, bag[i].quantity);
                bag[i].quantity -= take;
                remaining -= take;
                if (bag[i].quantity <= 0)
                {
                    bag[i] = HeroItemSlot.Empty;
                }
            }

            if (remaining > 0)
            {
                return false;
            }

            NotifyChanged();
            return true;
        }

        public int CountItem(string heroId, string itemId)
        {
            if (string.IsNullOrWhiteSpace(heroId) || string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            HeroItemSlot[] bag = EnsureBag(heroId);
            int total = 0;
            for (int i = 0; i < bag.Length; i++)
            {
                if (!bag[i].IsEmpty && string.Equals(bag[i].itemId, id, StringComparison.OrdinalIgnoreCase))
                {
                    total += bag[i].quantity;
                }
            }

            return total;
        }

        public void ApplyBagSnapshot(string heroId, HeroItemSlot[] slots)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            HeroItemSlot[] bag = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
            if (slots != null)
            {
                int copy = Mathf.Min(slots.Length, bag.Length);
                for (int i = 0; i < copy; i++)
                {
                    bag[i] = slots[i];
                }
            }

            _bags[heroId.Trim()] = bag;
            NotifyChanged();
        }

        public HeroItemSlot[] CaptureBagSnapshot(string heroId)
        {
            HeroItemSlot[] bag = EnsureBag(heroId);
            var copy = new HeroItemSlot[bag.Length];
            Array.Copy(bag, copy, bag.Length);
            return copy;
        }

        public void EnsureDefaultBagsForRoster()
        {
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (roster?.heroes == null)
            {
                EnsureBag(HeroProgressionRules.MerchantHeroId);
                return;
            }

            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson entry = roster.heroes[i];
                if (entry != null && !string.IsNullOrWhiteSpace(entry.id))
                {
                    EnsureBag(entry.id);
                }
            }
        }

        private HeroItemSlot[] EnsureBag(string heroId)
        {
            string key = heroId.Trim();
            if (_bags.TryGetValue(key, out HeroItemSlot[] existing))
            {
                return existing;
            }

            var bag = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
            for (int i = 0; i < bag.Length; i++)
            {
                bag[i] = HeroItemSlot.Empty;
            }

            _bags[key] = bag;
            return bag;
        }

        private static void NotifyChanged()
        {
            OnInventoryChanged?.Invoke();
            HeroInventorySaveBridge.CaptureAndSave();
        }
    }
}
