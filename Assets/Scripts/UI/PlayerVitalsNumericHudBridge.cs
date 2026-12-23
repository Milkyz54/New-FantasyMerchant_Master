using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Adds current/max text on HP and Stamina bars (Main + Dungeon).</summary>
    public sealed class PlayerVitalsNumericHudBridge : MonoBehaviour
    {
        private const string HpBarName = "DungeonHpBar";
        private const string StaminaBarName = "DungeonStaminaBar";
        private const string ValueLabelName = "VitalsValueText";

        private TextMeshProUGUI hpLabel;
        private TextMeshProUGUI staminaLabel;
        private TMP_FontAsset fontAsset;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (FindFirstObjectByType<PlayerVitalsNumericHudBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PlayerVitalsNumericHudBridge));
            host.AddComponent<PlayerVitalsNumericHudBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            SceneManager.sceneLoaded += OnSceneLoaded;
            PlayerStats.OnHpChanged += HandleHpChanged;
            PlayerStats.OnStaminaChanged += HandleStaminaChanged;
            RefreshLabels();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            PlayerStats.OnHpChanged -= HandleHpChanged;
            PlayerStats.OnStaminaChanged -= HandleStaminaChanged;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            hpLabel = null;
            staminaLabel = null;
            RefreshLabels();
        }

        private void LateUpdate()
        {
            if (hpLabel == null || staminaLabel == null)
            {
                RefreshLabels();
            }

            PlayerStats stats = ResolvePlayerStats();
            if (stats == null)
            {
                return;
            }

            UpdateTexts(stats);
        }

        private void HandleHpChanged(float current, float max)
        {
            if (hpLabel != null)
            {
                hpLabel.text = PlayerVitalsNumericHudRules.Format(current, max);
            }
        }

        private void HandleStaminaChanged(float current, float max)
        {
            if (staminaLabel != null)
            {
                staminaLabel.text = PlayerVitalsNumericHudRules.Format(current, max);
            }
        }

        private void UpdateTexts(PlayerStats stats)
        {
            if (hpLabel != null)
            {
                hpLabel.text = PlayerVitalsNumericHudRules.Format(stats.CurrentHp, stats.MaxHp);
            }

            if (staminaLabel != null)
            {
                staminaLabel.text = PlayerVitalsNumericHudRules.Format(stats.CurrentStamina, stats.MaxStamina);
            }
        }

        private void RefreshLabels()
        {
            BindSceneHudLabels();
            BindDungeonHudLabels();
            BindGlobalHudLabels();
            PlayerStats stats = ResolvePlayerStats();
            if (stats != null)
            {
                UpdateTexts(stats);
            }
        }

        private void BindSceneHudLabels()
        {
            PlayerHpHUD hpHud = FindFirstObjectByType<PlayerHpHUD>();
            if (hpHud != null && hpLabel == null)
            {
                hpLabel = EnsureLabelOnBar(hpHud.transform, 0);
            }

            StaminaHUD stHud = FindFirstObjectByType<StaminaHUD>();
            if (stHud != null && staminaLabel == null)
            {
                staminaLabel = EnsureLabelOnBar(stHud.transform, 1);
            }
        }

        private void BindGlobalHudLabels()
        {
            GameObject canvas = GameObject.Find("GlobalVitalsHudCanvas");
            if (canvas == null)
            {
                return;
            }

            if (hpLabel == null)
            {
                Transform hpBar = canvas.transform.Find("GlobalHpBar");
                if (hpBar != null)
                {
                    hpLabel = EnsureLabelOnBar(hpBar, 0);
                }
            }

            if (staminaLabel == null)
            {
                Transform stBar = canvas.transform.Find("GlobalStaminaBar");
                if (stBar != null)
                {
                    staminaLabel = EnsureLabelOnBar(stBar, 1);
                }
            }
        }

        private void BindDungeonHudLabels()
        {
            GameObject canvas = GameObject.Find("DungeonRuntimeHUDCanvas");
            if (canvas == null)
            {
                return;
            }

            if (hpLabel == null)
            {
                Transform hpBar = canvas.transform.Find(HpBarName);
                if (hpBar != null)
                {
                    hpLabel = EnsureLabelOnBar(hpBar, 0);
                }
            }

            if (staminaLabel == null)
            {
                Transform stBar = canvas.transform.Find(StaminaBarName);
                if (stBar != null)
                {
                    staminaLabel = EnsureLabelOnBar(stBar, 1);
                }
            }
        }

        private TextMeshProUGUI EnsureLabelOnBar(Transform barRoot, int row)
        {
            if (barRoot == null)
            {
                return null;
            }

            Transform existing = barRoot.Find(ValueLabelName);
            if (existing != null)
            {
                return existing.GetComponent<TextMeshProUGUI>();
            }

            Arrange(barRoot, row);
            GameObject go = new GameObject(ValueLabelName, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(barRoot, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            PixelUi.Stretch(rt, 0f, 0f, 0f, 1f);

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = PixelUi.SmallText;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            tmp.raycastTarget = false;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            return tmp;
        }

        /// <summary>The bars were built in three places with three sizes; here they become the same pair, heart above bolt, in the upper left corner.</summary>
        private static void Arrange(Transform bar, int row)
        {
            if (!PixelUi.Sheet || bar is not RectTransform rt)
            {
                return;
            }

            foreach (Image old in bar.GetComponentsInChildren<Image>(true))
            {
                if (old.type != Image.Type.Filled) old.enabled = false;
                else if (old.transform != bar) PixelUi.Stretch(old.rectTransform, 4f, 4f, 4f, 4f);
            }

            // In the first town the bars share a canvas with several windows, which may be shown larger; the bars stay as they are.
            if (bar.GetComponent<PlayerHpHUD>() || bar.GetComponent<StaminaHUD>())
            {
                Canvas own = GameObject.Find("VitalsCanvas") is { } made ? made.GetComponent<Canvas>() : null;
                if (!own)
                {
                    own = PixelUi.Overlay(null, "VitalsCanvas", bar.GetComponentInParent<Canvas>(true) is { } old ? old.rootCanvas.sortingOrder : 0);
                    SceneManager.MoveGameObjectToScene(own.gameObject, bar.gameObject.scene);
                }

                bar.SetParent(own.transform, false);
            }

            PixelUi.At(rt, 62f, 18f + row * 36f, 300f, 30f);
            Image groove = PixelUi.Frame(bar, "Groove", PixelUi.Skin.Groove);
            groove.raycastTarget = false;
            PixelUi.Stretch(groove.rectTransform);
            groove.transform.SetAsFirstSibling();
            PixelUi.At(PixelUi.Icon(bar, "Sign", PixelUi.Picture(row == 0 ? "heart" : "bolt")), -42f, 0f, 32f, 30f);
        }

        private static PlayerStats ResolvePlayerStats()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance;
            }

            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null && tagged.TryGetComponent(out PlayerStats stats))
            {
                return stats;
            }

            return FindFirstObjectByType<PlayerStats>();
        }
    }
}
