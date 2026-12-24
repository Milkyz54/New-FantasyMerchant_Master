using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The one pair of HP and stamina bars, for every zone, room and dungeon floor. It is made once and stays through every scene change, so
    /// nothing is taken down and put up again on the way through a warp (owner, 2026-12-25: the bars must not flicker). The bars that Main
    /// was once built with stay switched off.
    /// </summary>
    [DefaultExecutionOrder(1100)]
    [DisallowMultipleComponent]
    public sealed class PlayerVitalsGlobalHudBridge : MonoBehaviour
    {
        private const string HostObjectName = "__PlayerVitalsGlobalHudBridgeHost";
        private const string ValueLabelName = "VitalsValueText";
        private const int UnderEveryWindow = -1;

        private DungeonRuntimeHudController hudController;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<PlayerVitalsGlobalHudBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<PlayerVitalsGlobalHudBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            BuildOverlay();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            HideSceneBars();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        // Comes before the first picture of the new scene.
        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            HideSceneBars();
        }

        private static void HideSceneBars()
        {
            foreach (PlayerHpHUD bar in FindObjectsByType<PlayerHpHUD>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                bar.gameObject.SetActive(false);
            }

            foreach (StaminaHUD bar in FindObjectsByType<StaminaHUD>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                bar.gameObject.SetActive(false);
            }
        }

        private void BuildOverlay()
        {
            Canvas canvas = PixelUi.Overlay(transform, PlayerVitalsHudPresenceRules.GlobalVitalsCanvasName, UnderEveryWindow);
            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            (Image hp, TMP_Text hpText) = CreateBar(canvas.transform, "GlobalHpBar", 0, "heart", new Color(0.95f, 0.2f, 0.2f, 1f), font);
            (Image stamina, TMP_Text staminaText) = CreateBar(canvas.transform, "GlobalStaminaBar", 1, "bolt", new Color(0.2f, 0.85f, 0.2f, 1f), font);
            hudController = canvas.gameObject.AddComponent<DungeonRuntimeHudController>();
            hudController.Bind(hp, stamina, hpText, staminaText);
        }

        /// <summary>Heart above bolt, in the upper left corner.</summary>
        private static (Image fill, TMP_Text words) CreateBar(Transform parent, string name, int row, string sign, Color fillColor, TMP_FontAsset font)
        {
            RectTransform bar = PixelUi.Node(parent, name);
            PixelUi.At(bar, 62f, 18f + row * 36f, 300f, 30f);

            Image groove = PixelUi.Frame(bar, "Groove", PixelUi.Skin.Groove);
            groove.raycastTarget = false;
            PixelUi.Stretch(groove.rectTransform);

            Image fill = PixelUi.Box(bar, "Fill", fillColor);
            fill.raycastTarget = false;
            PixelUi.Stretch(fill.rectTransform, 4f, 4f, 4f, 4f);

            PixelUi.At(PixelUi.Icon(bar, "Sign", PixelUi.Picture(sign)), -42f, 0f, 32f, 30f);

            var words = PixelUi.Node(bar, ValueLabelName).gameObject.AddComponent<TextMeshProUGUI>();
            PixelUi.Stretch(words.rectTransform, 0f, 0f, 0f, 1f);
            words.fontSize = PixelUi.SmallText;
            words.alignment = TextAlignmentOptions.Center;
            words.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            words.raycastTarget = false;
            if (font != null)
            {
                words.font = font;
            }

            return (fill, words);
        }
    }
}
