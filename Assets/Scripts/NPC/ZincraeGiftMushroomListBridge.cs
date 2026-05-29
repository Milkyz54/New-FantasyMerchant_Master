using System.Collections.Generic;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.NPC
{
    /// <summary>Lists mushroom gift ids present in the active hero bag (§HS10).</summary>
    public static class ZincraeGiftMushroomListBridge
    {
        public static void CollectMushroomsInHeroBag(List<string> outIds)
        {
            outIds?.Clear();
            if (outIds == null)
            {
                return;
            }

            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = hero.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty)
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                if (ZincraeFriendshipRules.TryGetHeartsForMushroom(id, out _)
                    && !outIds.Contains(id))
                {
                    outIds.Add(id);
                }
            }
        }
    }
}
