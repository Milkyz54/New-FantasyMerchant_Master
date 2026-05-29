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

            if (Input.GetKeyDown(fishingKey))
            {
                if (!FishingBaitUseBridge.TryConsumeBaitForCast(out _, out baitMessage))
                {
                    return;
                }

                FishingLakePlaySession.TryBegin(spot);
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
            GUI.Label(new Rect(r.x + 8f, r.y + 6f, w - 16f, 22f), "Press F to fish (bait required in [I])");
            GUI.Label(new Rect(r.x + 8f, r.y + 28f, w - 16f, 20f), baitMessage);
            GUI.Label(new Rect(r.x + 8f, r.y + 44f, w - 16f, 18f), FishingUtilityWaterLegendaryHudBridge.FormatLakeHudLine());
        }
    }
}
