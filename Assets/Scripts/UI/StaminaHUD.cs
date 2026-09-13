using UnityEngine;
using UnityEngine.UI;
using FantasyMerchant.Player;

namespace FantasyMerchant.UI
{
    public class StaminaHUD : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        private RectTransform fillRect;
        private float fillBaseWidth = -1f;
        private PlayerStats observedPlayer;

        private void Awake()
        {
            if (fillImage == null)
            {
                Transform fill = transform.Find("Fill");
                if (fill != null)
                {
                    fillImage = fill.GetComponent<Image>();
                }
            }

            if (fillImage != null)
            {
                fillRect = fillImage.rectTransform;
                fillImage.type = Image.Type.Filled;
                fillImage.fillMethod = Image.FillMethod.Horizontal;
                fillImage.fillOrigin = 0;

                if (fillRect != null)
                {
                    fillRect.pivot = new Vector2(0f, fillRect.pivot.y);
                    fillBaseWidth = Mathf.Abs(fillRect.rect.width);
                    if (fillBaseWidth <= 0f)
                    {
                        fillBaseWidth = 300f;
                    }
                }
            }
        }

        private void OnEnable()
        {
            PlayerStats.OnStaminaChanged += UpdateBar;
            // Initialize with current values if available
            observedPlayer = ResolveObservedPlayer();
            if (observedPlayer != null)
            {
                UpdateBar(observedPlayer.CurrentStamina, observedPlayer.MaxStamina);
            }
        }

        private void OnDisable()
        {
            PlayerStats.OnStaminaChanged -= UpdateBar;
        }

        private void Update()
        {
            observedPlayer = ResolveObservedPlayer();
            if (observedPlayer != null)
            {
                UpdateBar(observedPlayer.CurrentStamina, observedPlayer.MaxStamina);
            }
        }

        private void UpdateBar(float current, float max)
        {
            if (fillImage == null)
            {
                return;
            }

            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            fillImage.fillAmount = ratio;

            // Safety fallback: force visible width change even if Image.Filled is broken/misconfigured.
            if (fillRect != null)
            {
                float baseWidth = fillBaseWidth > 0f ? fillBaseWidth : Mathf.Max(1f, Mathf.Abs(fillRect.rect.width));
                fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, baseWidth * ratio);
            }
        }

        private PlayerStats ResolveObservedPlayer()
        {
            GameObject taggedPlayer = GameObject.FindWithTag("Player");
            if (taggedPlayer != null)
            {
                PlayerStats statsOnTaggedPlayer = taggedPlayer.GetComponent<PlayerStats>();
                if (statsOnTaggedPlayer != null)
                {
                    return statsOnTaggedPlayer;
                }
            }

            if (PlayerStats.Instance != null && PlayerStats.Instance.gameObject.activeInHierarchy)
            {
                return PlayerStats.Instance;
            }

            return UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
        }
    }
}

