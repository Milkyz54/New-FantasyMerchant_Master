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
        [SerializeField] private SpriteRenderer tileRenderer;
        [SerializeField] private Color emptyColor = new Color(0.25f, 0.25f, 0.25f, 1f);
        [SerializeField] private Color seededColor = new Color(0.95f, 0.55f, 0.2f, 1f);
        [SerializeField] private Color growingColor = new Color(0.2f, 0.85f, 0.25f, 1f);
        [SerializeField] private Color readyColor = new Color(1f, 0.9f, 0.15f, 1f);

        public FarmTileState State { get; private set; } = FarmTileState.Empty;
        public CropData Crop { get; private set; }
        public int DaysGrown { get; private set; }
        public bool IsWateredToday { get; private set; }
        private float growthProgress;

        public bool IsReady => State == FarmTileState.Ready;

        private void Awake()
        {
            ResolveTileRenderers();
            RefreshVisual();
        }

        private void OnValidate()
        {
            ResolveTileRenderers();
            RefreshVisual();
        }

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
            RefreshVisual();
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

            RefreshVisual();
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
            FarmTileState nextState = DaysGrown >= Crop.GrowDays ? FarmTileState.Ready : FarmTileState.Growing;
            if (nextState == FarmTileState.Ready && State != FarmTileState.Ready)
            {
                Debug.Log("[Farm] Crop ready to harvest: " + Crop.CropId + " (growDays=" + Crop.GrowDays + ", daysGrown=" + DaysGrown + ")");
            }

            State = nextState;
            RefreshVisual();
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
            RefreshVisual();
            return result;
        }

        private void RefreshVisual()
        {
            ResolveTileRenderers();
            Color c;
            switch (State)
            {
                case FarmTileState.Seeded:
                    c = seededColor;
                    break;
                case FarmTileState.Growing:
                    c = growingColor;
                    break;
                case FarmTileState.Ready:
                    c = readyColor;
                    break;
                default:
                    c = emptyColor;
                    break;
            }

            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(true);
            if (renderers.Length == 0)
            {
                return;
            }

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].color = c;
                }
            }
        }

        private void ResolveTileRenderers()
        {
            if (tileRenderer == null)
            {
                tileRenderer = GetComponent<SpriteRenderer>();
                if (tileRenderer == null)
                {
                    tileRenderer = GetComponentInChildren<SpriteRenderer>(true);
                }
            }
        }
    }
}
