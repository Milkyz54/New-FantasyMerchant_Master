using UnityEngine;
using UnityEngine.UI;
using FantasyMerchant.Player;

namespace FantasyMerchant.UI
{
    public class PlayerHpHUD : MonoBehaviour
    {
        [SerializeField] private Image hpFillImage;
        private RectTransform hpFillRect;
        private float hpBaseWidth = -1f;
        private PlayerStats observedPlayer;

        private void Awake()
        {
            if (hpFillImage == null)
            {
                Transform fill = transform.Find("Fill");
                if (fill != null)
                {
                    hpFillImage = fill.GetComponent<Image>();
                }
            }

            if (hpFillImage != null)
            {
                hpFillRect = hpFillImage.rectTransform;
                hpFillImage.type = Image.Type.Filled;
                hpFillImage.fillMethod = Image.FillMethod.Horizontal;
                hpFillImage.fillOrigin = 0;

                if (hpFillRect != null)
                {
                    hpFillRect.pivot = new Vector2(0f, hpFillRect.pivot.y);
                    hpBaseWidth = Mathf.Abs(hpFillRect.rect.width);
                    if (hpBaseWidth <= 0f)
                    {
                        hpBaseWidth = 300f;
                    }
                }
            }
        }

        private void OnEnable()
        {
            PlayerStats.OnHpChanged += UpdateBar;
            observedPlayer = ResolveObservedPlayer();
            if (observedPlayer != null)
            {
                UpdateBar(observedPlayer.CurrentHp, observedPlayer.MaxHp);
            }
        }

        private void OnDisable()
        {
            PlayerStats.OnHpChanged -= UpdateBar;
        }

        private void Update()
        {
            observedPlayer = ResolveObservedPlayer();
            if (observedPlayer != null)
            {
                UpdateBar(observedPlayer.CurrentHp, observedPlayer.MaxHp);
            }
        }

        private void UpdateBar(float currentHp, float maxHp)
        {
            if (hpFillImage == null)
            {
                return;
            }

            float ratio = maxHp > 0f ? Mathf.Clamp01(currentHp / maxHp) : 0f;
            hpFillImage.fillAmount = ratio;

            if (hpFillRect != null)
            {
                float baseWidth = hpBaseWidth > 0f ? hpBaseWidth : Mathf.Max(1f, Mathf.Abs(hpFillRect.rect.width));
                hpFillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, baseWidth * ratio);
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
