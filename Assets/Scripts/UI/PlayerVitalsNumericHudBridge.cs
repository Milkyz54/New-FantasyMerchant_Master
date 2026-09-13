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
                hpLabel = EnsureLabelOnBar(hpHud.transform, new Vector2(250f, 0f));
            }

            StaminaHUD stHud = FindFirstObjectByType<StaminaHUD>();
            if (stHud != null && staminaLabel == null)
            {
                staminaLabel = EnsureLabelOnBar(stHud.transform, new Vector2(250f, 0f));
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
                    hpLabel = EnsureLabelOnBar(hpBar, new Vector2(248f, 0f));
                }
            }

            if (staminaLabel == null)
            {
                Transform stBar = canvas.transform.Find("GlobalStaminaBar");
                if (stBar != null)
                {
                    staminaLabel = EnsureLabelOnBar(stBar, new Vector2(248f, 0f));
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
                    hpLabel = EnsureLabelOnBar(hpBar, new Vector2(248f, 0f));
                }
            }

            if (staminaLabel == null)
            {
                Transform stBar = canvas.transform.Find(StaminaBarName);
                if (stBar != null)
                {
                    staminaLabel = EnsureLabelOnBar(stBar, new Vector2(248f, 0f));
                }
            }
        }

        private TextMeshProUGUI EnsureLabelOnBar(Transform barRoot, Vector2 anchoredPos)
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

            GameObject go = new GameObject(ValueLabelName, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(barRoot, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(120f, 22f);

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = 16f;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            tmp.raycastTarget = false;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            return tmp;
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
