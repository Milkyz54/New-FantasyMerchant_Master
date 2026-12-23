using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;

namespace FantasyMerchant.Fishing
{
    /// <summary>B-8: facade for lake fishing — rod equip gate, bait, wear, session start.</summary>
    public static class FishingAction
    {
        public static bool TryStartLakeCast(FishingSpot spot, out string baitMessage)
        {
            baitMessage = string.Empty;
            if (spot == null || FishingLakePlaySession.IsActive)
            {
                return false;
            }

            DailyCycleSystem cycle = UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(
                UnityEngine.FindObjectsInactive.Include);
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(cycle, out SeasonType season, out _);
            if (FishingSpotWinterHintRules.IsSpotFrozen(spot, season))
            {
                ErrorToastBridge.Show(FishingSpotWinterHintRules.FrozenHintEn);
                baitMessage = FishingSpotWinterHintRules.FrozenHintEn;
                return false;
            }

            string equippedToolId = FarmToolSystem.ResolveEquippedToolId();
            if (!FishingCastReadinessRules.TryValidateEquippedRod(equippedToolId, out string rodBlockMessage))
            {
                ErrorToastBridge.Show(rodBlockMessage);
                return false;
            }

            if (!FishingBaitUseBridge.TryConsumeBaitForCast(out string baitId, out baitMessage))
            {
                ErrorToastBridge.Show(
                    string.IsNullOrWhiteSpace(baitMessage)
                        ? FishingBaitUseBridge.BuildPreCastHintMessage()
                        : baitMessage);
                return false;
            }

            FarmToolDurabilityWearBridge.ApplyWear(
                equippedToolId,
                FishingRodToolRules.CastDurabilityCost);
            FishingCatchOddsBridge.BeginCast(baitId, equippedToolId);   // the rod for the odds; the bait also rides with the session
            HeroWork.With(equippedToolId, spot.transform.position);
            FishingLakePlaySession.TryBegin(spot, true, baitId);
            return true;
        }
    }
}
