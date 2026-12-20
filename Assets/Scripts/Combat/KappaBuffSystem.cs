using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FantasyMerchant.Player;
using FantasyMerchant.Core;

namespace FantasyMerchant.Combat
{
    public class KappaBuffSystem : MonoBehaviour
    {
        public static KappaBuffSystem Instance { get; private set; }

        [Header("HUD (auto-created if missing)")]
        [SerializeField] private string hudTextName = "KappaBuffTimerText";
        [SerializeField] private Vector2 hudAnchoredPos = new Vector2(16f, -90f);

        private float _buffMultiplier;
        private float _buffDurationSeconds;

        private Coroutine buffCoroutine;
        private Text hudText;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadKappaData();
            EnsureHudText();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            KappaBuffSystem[] existing = UnityEngine.Object.FindObjectsByType<KappaBuffSystem>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (existing != null && existing.Length > 0)
            {
                return;
            }

            GameObject host = new GameObject(nameof(KappaBuffSystem));
            host.AddComponent<KappaBuffSystem>();
        }

        private void EnsureHudText()
        {
            if (hudText != null)
            {
                return;
            }

            GameObject canvasGo = FantasyMerchant.UI.KappaHudCanvasBridge.Resolve();
            Transform existing = canvasGo.transform.Find(hudTextName);
            if (existing != null)
            {
                hudText = existing.GetComponent<Text>();
                return;
            }

            GameObject textGo = new GameObject(hudTextName);
            textGo.transform.SetParent(canvasGo.transform, false);

            RectTransform rt = textGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = hudAnchoredPos;
            rt.sizeDelta = new Vector2(300f, 25f);

            hudText = textGo.AddComponent<Text>();
            hudText.text = string.Empty;
            hudText.color = new Color(0.55f, 1f, 0.6f, 1f);
            hudText.fontSize = 18;
            hudText.fontStyle = FontStyle.Bold;
            hudText.raycastTarget = false;
            hudText.alignment = TextAnchor.UpperLeft;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null)
            {
                hudText.font = font;
            }
        }

        private void LoadKappaData()
        {
            TextAsset csv = Resources.Load<TextAsset>("Data/KappaData");
            if (csv == null)
            {
                Debug.LogError("❌ Missing Resources/Data/KappaData.csv");
                return;
            }

            // Expected CSV format:
            // kappa_spawn_chance,buff_multiplier,buff_duration_seconds
            // 0.3,1.5,180
            string[] lines = csv.text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.ToLowerInvariant().Contains("kappa_spawn_chance"))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 3)
                {
                    continue;
                }

                // CSV is the single source of truth. If parsing fails, the buff won't activate.
                if (!float.TryParse(cols[1].Trim(), out _buffMultiplier))
                {
                    _buffMultiplier = 0f;
                }

                if (!float.TryParse(cols[2].Trim(), out _buffDurationSeconds))
                {
                    _buffDurationSeconds = 0f;
                }

                break;
            }
        }

        public void ApplyKappaAtkBuff()
        {
            if (_buffMultiplier <= 0f || _buffDurationSeconds <= 0f)
            {
                Debug.LogError("❌ Kappa buff data not loaded from CSV.");
                return;
            }

            // Refresh behavior: restart the timer if already active.
            if (buffCoroutine != null)
            {
                StopCoroutine(buffCoroutine);
                buffCoroutine = null;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats != null)
            {
                stats.SetTemporaryAttackMultiplier(_buffMultiplier);
            }

            EnsureHudText();
            if (hudText != null) hudText.gameObject.SetActive(true);

            buffCoroutine = StartCoroutine(RunBuffCountdown());
        }

        /// <summary>The countdown outlives the scene, the hero it was given to does not.</summary>
        public void ReapplyWhileRunning()
        {
            if (buffCoroutine == null)
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats != null)
            {
                stats.SetTemporaryAttackMultiplier(_buffMultiplier);
            }

            EnsureHudText();
            if (hudText != null) hudText.gameObject.SetActive(true);
        }

        private IEnumerator RunBuffCountdown()
        {
            float remaining = _buffDurationSeconds;
            while (remaining > 0f)
            {
                if (hudText != null)
                {
                    hudText.text = $"Kappa ATK buff: {Mathf.CeilToInt(remaining)}s";
                }

                yield return null;
                remaining -= Time.deltaTime;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats != null)
            {
                stats.ResetTemporaryAttackMultiplier();
            }

            if (hudText != null)
            {
                hudText.text = string.Empty;
                hudText.gameObject.SetActive(false);
            }

            buffCoroutine = null;
        }
    }
}

