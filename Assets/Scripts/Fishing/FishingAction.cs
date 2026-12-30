using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;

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
            if (PlayerStats.Instance) Throw(PlayerStats.Instance.gameObject, equippedToolId, spot);
            FishingLakePlaySession.TryBegin(spot, true, baitId);
            return true;
        }

        // Out into open water on the side the hero looks to.
        private static void Throw(UnityEngine.GameObject hero, string rodId, FishingSpot spot)
        {
            float facing = WorldArtSkin.Of(hero) is { } skin && skin.Picture.flipX ? -1f : 1f;
            UnityEngine.Vector2 at = hero.transform.position;
            WorldAngling.Cast(hero, rodId, spot.TryGetComponent(out IFishingGround ground) ? ground.Float(at, facing) : FishingFloatRules.WaterFor(at, facing, FishingFloatRules.AtLake(spot.gameObject)));
        }
    }
}
