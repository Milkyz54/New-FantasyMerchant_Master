using UnityEngine;

namespace FantasyMerchant.Farm
{
    [DisallowMultipleComponent]
    public class FarmPlotVisual : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer plotRenderer;
        [SerializeField] private Color emptyColor = new Color(0.24f, 0.24f, 0.24f, 0.95f);
        [SerializeField] private Color seededColor = new Color(0.52f, 0.38f, 0.2f, 0.95f);
        [SerializeField] private Color growingColor = new Color(0.2f, 0.85f, 0.32f, 0.98f);
        [SerializeField] private Color readyColor = new Color(0.95f, 0.93f, 0.2f, 1f);
        [SerializeField] private Color fungusInitialColor = new Color(0.95f, 0.75f, 0.15f, 1f);
        [SerializeField] private Color fungusSpreadingColor = new Color(0.9f, 0.45f, 0.1f, 1f);

        private Transform growthVisual;
        private Transform fungusIndicator;
        private SpriteRenderer fungusRenderer;
        private SpriteRenderer growthRenderer;
        private static Sprite sharedWhiteSprite;

        private void Awake()
        {
            EnsureVisuals();
            ApplyVisual(FarmPlotWorldInteract.PlotState.Empty, 0f);
        }

        public void ApplyVisual(FarmPlotWorldInteract.PlotState state, float growthPercent)
        {
            ApplyVisual(state, growthPercent, FungusSeverity.None);
        }

        public void ApplyVisual(
            FarmPlotWorldInteract.PlotState state,
            float growthPercent,
            FungusSeverity fungusSeverity)
        {
            EnsureVisuals();
            growthPercent = Mathf.Clamp01(growthPercent);

            Color baseColor;
            Color cropColor;
            switch (state)
            {
                case FarmPlotWorldInteract.PlotState.Seeded:
                    baseColor = seededColor;
                    cropColor = new Color(0.25f, 0.72f, 0.24f, 0.96f);
                    break;
                case FarmPlotWorldInteract.PlotState.Growing:
                    baseColor = new Color(0.3f, 0.26f, 0.2f, 0.96f);
                    cropColor = growingColor;
                    break;
                case FarmPlotWorldInteract.PlotState.Ready:
                    baseColor = new Color(0.24f, 0.24f, 0.16f, 0.98f);
                    cropColor = readyColor;
                    break;
                default:
                    baseColor = emptyColor;
                    cropColor = new Color(0.16f, 0.5f, 0.2f, 0f);
                    break;
            }

            if (plotRenderer != null)
            {
                plotRenderer.color = baseColor;
            }

            if (growthRenderer != null)
            {
                growthRenderer.color = cropColor;
            }

            if (growthVisual != null)
            {
                float size = Mathf.Lerp(0.1f, 0.5f, growthPercent);
                growthVisual.localScale = new Vector3(size, size, 1f);
                growthVisual.gameObject.SetActive(state == FarmPlotWorldInteract.PlotState.Growing || state == FarmPlotWorldInteract.PlotState.Ready || state == FarmPlotWorldInteract.PlotState.Seeded);
            }

            if (fungusIndicator != null)
            {
                bool showFungus = fungusSeverity != FungusSeverity.None
                    && state != FarmPlotWorldInteract.PlotState.Empty;
                fungusIndicator.gameObject.SetActive(showFungus);
                if (showFungus && fungusRenderer != null)
                {
                    fungusRenderer.color = fungusSeverity == FungusSeverity.Spreading
                        ? fungusSpreadingColor
                        : fungusInitialColor;
                }
            }
        }

        private void EnsureVisuals()
        {
            if (plotRenderer == null)
            {
                plotRenderer = GetComponent<SpriteRenderer>();
            }

            if (plotRenderer == null)
            {
                plotRenderer = gameObject.AddComponent<SpriteRenderer>();
                plotRenderer.sprite = GetWhiteSprite();
                plotRenderer.sortingOrder = 42;
            }

            if (plotRenderer.sprite == null)
            {
                plotRenderer.sprite = GetWhiteSprite();
            }

            if (growthVisual == null)
            {
                Transform existing = transform.Find("GrowthVisual");
                if (existing != null)
                {
                    growthVisual = existing;
                }
                else
                {
                    GameObject go = new GameObject("GrowthVisual");
                    go.transform.SetParent(transform, false);
                    growthVisual = go.transform;
                    growthVisual.localPosition = new Vector3(0f, 0.18f, 0f);
                }
            }

            if (growthVisual != null && growthRenderer == null)
            {
                growthRenderer = growthVisual.GetComponent<SpriteRenderer>();
                if (growthRenderer == null)
                {
                    growthRenderer = growthVisual.gameObject.AddComponent<SpriteRenderer>();
                }

                growthRenderer.sprite = GetWhiteSprite();
                growthRenderer.sortingOrder = 43;
            }

            if (fungusIndicator == null)
            {
                Transform existing = transform.Find("FungusIndicator");
                if (existing != null)
                {
                    fungusIndicator = existing;
                }
                else
                {
                    GameObject go = new GameObject("FungusIndicator");
                    go.transform.SetParent(transform, false);
                    fungusIndicator = go.transform;
                    fungusIndicator.localPosition = new Vector3(0f, 0.32f, 0f);
                    fungusIndicator.localScale = new Vector3(0.42f, 0.42f, 1f);
                }
            }

            if (fungusIndicator != null && fungusRenderer == null)
            {
                fungusRenderer = fungusIndicator.GetComponent<SpriteRenderer>();
                if (fungusRenderer == null)
                {
                    fungusRenderer = fungusIndicator.gameObject.AddComponent<SpriteRenderer>();
                }

                fungusRenderer.sprite = GetWhiteSprite();
                fungusRenderer.sortingOrder = 55;
            }
        }

        private static Sprite GetWhiteSprite()
        {
            if (sharedWhiteSprite != null)
            {
                return sharedWhiteSprite;
            }

            Texture2D t = Texture2D.whiteTexture;
            sharedWhiteSprite = Sprite.Create(
                t,
                new Rect(0f, 0f, t.width, t.height),
                new Vector2(0.5f, 0.5f),
                64f);
            return sharedWhiteSprite;
        }
    }
}
