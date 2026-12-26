using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Shows Standing / Sitting rest state (HS4).</summary>
    public sealed class HeroSitRestStatusHudBridge : MonoBehaviour
    {
        private const string LabelObjectName = "__HeroSitRestStatusLabel";
        /// <summary>With the bars over it and the buttons at the right; a window that is opened or pulled there covers it.</summary>
        private const int HudSortingOrder = 30490;

        private TextMeshProUGUI statusLabel;
        private TMP_FontAsset fontAsset;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (FindFirstObjectByType<HeroSitRestStatusHudBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroSitRestStatusHudBridge));
            host.AddComponent<HeroSitRestStatusHudBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            HeroSitRestSystem.OnSitStateChanged += HandleSitStateChanged;
            BuildLabel();
            RefreshLabel(false);
        }

        private void OnDestroy()
        {
            HeroSitRestSystem.OnSitStateChanged -= HandleSitStateChanged;
        }

        private void HandleSitStateChanged(bool sitting)
        {
            RefreshLabel(sitting);
        }

        private void LateUpdate()
        {
            HeroSitRestSystem sit = HeroSitRestSystem.Instance;
            if (sit != null)
            {
                RefreshLabel(sit.IsSitting);
            }
        }

        private void RefreshLabel(bool sitting)
        {
            if (statusLabel == null)
            {
                BuildLabel();
            }

            if (statusLabel == null)
            {
                return;
            }

            statusLabel.text = sitting ? "Rest: Sitting (Z)" : "Rest: Standing (Z)";
            statusLabel.color = sitting
                ? new Color(0.45f, 0.95f, 0.75f, 1f)
                : new Color(0.85f, 0.85f, 0.9f, 1f);
        }

        private void BuildLabel()
        {
            if (statusLabel != null)
            {
                return;
            }

            Canvas rootCanvas = gameObject.GetComponent<Canvas>();
            if (rootCanvas == null)
            {
                rootCanvas = gameObject.AddComponent<Canvas>();
                rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                rootCanvas.sortingOrder = HudSortingOrder;
            }

            GameObject go = new GameObject(LabelObjectName, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -90f);
            rt.sizeDelta = new Vector2(280f, 24f);

            statusLabel = go.GetComponent<TextMeshProUGUI>();
            statusLabel.fontSize = 20f;
            statusLabel.fontStyle = FontStyles.Bold;
            statusLabel.alignment = TextAlignmentOptions.MidlineLeft;
            statusLabel.raycastTarget = false;
            if (fontAsset != null)
            {
                statusLabel.font = fontAsset;
            }
        }
    }
}
