using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10 — กด F ที่ <see cref="FishingSpot"/> เริ่ม session ตกปลา (ไม่แก้ FishingSpot.cs).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FishingSpot))]
    public sealed class FishingSpotLakeDriver : MonoBehaviour
    {
        [SerializeField] private KeyCode fishingKey = KeyCode.F;

        private FishingSpot spot;

        private void Awake()
        {
            spot = GetComponent<FishingSpot>();
        }

        private void Update()
        {
            if (spot == null || !spot.ShouldShowFishingPrompt || FishingLakePlaySession.IsActive)
            {
                return;
            }

            SeasonType season = FishingSpotWinterHintRules.ResolveCurrentSeason();
            if (FishingSpotWinterHintRules.IsSpotFrozen(spot, season))
            {
                return;
            }

            FishingBoard.Ready(spot.ZoneRarity);
            if (FantasyMerchant.UI.ShortcutKeys.Down(fishingKey))
            {
                FishingAction.TryStartLakeCast(spot, out _);
            }
        }
    }
}
