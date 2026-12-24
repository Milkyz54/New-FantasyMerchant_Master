using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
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
        [SerializeField] private Vector2 barSize = new Vector2(120f, 20f);
        [SerializeField] private Color fillColor = new Color(0.9f, 0.15f, 0.15f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0.16f, 0.08f, 0.06f, 1f);
        private static readonly Vector2 Rim = new Vector2(3f, 3f);
        [SerializeField, Min(0.01f)] private float smoothSpeed = 8f;
        [SerializeField] private bool hideWhenDepleted = true;
        [SerializeField] private int sortingOrder = 200;
        [SerializeField, Min(0.001f)] private float worldScale = 0.01f;
        [SerializeField] private Text nameLabel;
        [SerializeField] private Color nameLabelColor = Color.white;
        [SerializeField] private int nameLabelFontSize = 14;
        [SerializeField] private string defaultLabel = string.Empty;

        private float targetNormalized = 1f;
        private float displayedNormalized = 1f;
        private static Sprite whiteSprite;
        private WorldArtSkin skin;
        private float nextLook;
        private float headroom;
        private int moved;
        private const float NameGap = .1f, SettleSpeed = 3f, RiseSpeed = 16f;

        /// <summary>The name stands under the feet instead of over the bar.</summary>
        public bool NameAtFeet { get; set; }

        private void Awake()
        {
            // Hard guard: only allow HP bars that are parented under combat enemies.
            // Rogue/root HPBarUI instances cause the red strip at top-left.
            if (!IsUnderCombatOwner(transform))
            {
                Destroy(gameObject);
                return;
            }

            EnsureVisuals();
            EnsureFollowTarget();
            SnapToTarget();
        }

        private void Start()
        {
            if (targetNormalized > 0f)
            {
                SetVisible(true);
            }

            if (!string.IsNullOrWhiteSpace(defaultLabel))
            {
                SetLabel(defaultLabel, nameLabelColor);
            }
        }

        private void LateUpdate()
        {
            EnsureFollowTarget();
            if (followTarget != null && worldCanvas != null)
            {
                worldCanvas.transform.position = followTarget.position + Offset(out bool seen);
                worldCanvas.enabled = seen;
                PlaceName();
            }

            displayedNormalized = Mathf.Lerp(displayedNormalized, targetNormalized, smoothSpeed * Time.deltaTime);
            if (fillImage != null)
            {
                fillImage.fillAmount = displayedNormalized;
            }
        }

        // Fallback positioning to guarantee the HP bar stays above the target,
        // even if the world canvas is created/assigned differently.
        private void Update()
        {
            if (followTarget != null)
            {
                transform.position = followTarget.position + Offset(out _);
            }
        }

        /// <summary>Over the head of whatever picture the target wears; hidden while a boss is still coming out of the dark.</summary>
        private Vector3 Offset(out bool seen)
        {
            if (!skin && Time.time >= nextLook)
            {
                nextLook = Time.time + .25f;
                skin = WorldArtSkin.Of(followTarget.gameObject);
            }

            seen = !skin || skin.Emerged >= 1f;
            float top = skin ? skin.Headroom + .16f + (barSize.y * .5f + Rim.y + 2f) * worldCanvas.transform.lossyScale.y : worldOffset.y;
            // Out of the way at once when a head or a weapon goes up, and gently back.
            if (headroom <= 0f || !Application.isPlaying) headroom = top;
            else if (moved != Time.frameCount) headroom = Mathf.MoveTowards(headroom, top, (top > headroom ? RiseSpeed : SettleSpeed) * Time.deltaTime);
            moved = Time.frameCount;
            return new Vector3(worldOffset.x, headroom, worldOffset.z);
        }

        private void PlaceName()
        {
            if (!NameAtFeet || nameLabel == null) return;
            float feet = skin ? skin.Feet : -.5f;
            RectTransform label = nameLabel.rectTransform;
            label.pivot = new Vector2(.5f, 1f);
            nameLabel.alignment = TextAnchor.UpperCenter;
            label.position = followTarget.position + new Vector3(0f, feet - NameGap, 0f);
        }

        public void Bind(Transform targetTransform)
        {
            followTarget = targetTransform;
            SnapToTarget();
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
                canvasObject.AddComponent<CanvasScaler>();
                canvasObject.AddComponent<GraphicRaycaster>();
            }

            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.overrideSorting = true;
            worldCanvas.sortingOrder = sortingOrder;

            RectTransform canvasRect = worldCanvas.GetComponent<RectTransform>();
            Vector2 safeBarSize = new Vector2(Mathf.Max(30f, barSize.x), Mathf.Max(6f, barSize.y));
            canvasRect.sizeDelta = safeBarSize;
            worldCanvas.transform.localScale = Vector3.one * worldScale;

            if (backgroundImage == null)
            {
                GameObject bgObject = new GameObject("Background");
                bgObject.transform.SetParent(worldCanvas.transform, false);
                backgroundImage = bgObject.AddComponent<Image>();
                RectTransform bgRect = backgroundImage.rectTransform;
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = -Rim;
                bgRect.offsetMax = Rim;
                Outline edge = bgObject.AddComponent<Outline>();
                edge.effectColor = new Color(.80f, .56f, .20f);
                edge.effectDistance = new Vector2(2f, -2f);
            }

            backgroundImage.sprite = GetWhiteSprite();
            backgroundImage.color = backgroundColor;
            backgroundImage.type = Image.Type.Simple;

            if (fillImage == null)
            {
                GameObject fillObject = new GameObject("Fill");
                fillObject.transform.SetParent(backgroundImage.transform, false);
                fillImage = fillObject.AddComponent<Image>();
                RectTransform fillRect = fillImage.rectTransform;
                fillRect.anchorMin = Vector2.zero;
                fillRect.anchorMax = Vector2.one;
                fillRect.offsetMin = Rim;
                fillRect.offsetMax = -Rim;
            }

            fillImage.sprite = GetWhiteSprite();
            fillImage.color = fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 1f;

            EnsureNameLabel();
        }

        private bool IsUnderCombatOwner(Transform t)
        {
            Transform cursor = t;
            while (cursor != null)
            {
                if (cursor.GetComponent<SimpleEnemy>() != null || cursor.GetComponent<RaidBossEnemy>() != null)
                {
                    return true;
                }

                cursor = cursor.parent;
            }

            return false;
        }

        private void EnsureFollowTarget()
        {
            if (followTarget != null)
            {
                return;
            }

            // Fallback: if this HPBarUI is a child of enemy, follow parent automatically.
            if (transform.parent != null)
            {
                followTarget = transform.parent;
            }
        }

        private void SnapToTarget()
        {
            if (worldCanvas != null && followTarget != null)
            {
                worldCanvas.transform.position = followTarget.position + worldOffset;
            }
        }

        private static Sprite GetWhiteSprite()
        {
            if (whiteSprite != null)
            {
                return whiteSprite;
            }

            Texture2D texture = Texture2D.whiteTexture;
            Rect rect = new Rect(0f, 0f, texture.width, texture.height);
            whiteSprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
            return whiteSprite;
        }

        public void SetLabel(string label, Color color)
        {
            EnsureNameLabel();
            if (nameLabel == null)
            {
                return;
            }

            nameLabel.text = label ?? string.Empty;
            nameLabel.color = color;
        }

        public void SetLabelFontSize(int size)
        {
            nameLabelFontSize = Mathf.Max(8, size);
            EnsureNameLabel();
            if (nameLabel != null)
            {
                nameLabel.fontSize = nameLabelFontSize;
            }
        }

        public void SetBarSize(Vector2 size)
        {
            barSize = size;
            if (worldCanvas == null)
            {
                return;
            }

            RectTransform canvasRect = worldCanvas.GetComponent<RectTransform>();
            if (canvasRect != null)
            {
                canvasRect.sizeDelta = new Vector2(Mathf.Max(30f, size.x), Mathf.Max(6f, size.y));
            }
        }

        private void EnsureNameLabel()
        {
            if (worldCanvas == null)
            {
                return;
            }

            if (nameLabel == null)
            {
                Transform existing = worldCanvas.transform.Find("NameLabel");
                if (existing != null)
                {
                    nameLabel = existing.GetComponent<Text>();
                }
            }

            if (nameLabel == null)
            {
                GameObject labelObject = new GameObject("NameLabel");
                labelObject.transform.SetParent(worldCanvas.transform, false);
                nameLabel = labelObject.AddComponent<Text>();
            }

            RectTransform labelRect = nameLabel.rectTransform;
            labelRect.anchorMin = new Vector2(0.5f, 1f);
            labelRect.anchorMax = new Vector2(0.5f, 1f);
            labelRect.pivot = new Vector2(0.5f, 0f);
            labelRect.anchoredPosition = new Vector2(0f, 4f);
            labelRect.sizeDelta = new Vector2(Mathf.Max(80f, barSize.x + 40f), 28f);

            nameLabel.font = PixelUi.Font ? PixelUi.Font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            nameLabel.verticalOverflow = VerticalWrapMode.Overflow;            // a name larger than its box would not be drawn at all
            if (!nameLabel.TryGetComponent<Outline>(out Outline shadow)) shadow = nameLabel.gameObject.AddComponent<Outline>();
            shadow.effectColor = new Color(.10f, .05f, .05f, .9f);
            nameLabel.fontSize = nameLabelFontSize;
            nameLabel.alignment = TextAnchor.MiddleCenter;
            nameLabel.raycastTarget = false;
            if (string.IsNullOrWhiteSpace(nameLabel.text))
            {
                nameLabel.text = defaultLabel;
            }
        }
    }
}
