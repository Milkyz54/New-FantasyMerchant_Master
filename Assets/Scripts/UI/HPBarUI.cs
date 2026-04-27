using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class HPBarUI : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.25f, 0f);
        [SerializeField] private Canvas worldCanvas;
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Vector2 barSize = new Vector2(1.2f, 0.2f);
        [SerializeField] private Color fillColor = new Color(0.9f, 0.15f, 0.15f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.7f);
        [SerializeField, Min(0.01f)] private float smoothSpeed = 8f;
        [SerializeField] private bool hideWhenDepleted = true;

        private float targetNormalized = 1f;
        private float displayedNormalized = 1f;

        private void Awake()
        {
            EnsureVisuals();
        }

        private void LateUpdate()
        {
            if (followTarget != null && worldCanvas != null)
            {
                worldCanvas.transform.position = followTarget.position + worldOffset;
            }

            displayedNormalized = Mathf.Lerp(displayedNormalized, targetNormalized, smoothSpeed * Time.deltaTime);
            if (fillImage != null)
            {
                fillImage.fillAmount = displayedNormalized;
            }
        }

        public void Bind(Transform targetTransform)
        {
            followTarget = targetTransform;
            if (worldCanvas != null && followTarget != null)
            {
                worldCanvas.transform.position = followTarget.position + worldOffset;
            }
        }

        public void Initialize(float maxHp)
        {
            float safeMax = Mathf.Max(0.01f, maxHp);
            targetNormalized = 1f;
            displayedNormalized = 1f;
            SetHp(safeMax, safeMax);
        }

        public void SetHp(float currentHp, float maxHp)
        {
            float normalized = maxHp <= 0f ? 0f : Mathf.Clamp01(currentHp / maxHp);
            targetNormalized = normalized;
            if (!hideWhenDepleted || normalized > 0f)
            {
                SetVisible(true);
            }
        }

        public void HandleDefeated()
        {
            targetNormalized = 0f;
            displayedNormalized = 0f;
            if (fillImage != null)
            {
                fillImage.fillAmount = 0f;
            }

            if (hideWhenDepleted)
            {
                SetVisible(false);
            }
        }

        private void SetVisible(bool visible)
        {
            if (worldCanvas != null)
            {
                worldCanvas.gameObject.SetActive(visible);
            }
        }

        private void EnsureVisuals()
        {
            if (worldCanvas == null)
            {
                GameObject canvasObject = new GameObject("HPBarCanvas");
                canvasObject.transform.SetParent(transform, false);
                worldCanvas = canvasObject.AddComponent<Canvas>();
                worldCanvas.renderMode = RenderMode.WorldSpace;
                worldCanvas.sortingOrder = 20;
                canvasObject.AddComponent<CanvasScaler>();
                canvasObject.AddComponent<GraphicRaycaster>();
            }

            RectTransform canvasRect = worldCanvas.GetComponent<RectTransform>();
            canvasRect.sizeDelta = barSize;
            worldCanvas.transform.localScale = Vector3.one * 0.01f;

            if (backgroundImage == null)
            {
                GameObject bgObject = new GameObject("Background");
                bgObject.transform.SetParent(worldCanvas.transform, false);
                backgroundImage = bgObject.AddComponent<Image>();
                RectTransform bgRect = backgroundImage.rectTransform;
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
            }

            backgroundImage.color = backgroundColor;

            if (fillImage == null)
            {
                GameObject fillObject = new GameObject("Fill");
                fillObject.transform.SetParent(backgroundImage.transform, false);
                fillImage = fillObject.AddComponent<Image>();
                RectTransform fillRect = fillImage.rectTransform;
                fillRect.anchorMin = Vector2.zero;
                fillRect.anchorMax = Vector2.one;
                fillRect.offsetMin = Vector2.zero;
                fillRect.offsetMax = Vector2.zero;
            }

            fillImage.color = fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 1f;
        }
    }
}
