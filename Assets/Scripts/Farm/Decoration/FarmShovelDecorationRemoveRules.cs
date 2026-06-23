using FantasyMerchant.Economy;
namespace FantasyMerchant.Farm
{
    /// <summary>§B-3 — pure rules for Shovel + LMB decoration remove on Main outdoor.</summary>
    public static class FarmShovelDecorationRemoveRules
    {
        public static bool IsShovelEquipped()
        {
            if (!FarmToolSystem.TryGetEquippedSubType(out FarmToolSubType subType))
            {
                return false;
            }

            return subType == FarmToolSubType.Shovel;
        }

        public static bool CanAttemptRemove(bool zoneOk, bool insideHouseInterior)
        {
            if (!zoneOk || insideHouseInterior || !IsShovelEquipped())
            {
                return false;
            }

            return FarmToolSystem.CanDispatchLmbWorldAction();
        }

        public static bool ShouldBlockForUi(
            bool pointerOverUi,
            bool robinShopOpen,
            bool decorationPendingPlacement)
        {
            if (pointerOverUi || robinShopOpen || decorationPendingPlacement)
            {
                return true;
            }

            return false;
        }

        public static bool ShouldHandleRemoveClick(bool mouseButtonDown, int mouseButton) =>
            mouseButtonDown && mouseButton == 0;

        public static bool TryResolveEquippedOutcome(out FarmGatherOutcome outcome, out string equippedToolId)
        {
            outcome = FarmGatherOutcome.NoTool;
            equippedToolId = FarmToolSystem.ResolveEquippedToolId();
            if (string.IsNullOrWhiteSpace(equippedToolId))
            {
                return false;
            }

            outcome = FarmToolSystem.ResolveEquippedGatherOutcome(equippedToolId);
            return true;
        }

        public static string ResolveOutcomeToast(FarmGatherOutcome outcome)
        {
            switch (outcome)
            {
                case FarmGatherOutcome.NoTool:
                    return "Equip a Shovel first (right-click it in bag)";
                case FarmGatherOutcome.WrongTool:
                    return "Need a Shovel equipped to remove decoration";
                case FarmGatherOutcome.ToolBroken:
                    return "Shovel is broken — repair it";
                default:
                    return string.Empty;
            }
        }
    }
}
