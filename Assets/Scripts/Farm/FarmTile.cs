using UnityEngine;

namespace FantasyMerchant.Farm
{
    public enum FarmTileState
    {
        Empty,
        Seeded,
        Growing,
        Ready
    }

    public class FarmTile : MonoBehaviour
    {
        public FarmTileState State { get; private set; } = FarmTileState.Empty;
        public CropData Crop { get; private set; }
        public int DaysGrown { get; private set; }
        public bool IsWateredToday { get; private set; }
        private float growthProgress;

        public bool IsReady => State == FarmTileState.Ready;

        public void Plant(CropData crop)
        {
            if (crop == null)
            {
                return;
            }

            Crop = crop;
            DaysGrown = 0;
            growthProgress = 0f;
            IsWateredToday = false;
            State = FarmTileState.Seeded;
        }

        public bool Water()
        {
            if (Crop == null || State == FarmTileState.Empty || State == FarmTileState.Ready)
            {
                return false;
            }

            IsWateredToday = true;
            if (State == FarmTileState.Seeded)
            {
                State = FarmTileState.Growing;
            }
            return true;
        }

        public void AdvanceDay(float growthMultiplier = 1f)
        {
            if (Crop == null)
            {
                return;
            }

            if (IsWateredToday)
            {
                growthProgress += Mathf.Max(0f, growthMultiplier);
                DaysGrown = Mathf.FloorToInt(growthProgress);
            }

            IsWateredToday = false;
            State = DaysGrown >= Crop.GrowDays ? FarmTileState.Ready : FarmTileState.Growing;
        }

        public int Harvest()
        {
            if (Crop == null)
            {
                return 0;
            }

            int result = Crop.YieldCount;
            Crop = null;
            DaysGrown = 0;
            growthProgress = 0f;
            IsWateredToday = false;
            State = FarmTileState.Empty;
            return result;
        }
    }
}
