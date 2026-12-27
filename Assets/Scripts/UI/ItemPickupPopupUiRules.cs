using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Non-UI rules for item pickup popups (§P1-A — EditMode testable).</summary>
    public static class ItemPickupPopupUiRules
    {
        public enum ItemPickupPresentationKind
        {
            Normal,
            BossHeart,
            MagicFruit,
            BagFull
        }

        public static ItemPickupPresentationKind ResolvePresentationKind(string itemId, bool bagFull)
        {
            if (bagFull)
            {
                return ItemPickupPresentationKind.BagFull;
            }

            if (IsBossHeartItem(itemId))
            {
                return ItemPickupPresentationKind.BossHeart;
            }

            if (IsMagicFruitItem(itemId))
            {
                return ItemPickupPresentationKind.MagicFruit;
            }

            return ItemPickupPresentationKind.Normal;
        }

        public static bool IsBossHeartItem(string itemId)
        {
            return string.Equals(
                itemId?.Trim(),
                ZincraeBossHeartUseBridge.BossHeartItemId,
                StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsMagicFruitItem(string itemId)
        {
            return string.Equals(itemId?.Trim(), "MagicFruit", StringComparison.OrdinalIgnoreCase);
        }

        public static bool ShouldBlockHeroBagPickup(string heroId, string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(heroId) || quantity <= 0)
            {
                return true;
            }

            return !HeroInventoryBagSpaceRules.CanFit(heroId.Trim(), itemId, quantity);
        }

        public static string NormalizeRarity(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) && entry != null)
            {
                if (!string.IsNullOrWhiteSpace(entry.rarity))
                {
                    return entry.rarity.Trim();
                }

                if (!string.IsNullOrWhiteSpace(entry.tier))
                {
                    return entry.tier.Trim();
                }
            }

            return "Common";
        }

        public static Color GetTitleColor(string rarity)
        {
            switch (NormalizeRarityKey(rarity))
            {
                case "uncommon":
                    return new Color(0.45f, 0.95f, 0.55f, 1f);
                case "rare":
                    return new Color(0.45f, 0.72f, 1f, 1f);
                case "epic":
                    return new Color(0.78f, 0.52f, 1f, 1f);
                case "legendary":
                    return new Color(1f, 0.86f, 0.35f, 1f);
                default:
                    return new Color(0.92f, 0.92f, 0.92f, 1f);
            }
        }

        public static Color GetBorderColor(string rarity)
        {
            Color title = GetTitleColor(rarity);
            return new Color(title.r, title.g, title.b, 0.95f);
        }

        public static float GetDurationSeconds(ItemPickupPresentationKind kind, string rarity)
        {
            switch (kind)
            {
                case ItemPickupPresentationKind.BossHeart:
                    return 4f;
                case ItemPickupPresentationKind.MagicFruit:
                    return 3f;
                case ItemPickupPresentationKind.BagFull:
                    return 4f;
                default:
                    if (string.Equals(NormalizeRarityKey(rarity), "legendary", StringComparison.Ordinal))
                    {
                        return 3f;
                    }

                    return 1.5f;
            }
        }

        public static float GetStackDurationSeconds(ItemPickupPresentationKind kind, string rarity)
        {
            if (kind == ItemPickupPresentationKind.Normal &&
                !string.Equals(NormalizeRarityKey(rarity), "legendary", StringComparison.Ordinal))
            {
                return 1.2f;
            }

            return GetDurationSeconds(kind, rarity);
        }


        /// <summary>
        /// The lowest place over the hero's head where a notice covers none of those that are still there. Each floats up at its own pace, so
        /// the beginning and the end of the time they share are looked at.
        /// </summary>
        public static float FreePlace(float height, float duration, IReadOnlyList<(float low, float height, float duration, float left)> others)
        {
            float gap = ItemPickupPopupLayoutRules.StackVerticalSpacing - ItemPickupPopupLayoutRules.NormalPopupSize.y, at = 0f;
            for (int round = 0; round < others.Count; round++)           // each of them can push it up once
            {
                foreach ((float low, float tall, float whole, float left) in others)
                {
                    float ahead = ItemPickupPopupLayoutRules.Rise * Mathf.Min(left, duration) * (1f / whole - 1f / duration);       // how much more the other one rises meanwhile
                    float over = low + tall + gap + Mathf.Max(0f, ahead);
                    if (at < over && at + height + gap > low + Mathf.Min(0f, ahead))
                    {
                        at = over;
                    }
                }
            }

            return at;
        }

        public static string FormatTitleLine(string itemId, int amount)
        {
            string name = ItemDatabase.GetItemDisplayName(itemId);
            if (amount > 1)
            {
                return name + " +" + amount;
            }

            return name;
        }

        public static string FormatRarityBadge(string rarity)
        {
            string key = NormalizeRarityKey(rarity);
            if (string.IsNullOrEmpty(key))
            {
                return "Common";
            }

            return char.ToUpper(key[0]) + (key.Length > 1 ? key.Substring(1) : string.Empty);
        }

        public static string FormatSellPriceLine(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null || entry.sellPrice <= 0)
            {
                return string.Empty;
            }

            return "Sell: " + entry.sellPrice + "G";
        }

        public static string FormatBossHeartSubtitle()
        {
            return "Grow Magic Fruit or craft Golden Scissors";
        }

        public static string FormatMagicFruitSubtitle()
        {
            return "Very rare — sells for 200G";
        }

        public static string FormatBagFullTitle()
        {
            return "Bag full!";
        }

        public static string FormatBagFullSubtitle(string itemId)
        {
            return ItemDatabase.GetItemDisplayName(itemId) + " could not be collected";
        }

        private static string NormalizeRarityKey(string rarity)
        {
            return string.IsNullOrWhiteSpace(rarity) ? "common" : rarity.Trim().ToLowerInvariant();
        }
    }
}
