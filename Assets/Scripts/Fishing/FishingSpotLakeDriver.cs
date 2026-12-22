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
        private string baitMessage = string.Empty;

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

            if (Input.GetKeyDown(fishingKey))
            {
                FishingAction.TryStartLakeCast(spot, out baitMessage);
            }
        }

        private void OnGUI()
        {
            if (spot == null || !spot.ShouldShowFishingPrompt || FishingLakePlaySession.IsActive)
            {
                return;
            }

            const int w = 360;
            const int h = 72;
            Rect r = new Rect((Screen.width - w) * 0.5f, Screen.height - 132f, w, h);
            GUI.Box(r, GUIContent.none);
            GUI.Label(new Rect(r.x + 8f, r.y + 6f, w - 16f, 22f), $"[F] {spot.ZoneRarity} fishing (bait required in [I])");
            SeasonType season = FishingSpotWinterHintRules.ResolveCurrentSeason();
            if (FishingSpotWinterHintRules.IsSpotFrozen(spot, season))
            {
                GUI.Label(new Rect(r.x + 8f, r.y + 28f, w - 16f, 20f), FishingSpotWinterHintRules.FrozenHintEn);
            }
            else
            {
                string statusLine = string.IsNullOrWhiteSpace(baitMessage)
                    ? FishingBaitUseBridge.BuildPreCastHintMessage()
                    : baitMessage;
                GUI.Label(new Rect(r.x + 8f, r.y + 28f, w - 16f, 20f), statusLine);
            }
            GUI.Label(new Rect(r.x + 8f, r.y + 44f, w - 16f, 18f), FishingUtilityWaterLegendaryHudBridge.FormatLakeHudLine());
        }
    }
}
