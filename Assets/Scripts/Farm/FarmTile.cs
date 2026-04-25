using UnityEngine;

namespace FantasyMerchant.Farm
{
    public enum FarmTileState
    {
        Empty,
        Tilled,
        Planted,
        Watered,
        Ready
    }

    public class FarmTile : MonoBehaviour
    {
        public FarmTileState State { get; private set; } = FarmTileState.Empty;
        public CropData Crop { get; private set; }
        public int DaysGrown { get; private set; }
        public bool IsWateredToday { get; private set; }

        public bool IsReady => State == FarmTileState.Ready;

        public void Plant(CropData crop)
        {
            Crop = crop;
            DaysGrown = 0;
            IsWateredToday = false;
            State = FarmTileState.Planted;
        }

        public bool Water()
        {
            if (Crop == null || State == FarmTileState.Empty || State == FarmTileState.Tilled || State == FarmTileState.Ready)
            {
                return false;
            }

            IsWateredToday = true;
            State = FarmTileState.Watered;
            return true;
        }

        public void AdvanceDay()
        {
            if (Crop == null)
            {
                return;
            }

            if (IsWateredToday)
            {
                DaysGrown++;
            }

            IsWateredToday = false;
            State = DaysGrown >= Crop.GrowDays ? FarmTileState.Ready : FarmTileState.Planted;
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
            IsWateredToday = false;
            State = FarmTileState.Empty;
            return result;
        }
    }
}
