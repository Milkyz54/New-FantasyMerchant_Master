using FantasyMerchant.Economy;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>C-3: facade — active feed via held animal feed + [E] at barn/animal proxy.</summary>
    public static class AnimalFeedAction
    {
        public static bool TryActiveFeed(string penInstanceGuid, int slotIndex, string animalDefId, out string message)
        {
            message = string.Empty;
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            if (farm == null)
            {
                message = "Animal farm unavailable.";
                return false;
            }

            string heldFeedId = ActiveAnimalFeedEquipBridge.ResolveEquippedFeedId();
            if (!AnimalFeedReadinessRules.TryValidateHeldFeed(animalDefId, heldFeedId, out message))
            {
                ErrorToastBridge.Show(message);
                return false;
            }

            bool hadUnfedStreak = false;
            if (farm.TryGetPen(penInstanceGuid, out AnimalPenState pen) &&
                slotIndex >= 0 &&
                slotIndex < pen.slots.Count &&
                pen.slots[slotIndex] != null)
            {
                hadUnfedStreak = pen.slots[slotIndex].consecutiveUnfedDays > 0;
            }

            if (!AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag(penInstanceGuid, slotIndex, heldFeedId))
            {
                message = "Could not feed (already fed today or wrong state).";
                ErrorToastBridge.Show(message);
                return false;
            }

            if (FarmPlotHeroBagBridge.CountItem(heldFeedId) <= 0)
            {
                ActiveAnimalFeedStore.Clear();
            }

            HeroActiveInventoryPanel.Instance?.RefreshIfOpen();

            if (AnimalPenSlotSpriteResolveBridge.ResolveSprite(penInstanceGuid, slotIndex) is { } animal && animal)
            {
                HeroWork.Feed(animal.gameObject, heldFeedId);
            }

            AnimalFeedHitVisualBridge.PlayFeedHit(penInstanceGuid, slotIndex);

            string name = ItemDatabase.GetAnimalDisplayNameById(animalDefId);
            string feedName = ItemDatabase.GetItemDisplayName(heldFeedId);
            string streakNote = hadUnfedStreak ? " · Unfed streak reset." : string.Empty;
            message = $"Fed {name} ({feedName} -1){streakNote}";
            UIManager.Instance?.ShowPrompt(message);
            return true;
        }
    }
}
