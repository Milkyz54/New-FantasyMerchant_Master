using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Rules for Zincrae mushroom gifts (§HS10) — data from <see cref="HeroProgressionDataCatalog.ZincraeFriendship"/>.</summary>
    public static class ZincraeFriendshipRules
    {
        public static int GetMaxHearts()
        {
            ZincraeFriendshipRootJson root = HeroProgressionDataCatalog.ZincraeFriendship;
            return root != null && root.maxHearts > 0 ? root.maxHearts : 10;
        }

        public static int GetGiftsPerVisit()
        {
            ZincraeFriendshipRootJson root = HeroProgressionDataCatalog.ZincraeFriendship;
            return root != null && root.giftsPerVisit > 0 ? root.giftsPerVisit : 1;
        }

        public static bool TryGetHeartsForMushroom(string itemId, out int hearts)
        {
            hearts = 0;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ZincraeFriendshipRootJson root = HeroProgressionDataCatalog.ZincraeFriendship;
            if (root?.mushroomHearts == null)
            {
                return false;
            }

            string id = itemId.Trim();
            for (int i = 0; i < root.mushroomHearts.Length; i++)
            {
                MushroomHeartRowJson row = root.mushroomHearts[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                if (string.Equals(row.itemId.Trim(), id, System.StringComparison.OrdinalIgnoreCase))
                {
                    hearts = row.hearts;
                    return true;
                }
            }

            return false;
        }

        public static bool IsAcceptedGift(string itemId)
        {
            return TryGetHeartsForMushroom(itemId, out int hearts) && hearts > 0;
        }

        public static bool IsRejectedGift(string itemId)
        {
            if (!TryGetHeartsForMushroom(itemId, out int hearts))
            {
                return true;
            }

            return hearts <= 0;
        }

        public static int ClampHearts(int hearts)
        {
            return Mathf.Clamp(hearts, 0, GetMaxHearts());
        }

        public static string ResolveTierLabel(int hearts)
        {
            ZincraeFriendshipRootJson root = HeroProgressionDataCatalog.ZincraeFriendship;
            if (root?.friendshipTiers == null)
            {
                return "Stranger";
            }

            int clamped = ClampHearts(hearts);
            for (int i = 0; i < root.friendshipTiers.Length; i++)
            {
                FriendshipTierRowJson tier = root.friendshipTiers[i];
                if (tier == null)
                {
                    continue;
                }

                if (clamped >= tier.min && clamped <= tier.max)
                {
                    return string.IsNullOrWhiteSpace(tier.label) ? "Stranger" : tier.label.Trim();
                }
            }

            return "Stranger";
        }
    }
}
