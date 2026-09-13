using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.Farm
{
    /// <summary>§A-2: active hand slot state (farm tool or seed) — shared by bag [I] and Panel Q.</summary>
    public readonly struct FarmToolSlotState
    {
        public readonly string ItemId;
        public readonly bool IsSeed;
        public readonly bool IsAnimalFeed;

        public FarmToolSlotState(string itemId, bool isSeed, bool isAnimalFeed = false)
        {
            ItemId = itemId;
            IsSeed = isSeed;
            IsAnimalFeed = isAnimalFeed;
        }

        public bool HasItem => !string.IsNullOrWhiteSpace(ItemId);
    }

    public static class FarmToolSlotRules
    {
        public static bool TryResolveActiveSlot(out FarmToolSlotState state)
        {
            string seedId = ActiveSeedEquipBridge.ResolveEquippedSeedId();
            if (!string.IsNullOrWhiteSpace(seedId))
            {
                state = new FarmToolSlotState(seedId.Trim(), true);
                return true;
            }

            string feedId = ActiveAnimalFeedEquipBridge.ResolveEquippedFeedId();
            if (!string.IsNullOrWhiteSpace(feedId))
            {
                state = new FarmToolSlotState(feedId.Trim(), false, true);
                return true;
            }

            string toolId = FarmToolSystem.ResolveEquippedToolId();
            if (!string.IsNullOrWhiteSpace(toolId))
            {
                state = new FarmToolSlotState(toolId.Trim(), false);
                return true;
            }

            state = default;
            return false;
        }

        public static string FormatStatusLine()
        {
            if (!TryResolveActiveSlot(out FarmToolSlotState state))
            {
                return "Hand: none · RMB tool/seed/feed in bag";
            }

            string name = ItemDatabase.GetItemDisplayName(state.ItemId);
            if (state.IsSeed)
            {
                return $"Hand (seed): {name}";
            }

            if (state.IsAnimalFeed)
            {
                return $"Hand (feed): {name}";
            }

            int dur = EquipmentDurabilityStore.GetCurrent(state.ItemId);
            if (dur <= 0)
            {
                return $"Hand (tool): {name} — broken";
            }

            return $"Hand (tool): {name}  [{dur}]";
        }

        public static string FormatSlotCaption(bool isSeed, string itemId, bool isAnimalFeed = false)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return "Hand\n(none)";
            }

            string prefix = isSeed ? "Seed" : isAnimalFeed ? "Feed" : "Tool";
            return prefix + "\n" + ItemDatabase.GetItemDisplayName(itemId);
        }
    }
}
